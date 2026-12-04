@echo off
setlocal

set "ROOT=%~dp0"
set "SOLUTION=%ROOT%PlatformLibrary.sln"

if /I "%~1"=="--help" goto :help
if /I "%~1"=="/?" goto :help

where dotnet >nul 2>nul
if errorlevel 1 (
    echo dotnet was not found on PATH.
    exit /b 1
)

if not exist "%SOLUTION%" (
    echo Solution was not found: "%SOLUTION%"
    exit /b 1
)

echo Restoring PlatformLibrary...
echo Solution: "%SOLUTION%"
echo.

dotnet restore "%SOLUTION%"
exit /b %ERRORLEVEL%

:help
echo Usage:
echo   restore-platform-library.bat
echo.
echo Restores NuGet packages for PlatformLibrary.sln.
exit /b 0
