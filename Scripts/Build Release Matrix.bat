@echo off
setlocal EnableExtensions
title Build Release Matrix - SimpleKeyboardMouseHook

powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0Build Release Matrix.ps1" %*
set "EXIT_CODE=%errorlevel%"
if "%EXIT_CODE%" neq "0" (
    echo.
    echo [FAILED] Release matrix build failed with exit code %EXIT_CODE%.
    pause
    exit /b %EXIT_CODE%
)
echo.
pause
exit /b 0
