using System;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using MelonLoader;
using UnityEngine;

namespace foddy.Patches
{
    /// <summary>GravityControl.Start + FixedUpdate 후킹 — GravityYOverride로 중력 Y값 덮어씀.</summary>
    public static class HookingManager
    {
        const string TypeName = "GravityControl";
        static readonly string[] MethodNames = { "Start", "FixedUpdate" };
        static readonly string[] NarratorMethodNames = { "UpdateDistance", "SlowProgress" };
        static Type _narratorType;

        static bool _applied;

        public static bool Apply(HarmonyLib.Harmony harmony)
        {
            if (harmony == null || _applied) return _applied;

            var gameAsm = AppDomain.CurrentDomain.GetAssemblies()
                .FirstOrDefault(a => a.GetName().Name == "Assembly-CSharp");
            if (gameAsm == null)
            {
                MelonLogger.Msg("[foddy] Assembly-CSharp 없음 (메인 씬 로드 후 재시도)");
                return false;
            }

            var gravityPostfix = typeof(HookingManager).GetMethod(nameof(GravityPostfix), BindingFlags.Public | BindingFlags.Static);
            var gravityPrefix = typeof(HookingManager).GetMethod(nameof(GravityPrefixFixedUpdate), BindingFlags.Public | BindingFlags.Static);
            var flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.DeclaredOnly;
            int patched = 0;

            var gravityType = gameAsm.GetType(TypeName);
            if (gravityType != null && gravityPostfix != null)
            {
                foreach (var methodName in MethodNames)
                {
                    var method = gravityType.GetMethod(methodName, flags) ?? gravityType.GetMethod(methodName);
                    if (method == null) continue;
                    try
                    {
                        var patch = new HarmonyMethod(gravityPostfix);
                        if (methodName == "FixedUpdate" && gravityPrefix != null)
                            harmony.Patch(method, prefix: new HarmonyMethod(gravityPrefix), postfix: patch);
                        else
                            harmony.Patch(method, postfix: patch);
                        patched++;
                        MelonLogger.Msg("[foddy] 후킹: " + TypeName + "." + methodName);
                    }
                    catch (Exception ex) { MelonLogger.Msg("[foddy] 패치 스킵 " + methodName + ": " + ex.Message); }
                }
            }

            var progressType = gameAsm.GetType("ProgressMeter");
            var progressPostfix = typeof(HookingManager).GetMethod(nameof(ProgressMeterPostfix), BindingFlags.Public | BindingFlags.Static);
            if (progressType != null && progressPostfix != null)
            {
                var lateUpdate = progressType.GetMethod("LateUpdate", flags) ?? progressType.GetMethod("LateUpdate");
                if (lateUpdate != null)
                {
                    try
                    {
                        harmony.Patch(lateUpdate, postfix: new HarmonyMethod(progressPostfix));
                        patched++;
                        MelonLogger.Msg("[foddy] 후킹: ProgressMeter.LateUpdate");
                    }
                    catch (Exception ex) { MelonLogger.Msg("[foddy] 패치 스킵 ProgressMeter: " + ex.Message); }
                }
            }

            var narratorType = gameAsm.GetType("Narrator");
            _narratorType = narratorType;
            var narratorPrefix = typeof(HookingManager).GetMethod(nameof(NarratorPrefix), BindingFlags.Public | BindingFlags.Static);
            var narratorDisable = typeof(HookingManager).GetMethod(nameof(DisableNarratorRuntime), BindingFlags.Public | BindingFlags.Static);
            if (narratorType != null && narratorPrefix != null)
            {
                foreach (var methodName in NarratorMethodNames)
                {
                    var method = narratorType.GetMethod(methodName, flags) ?? narratorType.GetMethod(methodName);
                    if (method == null) continue;
                    try
                    {
                        harmony.Patch(method, prefix: new HarmonyMethod(narratorPrefix));
                        patched++;
                        MelonLogger.Msg("[foddy] 후킹: Narrator." + methodName);
                    }
                    catch (Exception ex) { MelonLogger.Msg("[foddy] 패치 스킵 Narrator." + methodName + ": " + ex.Message); }
                }
            }

            if (narratorType != null && narratorDisable != null)
            {
                // Narrator는 Start/OnEnable/Update를 선언하지 않음(Awake/LateUpdate만 존재) — 디컴파일 소스 확인.
                // prefix라 Awake 시작 시점에 바로 비활성화 → 이후 LateUpdate는 Unity가 호출조차 안 함. LateUpdate는 보험으로 같이 패치.
                foreach (var methodName in new[] { "Awake", "LateUpdate" })
                {
                    var method = narratorType.GetMethod(methodName, flags) ?? narratorType.GetMethod(methodName);
                    if (method == null) continue;
                    try
                    {
                        harmony.Patch(method, prefix: new HarmonyMethod(narratorDisable));
                        patched++;
                        MelonLogger.Msg("[foddy] 후킹: Narrator." + methodName);
                    }
                    catch (Exception ex) { MelonLogger.Msg("[foddy] 패치 스킵 Narrator." + methodName + ": " + ex.Message); }
                }
            }

            var audioSourceType = typeof(AudioSource);
            var playMethod = audioSourceType.GetMethod("Play", Type.EmptyTypes);
            var playDelayedMethod = audioSourceType.GetMethod("PlayDelayed", new[] { typeof(float) });
            var playScheduledMethod = audioSourceType.GetMethod("PlayScheduled", new[] { typeof(double) });
            var playOneShotMethod = audioSourceType.GetMethod("PlayOneShot", new[] { typeof(AudioClip) });
            var audioPlayPrefix = typeof(HookingManager).GetMethod(nameof(BlockNonBgmAudioPrefix), BindingFlags.Public | BindingFlags.Static);
            var audioOneShotPrefix = typeof(HookingManager).GetMethod(nameof(BlockNonBgmOneShotPrefix), BindingFlags.Public | BindingFlags.Static);
            if (audioPlayPrefix != null)
            {
                foreach (var method in new[] { playMethod, playDelayedMethod, playScheduledMethod })
                {
                    if (method == null) continue;
                    try
                    {
                        harmony.Patch(method, prefix: new HarmonyMethod(audioPlayPrefix));
                        patched++;
                        MelonLogger.Msg("[foddy] 후킹: AudioSource." + method.Name + " (BGM 제외)");
                    }
                    catch (Exception ex) { MelonLogger.Msg("[foddy] 패치 스킵 AudioSource." + method.Name + ": " + ex.Message); }
                }
            }

            if (audioOneShotPrefix != null && playOneShotMethod != null)
            {
                try
                {
                    harmony.Patch(playOneShotMethod, prefix: new HarmonyMethod(audioOneShotPrefix));
                    patched++;
                    MelonLogger.Msg("[foddy] 후킹: AudioSource.PlayOneShot (BGM 제외)");
                }
                catch (Exception ex) { MelonLogger.Msg("[foddy] 패치 스킵 AudioSource.PlayOneShot: " + ex.Message); }
            }

            _applied = patched > 0;
            return _applied;
        }

