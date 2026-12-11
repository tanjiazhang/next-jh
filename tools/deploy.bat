@echo off
chcp 65001 >nul
cd /d "%~dp0.."
python tools\deploy.py %*
echo.
pause
