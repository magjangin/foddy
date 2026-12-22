# BGM · 진행도 관련 타입/메서드

모드 로드 시 리플렉션으로 찾은, BGM과 진행도(올라간 높이) 관련 타입·메서드 정리.

---

## BGM 관련

| 타입 | 메서드 (주요) |
|------|----------------|
| **SettingsManager** | `void SetMusicVolume(Single)` — BGM 볼륨 설정 |
| **ShowroomAudioplayer** | `OnEnable()`, `Update()` |
| **HitSoundProvider** | `AudioClip GetHardHit(SoundMaterial)`, `GetHit(...)`, `GetScrape(...)` |
| **PlayerSounds** | `PlayGrunt`, `PlayImpactSound`, `PlayJump`, `PlayPainSound`, `PlayReleaseSound`, `PlaySadSound`, `PlayStrainSound`, `PlayWhuh` 등 |
| **PotSounds** | `PlayClunk`, `PlayHardClunk`, `PlayRoll`, `PlayScrape`, `PlaySplash`, `Splash` 등 |
| **PropSound** | `OnCollisionEnter2D`, `Start()` |
| **StopSoundWhenFar** | `Start()`, `Update()` |

---

## 진행도(올라간 높이) 관련

### ProgressMeter

| 항목 | 내용 |
|------|------|
| **필드** | `CurvySpline spline`, `Transform player`, **`Single progress`**, `Single currentTF`, `lastSlowProgress`, `lastFastProgress`, `newDeltaFastProgress`, `newDeltaSlowProgress`, `averageFastDelta`, `averageSlowDelta`, `secondsToWatch`, `framesToWatch`, `secs`, `List deltaSlowProgress`, `List deltaFastProgress` 등 |
| **메서드** | `void ResetSlowProgress()` |

### Narrator

| 항목 | 내용 |
|------|------|
| **필드** | **`Single currentDistance`**, `CurvySpline levelSpline`, `Transform keyDialogContainer`, `TextMeshProUGUI Subtitles`, `showSubtitles`, `subtitleTimer`, `wordsPerSecond`, 대사/대화 목록 등 |
| **메서드** | **`void UpdateDistance(Single)`** — 플레이어 진행 거리 갱신(높이 기반), `void SlowProgress()` |

---

요약: BGM 제어는 **SettingsManager.SetMusicVolume**; 진행도/높이는 **ProgressMeter.progress**, **Narrator.currentDistance** / **UpdateDistance(float)**.