        /// <summary>FixedUpdate 원본 실행 전에, 진행도 730 이상이면 gvec를 (0,0)으로 바꿔 게임이 무중력 적용하도록.</summary>
        public static void GravityPrefixFixedUpdate(object __instance)
        {
            if (__instance == null) return;
            if (float.IsNaN(FoddyMod.ProgressThresholdForZeroGravity) || float.IsNaN(FoddyMod.CurrentProgress)) return;
            if (FoddyMod.CurrentProgress < FoddyMod.ProgressThresholdForZeroGravity) return;
            var f = __instance.GetType().GetField("gvec", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
            if (f != null)
            {
                try { f.SetValue(__instance, Vector2.zero); } catch { }
            }
        }

        public static void GravityPostfix(object __instance, MethodBase __originalMethod)
        {
            float gY;
            if (!float.IsNaN(FoddyMod.ProgressThresholdForZeroGravity) && !float.IsNaN(FoddyMod.CurrentProgress)
                && FoddyMod.CurrentProgress >= FoddyMod.ProgressThresholdForZeroGravity)
                gY = 0f;
            else if (!float.IsNaN(FoddyMod.GravityYOverride))
                gY = FoddyMod.GravityYOverride;
            else
                return;
            Physics2D.gravity = new Vector2(0f, gY);
            // 게임이 gvec를 사용하므로 무중력일 때 gvec도 0으로 덮어씀 (FixedUpdate 후에 적용)
            if (gY == 0f && __instance != null && __originalMethod != null && __originalMethod.Name == "FixedUpdate")
            {
                var gvecField = __instance.GetType().GetField("gvec", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                if (gvecField != null)
                    gvecField.SetValue(__instance, Vector2.zero);
            }

            if (__originalMethod == null || __originalMethod.Name != "Start") return;

            MelonLogger.Msg("[foddy] 호출: " + (__originalMethod.DeclaringType?.Name ?? "?") + "." + __originalMethod.Name);
            if (__instance != null)
                DumpInstanceFields(__instance);
            MelonLogger.Msg("[foddy]   Physics2D.gravity = " + Physics2D.gravity);
        }

        public static void ProgressMeterPostfix(object __instance)
        {
            if (__instance == null) return;
            var t = __instance.GetType();
            var f = t.GetField("progress", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
            if (f == null) return;
            try
            {
                var v = (float)f.GetValue(__instance);
                FoddyMod.CurrentProgress = v;
            }
            catch { }
        }

        public static bool NarratorPrefix()
        {
            return false;
        }

        public static bool BlockNonBgmAudioPrefix(AudioSource __instance)
        {
            if (__instance == null) return true;
            if (IsModBgmSource(__instance)) return true;

            __instance.Stop();
            __instance.mute = true;
            __instance.enabled = false;
            return false;
        }

        public static bool BlockNonBgmOneShotPrefix(AudioSource __instance, AudioClip clip)
        {
            if (__instance == null) return true;
            if (IsModBgmSource(__instance)) return true;

            __instance.Stop();
            __instance.mute = true;
            __instance.enabled = false;
            return false;
        }

        public static void SuppressNonBgmAudioSources()
        {
            var sources = UnityEngine.Object.FindObjectsOfType<AudioSource>(true);
            if (sources == null) return;

            foreach (var source in sources)
            {
                if (source == null || IsModBgmSource(source)) continue;
                source.Stop();
                source.mute = true;
                source.enabled = false;
            }
        }

        public static void DisableNarratorRuntime(object __instance)
        {
            if (__instance == null) return;

            var component = __instance as MonoBehaviour;
            if (component == null) return;

            var audioSources = component.GetComponentsInChildren<AudioSource>(true);
            if (audioSources != null)
            {
                foreach (var audioSource in audioSources)
                {
                    if (audioSource == null) continue;
                    audioSource.Stop();
                    audioSource.mute = true;
                    audioSource.enabled = false;
                }
            }

            component.enabled = false;
        }

        static bool IsModBgmSource(AudioSource source)
        {
            if (source == null) return false;
            return source.GetComponent<FoddyBgmPlayer>() != null;
        }

        static void DumpInstanceFields(object instance)
        {
            var t = instance.GetType();
            var flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.DeclaredOnly;
            FieldInfo[] fields = t.GetFields(flags);
            if (fields.Length == 0) return;

            MelonLogger.Msg("[foddy] " + t.Name + " 인스턴스 필드:");
            foreach (var f in fields)
            {
                object val;
                try { val = f.GetValue(instance); }
                catch (Exception ex) { val = "<" + ex.Message + ">"; }
                var str = val == null ? "null" : val.ToString();
                if (str != null && str.Length > 80) str = str.Substring(0, 77) + "...";
                MelonLogger.Msg("[foddy]   " + f.Name + " = " + str);
            }
        }
    }
}
