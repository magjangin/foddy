@echo off
chcp 65001 >nul
setlocal

set "ROOT=%~dp0"
set "PROJECT=%ROOT%foddy\foddy.csproj"
set "CONFIG=Release"

:: MSBuild 찾기 (PATH 또는 VS 설치 경로)
set "MSBUILD="
where msbuild >nul 2>&1 && set "MSBUILD=msbuild"
if not defined MSBUILD (
    if exist "C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\MSBuild.exe" (
        set "MSBUILD=C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\MSBuild.exe"
    )
)
if not defined MSBUILD (
    if exist "C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe" (
        set "MSBUILD=C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe"
    )
)
if not defined MSBUILD (
    if exist "C:\Program Files\Microsoft Visual Studio\2022\Professional\MSBuild\Current\Bin\MSBuild.exe" (
        set "MSBUILD=C:\Program Files\Microsoft Visual Studio\2022\Professional\MSBuild\Current\Bin\MSBuild.exe"
    )
)
if not defined MSBUILD (
    if exist "C:\Program Files\Microsoft Visual Studio\2022\BuildTools\MSBuild\Current\Bin\MSBuild.exe" (
        set "MSBUILD=C:\Program Files\Microsoft Visual Studio\2022\BuildTools\MSBuild\Current\Bin\MSBuild.exe"
    )
)

if not defined MSBUILD (
    echo [ERROR] MSBuild를 찾을 수 없습니다. Visual Studio 또는 Build Tools를 설치하거나, Developer Command Prompt에서 실행하세요.
    exit /b 1
)

echo [빌드] %PROJECT%
echo [설정] Configuration=%CONFIG%
echo.

"%MSBUILD%" "%PROJECT%" /p:Configuration=%CONFIG% /v:m /nologo

if %ERRORLEVEL% neq 0 (
    echo.
    echo [실패] 빌드 오류 발생. exit code: %ERRORLEVEL%
    exit /b %ERRORLEVEL%
)

echo.
echo [완료] 빌드 성공.
echo 출력: %ROOT%foddy\bin\%CONFIG%\foddy.dll
exit /b 0
