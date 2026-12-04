@echo off
setlocal

set "ROOT=%~dp0"
set "SOLUTION=%ROOT%PlatformLibrary.sln"
set "CONFIGURATION=%~1"
set "FRAMEWORK=%~2"

if /I "%~1"=="--help" goto :help
if /I "%~1"=="/?" goto :help
if "%CONFIGURATION%"=="" set "CONFIGURATION=Release"

where dotnet >nul 2>nul
if errorlevel 1 (
    echo dotnet was not found on PATH.
    exit /b 1
)

if not exist "%SOLUTION%" (
    echo Solution was not found: "%SOLUTION%"
    exit /b 1
)

echo Building PlatformLibrary...
echo Solution: "%SOLUTION%"
echo Configuration: %CONFIGURATION%
if not "%FRAMEWORK%"=="" echo Framework: %FRAMEWORK%
echo.

if "%FRAMEWORK%"=="" (
    dotnet build "%SOLUTION%" -c "%CONFIGURATION%"
) else (
    dotnet build "%SOLUTION%" -c "%CONFIGURATION%" -f "%FRAMEWORK%"
)

exit /b %ERRORLEVEL%

:help
echo Usage:
echo   build-platform-library.bat [configuration] [framework]
echo.
echo Examples:
echo   build-platform-library.bat
echo   build-platform-library.bat Release
echo   build-platform-library.bat Release net10.0
echo   build-platform-library.bat Release net8.0
exit /b 0
