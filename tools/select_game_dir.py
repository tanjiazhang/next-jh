"""交互式选择游戏目录，然后调用 tools/deploy.py。

规则：
1. 命令行已带 --game-dir 时直接透传，不做交互（兼容原有用法）；
2. 否则若 deploy.config.json 里有上一次路径，先询问是否复用，回车默认复用；
3. 选「否」或没有上次路径时，提示直接输入；目录无效可重输，直接回车取消；
4. 输入外层根目录时自动下探同名子目录，记住与传入的都是归一后的游戏根目录；
5. 选定后自己写入 deploy.config.json 记住，并把 --game-dir 注入 deploy.py 参数。
"""

import json
import subprocess
import sys
from pathlib import Path

from deploy import EXE_NAME, find_game_root

ROOT = Path(__file__).resolve().parents[1]
CONFIG = ROOT / "deploy.config.json"
DEPLOY = ROOT / "tools" / "deploy.py"

if hasattr(sys.stdout, "reconfigure"):
    sys.stdout.reconfigure(encoding="utf-8", errors="replace")


def last_dir() -> str:
    try:
        return json.loads(CONFIG.read_text(encoding="utf-8")).get("gameDir", "") or ""
    except (OSError, ValueError):
        return ""


def normalize(path: str) -> str | None:
    """返回归一后的游戏根目录字符串；外层根目录自动下探同名子目录。"""
    if not path:
        return None
    root = find_game_root(Path(path))
    return str(root) if root is not None else None


def remember(path: str) -> None:
    CONFIG.write_text(json.dumps({"gameDir": path}, ensure_ascii=False, indent=2),
                      encoding="utf-8", newline="\n")


def ask_dir() -> str | None:
    prev = last_dir()
    root = normalize(prev) if prev else None
    if root:
        print("上一次使用的游戏目录：%s" % root)
        answer = input("是否使用该目录？[Y/n]：").strip()
        if answer == "" or answer.lower() in ("y", "yes"):
            return root
    while True:
        entered = input("请输入游戏目录（根目录或外层根目录，直接回车取消）：").strip().strip('"')
        if entered == "":
            return None
        root = normalize(entered)
        if root:
            if str(Path(entered)) != root:
                print("[INFO] 传入的是外层根目录，已自动下探到：%s" % root)
            return root
        print("[FAIL] 该目录及其同名子目录下都没有 %s，请重新输入" % EXE_NAME)


def main() -> int:
    args = sys.argv[1:]
    if "--game-dir" in args:
        return subprocess.run([sys.executable, str(DEPLOY), *args], cwd=str(ROOT)).returncode
    chosen = ask_dir()
    if chosen is None:
        print("[CANCEL] 已取消，未改动任何文件")
        return 1
    remember(chosen)
    print("[INFO] 已选择：%s" % chosen)
    return subprocess.run([sys.executable, str(DEPLOY), "--game-dir", chosen, *args],
                          cwd=str(ROOT)).returncode


if __name__ == "__main__":
    raise SystemExit(main())
