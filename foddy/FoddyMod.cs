using System.IO;
using HarmonyLib;
using MelonLoader;
using UnityEngine;
using foddy.Patches;

[assembly: MelonInfo(typeof(foddy.FoddyMod), "foddy", "1.0.0", "foddy")]
[assembly: MelonGame("Bennett Foddy", "Getting Over It")]

namespace foddy
{
    public class FoddyMod : MelonMod
    {
        /// <summary>Y 중력 덮어쓰기. float.NaN이면 게임 기본값 유지, 숫자면 Physics2D.gravity = (0, 값). 예: -10f, 0f(무중력)</summary>
        public static float GravityYOverride = -3f;

        /// <summary>ProgressMeter 후킹으로 갱신되는 현재 진행도. 후킹 전엔 NaN.</summary>
        public static float CurrentProgress = float.NaN;

        /// <summary>이 진행도 이상이면 무중력(0,0) 적용. float.NaN이면 비활성.</summary>
        public static float ProgressThresholdForZeroGravity = 730f;

        /// <summary>현재 재생 중인 BGM 클립 이름(확정되면 설정).</summary>
        public static string CurrentBgmClipName;

        public override void OnInitializeMelon()
        {
            EnsureHwaFolder();
            TryApplyPatches();
        }

        /// <summary>게임 설치 경로 아래 hwa 폴더가 없으면 생성. 모드 로드 시 항상 로그 출력.</summary>
        static void EnsureHwaFolder()
        {
            try
            {
                string gameRoot = Path.GetDirectoryName(Application.dataPath);
                if (string.IsNullOrEmpty(gameRoot)) return;
                string hwaPath = Path.Combine(gameRoot, "hwa");
                if (!Directory.Exists(hwaPath))
                {
                    Directory.CreateDirectory(hwaPath);
                    MelonLogger.Msg("[foddy] hwa 폴더 생성: " + hwaPath);
                }
                else
                    MelonLogger.Msg("[foddy] hwa 폴더: " + hwaPath);
            }
            catch (System.Exception ex)
            {
                MelonLogger.Warning("[foddy] hwa 폴더 생성 실패: " + ex.Message);
            }
        }

        public override void OnSceneWasLoaded(int buildIndex, string sceneName)
        {
            if (sceneName == "Mian")
            {
                TryApplyPatches();
                TryInjectBgmOnCamera();
                RemoveOrangeTable();
                HookingManager.SuppressNonBgmAudioSources();
            }
            base.OnSceneWasLoaded(buildIndex, sceneName);
        }

        /// <summary>Main Camera에 오디오 소스를 만들고 hwa BGM만 주입. 게임 BGM은 교체하지 않음.</summary>
        static void TryInjectBgmOnCamera()
        {
            Camera cam = Camera.main;
            if (cam == null)
            {
                var cams = Object.FindObjectsOfType<Camera>();
                if (cams != null && cams.Length > 0)
                    cam = cams[0];
            }
            if (cam == null || cam.gameObject.GetComponent<FoddyBgmPlayer>() != null)
                return;
            cam.gameObject.AddComponent<FoddyBgmPlayer>();
            MelonLogger.Msg("[foddy] BGM 카메라 주입");
        }

        /// <summary>Mian 씬에서 Orange Table 오브젝트를 찾아 제거. Mountain / Mountain_NoCollide 자식 또는 씬 전체 검색.</summary>
        static void RemoveOrangeTable()
        {
            Transform orange = null;
            foreach (var parentName in new[] { "Mountain", "Mountain_NoCollide" })
            {
                var parent = FindInSceneByName(parentName);
                if (parent == null) continue;
                orange = FindChildRecursive(parent.transform, "Orangetable")
                    ?? FindChildRecursive(parent.transform, "orangetable")
                    ?? FindChildRecursive(parent.transform, "Orange Table")
                    ?? FindChildRecursive(parent.transform, "OrangeTable");
                if (orange != null) break;
            }
            if (orange == null)
                orange = FindInSceneByName("Orangetable")?.transform ?? FindInSceneByName("orangetable")?.transform;
            if (orange != null)
            {
                Object.Destroy(orange.gameObject);
                MelonLogger.Msg("[foddy] Orange Table 제거");
            }
        }

        static GameObject FindInSceneByName(string name)
        {
            var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            foreach (var root in scene.GetRootGameObjects())
            {
                var t = FindChildRecursive(root.transform, name);
                if (t != null) return t.gameObject;
            }
            return null;
        }

        static Transform FindChildRecursive(Transform parent, string name)
        {
            if (parent.name == name) return parent;
            for (int i = 0; i < parent.childCount; i++)
            {
                var found = FindChildRecursive(parent.GetChild(i), name);
                if (found != null) return found;
            }
            return null;
        }

        void TryApplyPatches()
        {
            HookingManager.Apply(HarmonyInstance);
        }
    }
}
