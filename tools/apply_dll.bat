@echo off
chcp 65001 >nul
cd /d "%~dp0.."

echo ============================================
echo   应用 DLL 到游戏目录
echo ============================================
echo.
echo 若记住了上一次的游戏目录，会先询问是否复用；否则直接输入路径。
echo 使用前先退出游戏；替换前会自动备份原 DLL，异常可用 deploy.py --rollback 回滚。
echo 本脚本使用已提交的 bin/Assembly-CSharp.dll，不会重新编译。
echo.

if not exist "bin\Assembly-CSharp.dll" (
    echo [FAIL] 缺少 bin\Assembly-CSharp.dll，请先在生成端运行 build_dll.bat 并提交该 DLL。
    goto end
)

python tools\select_game_dir.py --no-build
if errorlevel 1 goto fail

echo.
echo [OK] 已应用。启动游戏即可运行新逻辑；用 deploy.py --status 可核对哈希。
goto end

:fail
echo.
echo [FAIL] 应用失败或已取消，请查看上面的信息。

:end
echo.
pause
