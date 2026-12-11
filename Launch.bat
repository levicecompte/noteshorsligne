@echo off
setlocal
cd /d "%~dp0"

if not exist "dist\OfflineStickyNotes.exe" (
    echo The app has not been built yet. Building it now...
    powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0Build.ps1"
    if errorlevel 1 (
        echo.
        echo Build failed. Review the message above.
        pause
        exit /b 1
    )
)

start "" "%~dp0dist\OfflineStickyNotes.exe"
