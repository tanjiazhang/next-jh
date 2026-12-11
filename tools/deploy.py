#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""编译本工程的逻辑源码，并把 Assembly-CSharp.dll 更新到正式游戏目录。

日常用法（在工程根目录执行）：
  python tools/deploy.py                      # 编译 + 备份 + 替换 + 读回校验
  python tools/deploy.py --dry-run            # 只看计划，不编译不写入
  python tools/deploy.py --game-dir <目录>    # 首次指定正式游戏目录并记住
  python tools/deploy.py --no-build           # 跳过编译，用已有 bin/Assembly-CSharp.dll
  python tools/deploy.py --status             # 比对游戏 DLL 与工程产物哈希
  python tools/deploy.py --rollback           # 从 backups/ 最近一次备份恢复

设计要点：
  * 只替换游戏目录下的 _Data/Managed/Assembly-CSharp.dll，不碰其它任何文件；
  * 每次替换前把游戏现有 DLL 备份到 backups/<时间戳>/，可 --rollback；
  * 替换后读回 SHA256 校验，不一致即报错；
  * 游戏正在运行时拒绝替换，避免写入失败或污染存档。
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
CONFIG = ROOT / "deploy.config.json"
CSPROJ = ROOT / "Assembly-CSharp.csproj"
BUILT_DLL = ROOT / "bin" / "Assembly-CSharp.dll"
BACKUPS = ROOT / "backups"
DATA_REL = Path("下一站江湖Ⅱ_Data") / "Managed" / "Assembly-CSharp.dll"
EXE_NAME = "下一站江湖Ⅱ.exe"

# 自动探测候选；只有一个存在时直接用，多个存在时需 --game-dir 指定一次
CANDIDATES = [
    Path(r"D:\gamesrun\下一站江湖Ⅱ\下一站江湖Ⅱ"),
    Path(r"C:\Program Files (x86)\Steam\steamapps\common\下一站江湖Ⅱ\下一站江湖Ⅱ"),
]


def sha(path: Path) -> str:
    h = hashlib.sha256()
    with path.open("rb") as f:
        for chunk in iter(lambda: f.read(1 << 20), b""):
            h.update(chunk)
    return h.hexdigest()


def game_running() -> bool:
    try:
        r = subprocess.run(
            ["tasklist", "/FI", f"IMAGENAME eq {EXE_NAME}", "/FO", "CSV", "/NH"],
            capture_output=True, text=True, errors="replace", timeout=15,
        )
        out = (r.stdout or "").strip()
        if not out or "INFO:" in out or "信息:" in out or "没有运行" in out:
            return False
        return ".exe" in out.lower()
    except Exception as e:
        print(f"[WARN] 进程检测失败（不阻塞）：{e}")
        return False


def find_game_root(path: Path) -> Path | None:
    """归一到真正含游戏 exe 的目录：支持游戏根目录本身，或其外层根目录（同名子目录才是根目录）。"""
    if (path / EXE_NAME).is_file():
        return path
    inner = path / path.name
    if (inner / EXE_NAME).is_file():
        return inner
    return None


def resolve_game_dir(explicit: str | None) -> Path:
    cfg = {}
    if CONFIG.is_file():
        try:
            cfg = json.loads(CONFIG.read_text(encoding="utf-8"))
        except Exception:
            pass
    chosen = explicit or os_env() or cfg.get("gameDir")
    if chosen:
        p = Path(chosen)
        root = find_game_root(p)
        if root is None:
            print(f"[FAIL] 该目录及其同名子目录下都没有 {EXE_NAME}：{p}", file=sys.stderr)
            sys.exit(2)
        return root
    found = [p for p in CANDIDATES if (p / EXE_NAME).is_file()]
    if len(found) == 1:
        print(f"[INFO] 自动探测到游戏目录：{found[0]}")
        return found[0]
    if not found:
        print("[FAIL] 未找到游戏目录，请用 --game-dir <目录> 指定一次。", file=sys.stderr)
    else:
        print("[FAIL] 发现多个候选游戏目录，请用 --game-dir <目录> 指定一次（会记住）：", file=sys.stderr)
        for p in found:
            print("   " + str(p), file=sys.stderr)
    sys.exit(2)


def os_env() -> str | None:
    import os
    return os.environ.get("NEXTJH_GAME_DIR") or None


def save_config(game_dir: Path) -> None:
    CONFIG.write_text(json.dumps({"gameDir": str(game_dir)}, ensure_ascii=False, indent=2),
                      encoding="utf-8", newline="\n")
    print(f"[INFO] 已记住游戏目录：{CONFIG}")


def build() -> bool:
    print("[1/4] 编译：dotnet build -c Release -t:Rebuild")
    r = subprocess.run(
        ["dotnet", "build", str(CSPROJ), "-c", "Release", "--nologo", "-v:m", "-t:Rebuild"],
        cwd=str(ROOT), capture_output=True, text=True, errors="replace",
    )
    out = (r.stdout or "") + (r.stderr or "")
    if r.returncode != 0:
        print("[FAIL] 编译失败，最后 30 行：", file=sys.stderr)
        print("\n".join(out.splitlines()[-30:]), file=sys.stderr)
        return False
    errs = [l for l in out.splitlines() if ": error " in l]
    warns = [l for l in out.splitlines() if ": warning " in l]
    print(f"      退出码 0 / 错误 {len(errs)} / 警告 {len(warns)}")
    if not BUILT_DLL.is_file():
        print(f"[FAIL] 未找到产物 {BUILT_DLL}", file=sys.stderr)
        return False
    if BUILT_DLL.read_bytes()[:2] != b"MZ":
        print("[FAIL] 产物不是有效 .NET PE（缺少 MZ 头）", file=sys.stderr)
        return False
    print(f"      产物 {BUILT_DLL.stat().st_size:,} B  SHA256 {sha(BUILT_DLL)}")
    return True


