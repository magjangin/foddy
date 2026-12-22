@echo off
chcp 65001 >nul
setlocal

set "ROOT=%~dp0"
set "PROJECT=%ROOT%foddy\foddy.csproj"
set "CONFIG=Release"
set "GAME_DIR=H:\steam\steamapps\common\Getting Over It"
set "MODS_DIR=%GAME_DIR%\Mods"
set "OUTPUT_DLL=%ROOT%foddy\bin\%CONFIG%\foddy.dll"

echo [정리] 이전 빌드 산출물 삭제
if exist "%ROOT%foddy\bin" rmdir /s /q "%ROOT%foddy\bin"
if exist "%ROOT%foddy\obj" rmdir /s /q "%ROOT%foddy\obj"

echo [빌드] %PROJECT%
call "%ROOT%build.bat"
if %ERRORLEVEL% neq 0 (
    echo.
    echo [실패] 클린 빌드 실패. exit code: %ERRORLEVEL%
    exit /b %ERRORLEVEL%
)

if not exist "%MODS_DIR%" (
    echo.
    echo [실패] Mods 폴더를 찾을 수 없습니다: %MODS_DIR%
    exit /b 1
)

if not exist "%OUTPUT_DLL%" (
    echo.
    echo [실패] 빌드 산출물을 찾을 수 없습니다: %OUTPUT_DLL%
    exit /b 1
)

copy /y "%OUTPUT_DLL%" "%MODS_DIR%\foddy.dll" >nul
if %ERRORLEVEL% neq 0 (
    echo.
    echo [실패] Mods 폴더로 복사하지 못했습니다.
    exit /b %ERRORLEVEL%
)

echo.
echo [완료] 클린 빌드 및 Mods 복사 성공.
echo 복사 대상: %MODS_DIR%\foddy.dll
exit /b 0