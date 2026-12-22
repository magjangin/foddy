# foddy

**Getting Over It with Bennett Foddy**용 MelonLoader 모드. 저중력·무중력 적용 및 게임 타입 탐색(리플렉션)을 지원합니다.

## 기능

- **저중력/무중력**  
  `GravityControl.Start`와 `FixedUpdate`를 후킹해 `Physics2D.gravity`를 덮어씁니다.  
  - `FoddyMod.GravityYOverride`: `float.NaN` = 게임 기본값 유지, 숫자 = `(0, 값)` 적용 (예: `-3f` 저중력, `0f` 무중력).
- **리플렉션 로그**  
  메인 씬(Mian) 로드 시 BGM 관련 타입/메서드, 진행도(올라간 높이) 관련 타입/메서드·필드를 한 번씩 로그로 출력합니다. (추가 후킹·모드 개발용)

## 빌드

- .NET Framework 4.7.2, x64.
- MelonLoader·0Harmony·Unity 엔진 DLL은 `foddy.csproj`의 HintPath를 게임 설치 경로에 맞게 수정한 뒤 빌드.

```bash
dotnet build foddy/foddy.csproj -c Release
```

출력: `foddy/bin/Release/foddy.dll` → 게임의 `Mods` 폴더에 복사.

## 프로젝트 구조

| 경로 | 설명 |
|------|------|
| `foddy/FoddyMod.cs` | MelonMod 진입점, `GravityYOverride` 설정, 패치·리플렉션 로그 호출 |
| `foddy/Patches/HookingManager.cs` | GravityControl.Start + FixedUpdate 후킹, 중력 덮어쓰기 |
| `foddy/CSharp/ReflectionHelper.cs` | Assembly-CSharp 타입/메서드 검색, BGM·진행도 로그 |
| `docs/BGM-진행도.md` | BGM·진행도 관련 타입/메서드 정리 |
