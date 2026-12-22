using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using MelonLoader;
using UnityEngine;
using UnityEngine.Networking;

namespace foddy
{
    /// <summary>hwa 폴더의 오디오 파일로 BGM을 교체. OGG 우선.</summary>
    public static class BgmReplacer
    {
        static readonly string[] Extensions = { ".ogg", ".oga", ".mp3", ".wav" };
        static readonly Dictionary<string, AudioType> TypeMap = new Dictionary<string, AudioType>(StringComparer.OrdinalIgnoreCase)
        {
            { ".ogg", AudioType.OGGVORBIS },
            { ".mp3", AudioType.MPEG },
            { ".wav", AudioType.WAV }
        };

        public static string GetHwaPath()
        {
            string dataPath = Application.dataPath;
            if (string.IsNullOrEmpty(dataPath)) return null;
            string gameRoot = Path.GetDirectoryName(dataPath);
            return string.IsNullOrEmpty(gameRoot) ? null : Path.Combine(gameRoot, "hwa");
        }

        /// <summary>hwa 폴더에서 첫 번째로 찾은 오디오 파일 경로. 없으면 null.</summary>
        public static string GetFirstAudioFile(string hwaPath)
        {
            if (string.IsNullOrEmpty(hwaPath) || !Directory.Exists(hwaPath)) return null;
            try
            {
                foreach (var ext in Extensions)
                {
                    var files = Directory.EnumerateFiles(hwaPath, "*" + ext)
                        .Concat(Directory.EnumerateFiles(hwaPath, "*" + ext, SearchOption.AllDirectories))
                        .OrderBy(path => path, StringComparer.OrdinalIgnoreCase)
                        .ToArray();
                    if (files != null && files.Length > 0)
                        return files[0];
                }

                MelonLogger.Msg("[foddy] BGM 없음 (ogg 우선)");
            }
            catch (Exception ex)
            {
                MelonLogger.Warning("[foddy] hwa 폴더 스캔 실패: " + ex.Message);
            }
            return null;
        }

        static AudioType GetAudioType(string path)
        {
            var ext = Path.GetExtension(path);
            return TypeMap.TryGetValue(ext ?? "", out var t) ? t : AudioType.UNKNOWN;
        }

        /// <summary>로컬 파일 경로를 file:// URI로 변환.</summary>
        static string PathToFileUri(string path)
        {
            if (string.IsNullOrEmpty(path)) return null;
            return new System.Uri(Path.GetFullPath(path)).AbsoluteUri;
        }

        /// <summary>오디오 파일을 로드해 AudioSource.clip을 교체하는 코루틴.</summary>
        public static IEnumerator ReplaceBgmCoroutine(AudioSource source, string filePath)
        {
            if (source == null || string.IsNullOrEmpty(filePath)) yield break;

            AudioType audioType = GetAudioType(filePath);
            if (audioType == AudioType.UNKNOWN)
            {
                MelonLogger.Warning("[foddy] BGM 로드 실패: 지원하지 않는 확장자 " + Path.GetExtension(filePath));
                yield break;
            }

            string uri = PathToFileUri(filePath);
            using (var request = UnityWebRequestMultimedia.GetAudioClip(uri, audioType))
            {
                yield return request.SendWebRequest();
                if (request.result != UnityWebRequest.Result.Success)
                {
                    MelonLogger.Warning("[foddy] BGM 로드 실패: " + request.error);
                    yield break;
                }
                var clip = DownloadHandlerAudioClip.GetContent(request);
                if (clip == null)
                {
                    MelonLogger.Warning("[foddy] BGM 로드 실패: 클립 null");
                    yield break;
                }

                source.clip = clip;
                source.loop = true;
                source.volume = 1f;
                source.Play(); // 교체 시나 주입 시나 항상 재생
                MelonLogger.Msg("[foddy] BGM 재생: " + Path.GetFileName(filePath));
            }
        }
    }
}
