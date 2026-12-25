@echo off
rem Opens ONE EYE GOD. If it is already open, this brings its cockpit back.
cd /d "%~dp0"
if not exist "dist\v2\OneEyeGodSpatial.exe" (echo ONE EYE GOD is not built yet. Run setup.ps1 first. & pause & exit /b 1)
tasklist /fi "imagename eq OneEyeGod.exe" | find /i "OneEyeGod.exe" >nul && "dist\app\one-eye-god-cli.exe" quit >nul
start "" "dist\v2\OneEyeGodSpatial.exe"
