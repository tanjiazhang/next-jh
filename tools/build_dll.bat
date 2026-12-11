@echo off
chcp 65001 >nul
cd /d "%~dp0.."

echo ============================================
echo   生成 Assembly-CSharp.dll
echo ============================================
echo.
echo 用途：编译 src/ 得到 bin/Assembly-CSharp.dll，并固化补丁集。
echo 完成后把源码与 bin/Assembly-CSharp.dll 一起提交到 git。
echo.

echo [1/2] 编译（dotnet build -c Release -t:Rebuild）
dotnet build Assembly-CSharp.csproj -c Release --nologo -v:m -t:Rebuild
if errorlevel 1 goto fail

echo.
echo [2/2] 固化补丁集（patches/build_patches.py）
python patches/build_patches.py
if errorlevel 1 goto fail

echo.
echo [产物]
python -c "import hashlib,pathlib;p=pathlib.Path('bin/Assembly-CSharp.dll');print('  文件: bin/Assembly-CSharp.dll');print('  大小:',p.stat().st_size,'B');print('  SHA256:',hashlib.sha256(p.read_bytes()).hexdigest())"
if errorlevel 1 goto fail

echo.
echo [OK] 生成完成。请提交源码与 bin/Assembly-CSharp.dll，另一台机器用 apply_dll.bat 应用。
goto end

:fail
echo.
echo [FAIL] 失败，请查看上面的错误信息；未产出可用的新 DLL。

:end
echo.
pause
