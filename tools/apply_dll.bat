@echo off
chcp 65001 >nul
cd /d "%~dp0.."

echo ============================================
echo   应用 DLL 到游戏目录
echo ============================================
echo.
echo 稍后请在弹出的窗口里自己选择游戏目录（包含游戏主程序 exe 的目录）。
echo 使用前先退出游戏；替换前会自动备份原 DLL，异常可用 deploy.py --rollback 回滚。
echo 本脚本使用已提交的 bin/Assembly-CSharp.dll，不会重新编译。
echo.

if not exist "bin\Assembly-CSharp.dll" (
    echo [FAIL] 缺少 bin\Assembly-CSharp.dll，请先在生成端运行 build_dll.bat 并提交该 DLL。
    goto end
)

powershell -NoProfile -STA -Command "Add-Type -AssemblyName System.Windows.Forms; $d = New-Object System.Windows.Forms.FolderBrowserDialog; $d.Description = '选择游戏目录（包含游戏主程序 exe 的目录）'; $d.ShowNewFolderButton = $false; if ($d.ShowDialog() -ne [System.Windows.Forms.DialogResult]::OK) { Write-Host '[CANCEL] 已取消，未改动任何文件'; exit 1 }; Write-Host ('[INFO] 已选择: ' + $d.SelectedPath); & python tools\deploy.py --game-dir $d.SelectedPath --no-build; exit $LASTEXITCODE"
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
