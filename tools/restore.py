#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""从游戏（原版或新版本）还原出项目源码与编译引用，供版本升级时对齐基线。

用法：
  python tools/restore.py --game-dir <游戏目录>                       # 反编译 + 重建 refs
  python tools/restore.py --game-dir <游戏目录> --out restore_out/v2   # 指定输出目录
  python tools/restore.py --game-dir <游戏目录> --unity-editor <Editor目录>
  python tools/restore.py --game-dir <游戏目录> --force               # 输出目录已存在时覆盖

输出（默认 restore_out/）：
  decompiled/           ilspycmd -p 导出的全部 .cs + 原始 csproj（等价于 baseline/）
  refs/game/            游戏 _Data/Managed/*.dll，排除 Assembly-CSharp.dll 自身
  refs/unity/           Unity Editor 的 UnityEngine.*.dll + UnityEngine.dll；
                        未装 Editor 时退化为游戏 Managed 里的 UnityEngine*.dll
  restore.json          来源、文件数、哈希、命令

注意：还原结果写到独立输出目录，**不会覆盖本工程的 baseline/ src/ refs/**。
新版本流程见 README.md「版本更新」一节。
"""
from __future__ import annotations

import argparse
import hashlib
import json
import shutil
import subprocess
import sys
import time
from pathlib import Path

if hasattr(sys.stdout, "reconfigure"):
    sys.stdout.reconfigure(encoding="utf-8", errors="replace")

ROOT = Path(__file__).resolve().parents[1]
ILSPYCMD = ROOT / "tools" / "dotnet-tools" / "ilspycmd.exe"
DEFAULT_EDITOR = Path(r"D:\work\next-jh\tools\Unity\2021.2.2f1\Editor")
EXE_NAME = "下一站江湖Ⅱ.exe"


def sha(path: Path) -> str:
    h = hashlib.sha256()
    with path.open("rb") as f:
        for chunk in iter(lambda: f.read(1 << 20), b""):
            h.update(chunk)
    return h.hexdigest()


def main() -> int:
    ap = argparse.ArgumentParser(description="从游戏 DLL 还原反编译源码与引用")
    ap.add_argument("--game-dir", required=True, help="游戏目录（含 下一站江湖Ⅱ.exe）")
    ap.add_argument("--out", default=str(ROOT / "restore_out"), help="输出目录，默认 restore_out/")
    ap.add_argument("--unity-editor", default=str(DEFAULT_EDITOR), help="Unity Editor 安装目录")
    ap.add_argument("--force", action="store_true", help="输出目录已存在时先清空")
    ap.add_argument("--skip-refs", action="store_true", help="只反编译，不重建 refs")
    args = ap.parse_args()

    game = Path(args.game_dir)
    managed = game / "下一站江湖Ⅱ_Data" / "Managed"
    game_dll = managed / "Assembly-CSharp.dll"
    out = Path(args.out)
    if not (game / EXE_NAME).is_file() or not game_dll.is_file():
        print(f"[FAIL] 未找到 {EXE_NAME} 或 {game_dll}", file=sys.stderr)
        return 2
    if not ILSPYCMD.is_file():
        print(f"[FAIL] 缺少反编译工具 {ILSPYCMD}", file=sys.stderr)
        return 2
    if out.exists() and any(out.iterdir()):
        if not args.force:
            print(f"[FAIL] 输出目录非空：{out}；换一个 --out 或加 --force", file=sys.stderr)
            return 2
        shutil.rmtree(out)
    out.mkdir(parents=True, exist_ok=True)

    dec = out / "decompiled"
    print(f"[1/3] 反编译 {game_dll}")
    print(f"      源 DLL {game_dll.stat().st_size:,} B  SHA256 {sha(game_dll)}")
    r = subprocess.run([str(ILSPYCMD), "-p", "--disable-updatecheck", "-o", str(dec), str(game_dll)],
                       capture_output=True, text=True, errors="replace")
    if r.returncode != 0:
        print("[FAIL] ilspycmd 失败：" + ((r.stdout or "") + (r.stderr or ""))[-2000:], file=sys.stderr)
        return 1
    cs = list(dec.rglob("*.cs"))
    if len(cs) < 100:
        print(f"[FAIL] 反编译产物异常，仅 {len(cs)} 个 .cs", file=sys.stderr)
        return 1
    print(f"      得到 {len(cs)} 个 .cs（当前工程基线为 3018 个）")

    refs = {"game": 0, "unity": 0, "unitySource": ""}
    if not args.skip_refs:
        print("[2/3] 重建编译引用")
        rg = out / "refs" / "game"
        rg.mkdir(parents=True, exist_ok=True)
        for p in sorted(managed.glob("*.dll")):
            if p.name.lower() == "assembly-csharp.dll":
                continue
            shutil.copy2(p, rg / p.name)
            refs["game"] += 1
        ru = out / "refs" / "unity"
        ru.mkdir(parents=True, exist_ok=True)
        editor = Path(args.unity_editor)
        umod = editor / "Data" / "Managed" / "UnityEngine"
        if (editor / "Data" / "Managed" / "UnityEngine.dll").is_file() and umod.is_dir():
            shutil.copy2(editor / "Data" / "Managed" / "UnityEngine.dll", ru / "UnityEngine.dll")
            for p in sorted(umod.glob("UnityEngine.*.dll")):
                shutil.copy2(p, ru / p.name)
            refs["unity"] = len(list(ru.glob("*.dll")))
            refs["unitySource"] = str(editor)
        else:
            for p in sorted(managed.glob("UnityEngine*.dll")):
                shutil.copy2(p, ru / p.name)
            refs["unity"] = len(list(ru.glob("*.dll")))
            refs["unitySource"] = str(managed) + "（退化：未找到 Unity Editor）"
        print(f"      refs/game {refs['game']} 个 / refs/unity {refs['unity']} 个（来源 {refs['unitySource']}）")
    else:
        print("[2/3] 跳过 refs 重建")

    print("[3/3] 写 restore.json")
    (out / "restore.json").write_text(json.dumps({
        "time": time.strftime("%Y-%m-%d %H:%M:%S"),
        "gameDir": str(game), "sourceDll": str(game_dll), "sourceSha256": sha(game_dll),
        "decompiledCs": len(cs), "refs": refs,
        "command": f'"{ILSPYCMD}" -p --disable-updatecheck -o "{dec}" "{game_dll}"',
    }, ensure_ascii=False, indent=2), encoding="utf-8", newline="\n")
    print(f"[OK] 还原完成：{out}")
    print("     下一步：python patches/apply_patches.py --target " + str(dec) + " --check")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
