using MelonLoader;
using UnityEngine;

namespace foddy
{
    /// <summary>카메라에 붙여 hwa 폴더 BGM을 별도 AudioSource로 재생. 게임 BGM은 건드리지 않음.</summary>
    public class FoddyBgmPlayer : MonoBehaviour
    {
        void Start()
        {
            string hwaPath = BgmReplacer.GetHwaPath();
            string filePath = BgmReplacer.GetFirstAudioFile(hwaPath);
            if (string.IsNullOrEmpty(filePath))
                return;
            AudioSource source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            StartCoroutine(BgmReplacer.ReplaceBgmCoroutine(source, filePath));
        }
    }
}
