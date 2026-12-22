# foddy — 인수인계 문서 (AGENTS.md)

> 작성일 2026-11-15. 폴더의 코드·프로젝트 파일·기존 문서와 실제 게임 설치 폴더(Steam `.acf`, `UnityPlayer.dll`, `MelonLoader.dll`)를 읽어 정리했다.
> 이 문서 작성 시점에 인게임 재검증은 하지 않았다. **"실측"** 표시는 디스크에서 직접 읽은 값, **"미확인"**은 다음 세션에서 확인할 항목이다.

## 0. 프로젝트 개요

- **무엇인가:** Getting Over It 모드. 저중력/무중력(`GravityControl` 후킹, `Physics2D.gravity` 덮어쓰기), 내레이터 비활성화, BGM 외 효과음 차단, BGM 교체(`BgmReplacer`, `FoddyBgmPlayer`). BGM 진행도 메모는 `docs/BGM-진행도.md`.
- **종류:** 게임 모드
- **최근 수정일(파일 기준):** 2026-08-06
- **먼저 읽을 기존 문서:**
  - [README.md](README.md)
  - [docs\BGM-진행도.md](docs/BGM-진행도.md)

## 1. 게임 버전 및 고정 여부

| 게임 | 설치 경로 | AppID | Steam Build ID (실측) | AutoUpdateBehavior | .acf 읽기 전용 |
| --- | --- | --- | --- | --- | --- |
| Getting Over It with Bennett Foddy | `H:\steam\steamapps\common\Getting Over It` | 240720 | **8111718** | 0 | 아니오 |

- **고정 여부:** 고정 안 됨 — `AutoUpdateBehavior`가 `0`(항상 자동 업데이트)이고 `.acf`가 읽기 전용이 아니면 스팀이 게임을 업데이트할 수 있다. 업데이트되면 위 Build ID와 달라지므로 먼저 Build ID를 비교할 것.
- **DepotDownloader 다운그레이드:** 이 폴더에서 다운그레이드 기록은 찾지 못했다(**미확인**). 버전을 고정하려면 DepotDownloader로 위 Build ID의 매니페스트를 받아 두고, `.acf`를 읽기 전용으로 바꿔 업데이트를 막는다.

## 2. 런타임 백엔드 및 디컴파일 경로

- **Getting Over It:** Unity / **Mono** / Unity `2020.3.25f1` / x64 (실측)
  - 설치된 MelonLoader: `0.7.3.0 (net6)` (실측)
  - 참조 어셈블리: `H:\steam\steamapps\common\Getting Over It\GettingOverIt_Data\Managed\`
  - 현재 `Mods/` 내용: `GettingOverItPotSender.dll.disabled`, `GolfingOverItInGettingOverIt.dll`
- 모드/앱 프로젝트 `foddy\foddy.csproj` 타깃 프레임워크: `v4.7.2` (구형 csproj)
- **이 폴더 안의 디컴파일/덤프 자료:** `decompiled/`

## 3. 설계 의도와 우회 사유 (Rationale)

- 코드 주석이나 문서에 설계 의도가 남아 있지 않다(**미확인**). 다음 작업 때 왜 이 방식을 골랐는지 여기에 적을 것.

## 4. 핵심 훅 시그니처와 주입 파이프라인

- **Melon 특성:**
  - `"Bennett Foddy", "Getting Over It"`
  - `typeof(foddy.FoddyMod), "foddy", "1.0.0", "foddy"`
- **Harmony 대상(소스에서 수집):**
  - `Manual: HookingManagernameof(BlockNonBgmAudioPrefix), BindingFlags.Public | BindingFlags.Static)`
  - `Manual: HookingManagernameof(BlockNonBgmOneShotPrefix), BindingFlags.Public | BindingFlags.Static)`
  - `Manual: HookingManagernameof(DisableNarratorRuntime), BindingFlags.Public | BindingFlags.Static)`
  - `Manual: HookingManagernameof(GravityPostfix), BindingFlags.Public | BindingFlags.Static)`
  - `Manual: HookingManagernameof(GravityPrefixFixedUpdate), BindingFlags.Public | BindingFlags.Static)`
  - `Manual: HookingManagernameof(NarratorPrefix), BindingFlags.Public | BindingFlags.Static)`
  - `Manual: HookingManagernameof(ProgressMeterPostfix), BindingFlags.Public | BindingFlags.Static)`
- **주요 소스 파일(큰 순):**
  - `foddy\Patches\HookingManager.cs`
  - `foddy\FoddyMod.cs`
  - `foddy\BgmReplacer.cs`
  - `foddy\Properties\AssemblyInfo.cs`
  - `foddy\FoddyBgmPlayer.cs`

## 5. 시도했다가 실패한 것들 (Dead Ends)

- 남아 있는 실패 기록이 없다(**미확인**). 막힌 방법이 생기면 원인(크래시, 스트리핑된 BCL, 타입 불일치 등)과 함께 여기에 적을 것.

## 6. 빌드 명령 및 배포 경로

- 솔루션: `foddy.slnx`
- `foddy\foddy.csproj` (구형 csproj → Visual Studio MSBuild 필요):
  ```powershell
  msbuild "foddy\foddy.csproj" /p:Configuration=Release
  ```
- 빌드/배포 스크립트: `build.bat`, `clean_build.bat`
- 배포는 스크립트가 처리한다: `clean_build.bat` (내용에 Mods 경로 복사 포함)
- 배포 위치: `H:\steam\steamapps\common\Getting Over It\Mods\`

## 7. 다음 작업자에게

- 작업 전 1절의 Build ID와 현재 설치본 `.acf`의 `buildid`를 비교한다. 다르면 훅 대상 시그니처부터 다시 확인한다.
- 인게임 동작을 확인하면 3·5절의 **미확인** 항목을 실제 내용으로 바꾼다.

## GitHub 릴리스 배포 규칙

- **GitHub 릴리스에 배포할 때는 빌드된 `.dll` 파일 자체를 릴리스 에셋으로 올린다.** zip으로 묶어 올리지 않는다.
- 여러 DLL이 필요하면 각 `.dll`을 개별 에셋으로 첨부한다. (2026-12-01 사용자 지시)

## Git 백업

- 2026-12-22부터 git으로 관리한다. GitHub에는 없고 `H:\local-repos\foddy.git`이 유일한 원격(`local`)이라, 커밋한 뒤 `git push`까지 해야 백업된다. 디컴파일 코드·게임 원본·빌드 결과물·비밀 값은 `.gitignore`로 빠져 있다.