def latest_backup() -> Path | None:
    ds = sorted((p for p in BACKUPS.iterdir() if p.is_dir() and (p / "Assembly-CSharp.dll").is_file()),
                key=lambda p: p.name, reverse=True) if BACKUPS.is_dir() else []
    return ds[0] if ds else None


def do_rollback(game_dir: Path) -> int:
    b = latest_backup()
    if not b:
        print("[FAIL] backups/ 下没有可用备份", file=sys.stderr)
        return 2
    target = game_dir / DATA_REL
    src = b / "Assembly-CSharp.dll"
    print(f"[ROLLBACK] 从 {b.name} 恢复到 {target}")
    shutil.copy2(src, target)
    print(f"           恢复后 SHA256 {sha(target)}（备份 SHA256 {sha(src)}）")
    return 0 if sha(target) == sha(src) else 1


def main() -> int:
    ap = argparse.ArgumentParser(description="编译并把新 DLL 更新到正式游戏目录")
    ap.add_argument("--game-dir", help="正式游戏目录（含 下一站江湖Ⅱ.exe），首次指定后记住")
    ap.add_argument("--dry-run", action="store_true", help="只报告计划，不编译不写入")
    ap.add_argument("--no-build", action="store_true", help="跳过编译，用现有 bin/Assembly-CSharp.dll")
    ap.add_argument("--status", action="store_true", help="只比对游戏 DLL 与工程产物哈希")
    ap.add_argument("--rollback", action="store_true", help="从最近一次备份恢复游戏 DLL")
    args = ap.parse_args()

    game = resolve_game_dir(args.game_dir)
    target = game / DATA_REL
    print(f"[INFO] 游戏目录：{game}")
    print(f"[INFO] 目标文件：{target}")
    if not target.is_file():
        print("[FAIL] 目标 DLL 不存在，目录结构不符", file=sys.stderr)
        return 2
    print(f"[INFO] 当前游戏 DLL SHA256 {sha(target)}")

    if args.game_dir and not (args.dry_run or args.status or args.rollback):
        save_config(game)

    if args.rollback:
        return do_rollback(game)

    if args.status:
        if BUILT_DLL.is_file():
            print(f"[INFO] 工程产物 SHA256 {sha(BUILT_DLL)}  "
                  f"{'一致' if sha(BUILT_DLL) == sha(target) else '不一致'}")
        else:
            print("[INFO] 尚无编译产物 bin/Assembly-CSharp.dll")
        return 0

    if args.dry_run:
        print("[DRY-RUN] 计划：编译 -> 备份当前 DLL 到 backups/ -> 替换 -> 读回 SHA256 校验")
        print("[DRY-RUN] 未编译、未写入任何文件")
        return 0

    if game_running():
        print(f"[FAIL] 检测到 {EXE_NAME} 正在运行，请先退出游戏再更新", file=sys.stderr)
        return 2

    if not args.no_build and not build():
        return 1
    if not BUILT_DLL.is_file():
        print(f"[FAIL] 缺少产物 {BUILT_DLL}（去掉 --no-build 先编译）", file=sys.stderr)
        return 2

    before = sha(target)
    after_expect = sha(BUILT_DLL)
    if before == after_expect:
        print("[INFO] 游戏 DLL 已与工程产物一致，无需替换")
        return 0

    print("[2/4] 备份当前游戏 DLL")
    BACKUPS.mkdir(parents=True, exist_ok=True)
    stamp = time.strftime("%Y%m%d_%H%M%S")
    bdir = BACKUPS / f"{stamp}_{before[:8]}"
    bdir.mkdir(parents=True, exist_ok=True)
    shutil.copy2(target, bdir / "Assembly-CSharp.dll")
    (bdir / "backup.json").write_text(json.dumps({
        "time": time.strftime("%Y-%m-%d %H:%M:%S"),
        "gameDir": str(game), "beforeSha256": before, "afterSha256": after_expect,
    }, ensure_ascii=False, indent=2), encoding="utf-8", newline="\n")
    print(f"      备份 {bdir}")

    print("[3/4] 替换")
    try:
        shutil.copy2(BUILT_DLL, target)
    except (PermissionError, OSError) as e:
        print(f"[FAIL] 写入失败（可能需要管理员权限或文件被占用）：{e}", file=sys.stderr)
        print(f"       备份仍在 {bdir}，可用 python tools/deploy.py --rollback 恢复", file=sys.stderr)
        return 1

    print("[4/4] 读回校验")
    actual = sha(target)
    print(f"      实际 SHA256 {actual}")
    if actual != after_expect:
        print("[FAIL] 校验不一致，请执行 --rollback", file=sys.stderr)
        return 1
    print(f"[OK] 已更新：{before[:16]}… -> {actual[:16]}…")
    print("      启动游戏即可运行新逻辑；异常时 python tools/deploy.py --rollback")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
