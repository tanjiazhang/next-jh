@echo off
chcp 65001 >nul
cd /d "%~dp0.."
python tools\select_game_dir.py %*
echo.
pause
