#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""以 git 基线 tag 为真相源，生成可重放的逻辑改动补丁集。

默认模式（git 基线）：
  python patches/build_patches.py
  改动文件清单 = git diff --name-only baseline/original -- src/
                 ∪ git ls-files --others --exclude-standard src/
  每个文件的基线字节 = git show baseline/original:src/<路径>
  即由 git 的对象模型保证「不漏」，不依赖 manifest 或任何手工清单；改动被 commit 后依然可见。

降级模式（无 git 环境 / 新版本重建基线）：
  python patches/build_patches.py --baseline <反编译目录>
  改为全量扫描，行为与旧版一致。

输出（写在本脚本所在 patches/ 目录）：
  manifest.json            改动清单：双哈希、分类、说明、基线来源
  <文件名>.json            补丁正文：修改后全文 + hunk + 双哈希（自包含，离线可重放）
  <文件名>.diff            人读 unified diff，冲突时用于人工对齐

约定：BUILD_FIX 仅用于给 7 个文件打「编译修补」标签，不决定对比范围。
"""
from __future__ import annotations

import argparse
import difflib
import hashlib
import json
import subprocess
import sys
import time
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
OUT = Path(__file__).resolve().parent
DEFAULT_TAG = "baseline/original"

# 反编译产物为通过 dotnet build 所必需的最小修补（仅作说明性分类）
BUILD_FIX = {
    "DamageableExample.cs",
    "ExampleDamageable.cs",
    "MapViewNew.cs",
    "PatchManager.cs",
    r"SweetPotato\PlayerEntity.cs",
    r"UnityEngine.UI\ToggleEx.cs",
    "XuanShangBangView.cs",
}

NOTES = {
    "DamageableExample.cs": "编译修补：属性化显式接口 getter",
    "ExampleDamageable.cs": "编译修补：属性化显式接口 getter",
    "MapViewNew.cs": "编译修补：类型别名（DOTween / VisualScripting 同名 Sequence）",
    "PatchManager.cs": "编译修补：补回反编译器遗漏的闭包类，改用方法参数",
    r"SweetPotato\PlayerEntity.cs": "编译修补：两处 Clamp 显式转换，消除 netstandard2.1 重载二义性",
    r"UnityEngine.UI\ToggleEx.cs": "编译修补：属性化显式接口 getter",
    "XuanShangBangView.cs": "编译修补：类型别名（DOTween / VisualScripting 同名 Sequence）",
}


def sha(b: bytes) -> str:
    return hashlib.sha256(b).hexdigest()


def git(args: list[str], text: bool = True):
    # 注意：subprocess 传 errors 会强制启用文本模式，字节模式必须不带 encoding/errors
    if text:
        return subprocess.run(["git", *args], cwd=str(ROOT), capture_output=True,
                              text=True, errors="replace")
    return subprocess.run(["git", *args], cwd=str(ROOT), capture_output=True)


def tag_exists(tag: str) -> bool:
    return git(["rev-parse", "--verify", f"refs/tags/{tag}"]).returncode == 0


def candidates_git(tag: str) -> list[str]:
    """git 给出相对基线 tag 的全部差异文件（含已提交、未提交、未跟踪新增）。"""
    rels = set()
    r = git(["diff", "--name-only", tag, "--", "src/"])
    if r.returncode != 0:
        print("[FAIL] git diff 失败：" + (r.stderr or "").strip(), file=sys.stderr)
        sys.exit(2)
    for line in r.stdout.splitlines():
        line = line.strip().replace("/", "\\")
        if line.startswith("src\\") and line.endswith(".cs"):
            rels.add(line[4:])
    r2 = git(["ls-files", "--others", "--exclude-standard", "src/"])
    if r2.returncode == 0:
        for line in r2.stdout.splitlines():
            line = line.strip().replace("/", "\\")
            if line.startswith("src\\") and line.endswith(".cs"):
                rels.add(line[4:])
    return sorted(rels)


def baseline_bytes_git(tag: str, rel: str) -> bytes | None:
    r = git(["show", f"{tag}:src/{rel.replace(chr(92), '/')}"], text=False)
    return r.stdout if r.returncode == 0 else None


def main() -> int:
    ap = argparse.ArgumentParser(description="以 git 基线生成可重放的逻辑改动补丁集")
    ap.add_argument("--baseline", help="降级/新版本：改用物理反编译目录作基线，并全量扫描")
    ap.add_argument("--current", default=str(ROOT / "src"), help="当前工作源码目录（默认 src/）")
    ap.add_argument("--tag", default=DEFAULT_TAG, help=f"git 基线 tag（默认 {DEFAULT_TAG}）")
    args = ap.parse_args()

    cur = Path(args.current)
    if not cur.is_dir():
        print("[FAIL] 源码目录不存在:", cur, file=sys.stderr)
        return 2

    dir_mode = args.baseline is not None
    if dir_mode:
        base = Path(args.baseline)
        if not base.is_dir():
            print("[FAIL] 基线目录不存在:", base, file=sys.stderr)
            return 2
        rels = [str(p.relative_to(cur)) for p in sorted(cur.rglob("*.cs"))]
        source = "dir:" + str(base)
        print(f"[INFO] 降级模式：物理基线 {base}，全量扫描 {len(rels)} 个 .cs")
    else:
        if not tag_exists(args.tag):
            print(f"[FAIL] 基线 tag 不存在：{args.tag}（或用 --baseline 指定物理目录）", file=sys.stderr)
            return 2
        rels = candidates_git(args.tag)
        source = "git:" + args.tag
        print(f"[INFO] git 基线 {args.tag}，差异候选 {len(rels)} 个 .cs")

    entries = []
    deleted = []
    for rel in rels:
        p = cur / rel
        if not p.is_file():
            deleted.append(rel)
            continue
        if dir_mode:
            bp = base / rel
            old_b = bp.read_bytes() if bp.is_file() else b""
        else:
            got = baseline_bytes_git(args.tag, rel)
            old_b = b"" if got is None else got
        new_b = p.read_bytes()
        is_new = old_b == b""
        if old_b == new_b:
            continue
        old = old_b.decode("utf-8").splitlines(keepends=True)
        new = new_b.decode("utf-8").splitlines(keepends=True)
        sm = difflib.SequenceMatcher(
            None, [x.rstrip("\r\n") for x in old], [x.rstrip("\r\n") for x in new], autojunk=False
        )
        hunks = []
        for tag, i1, i2, j1, j2 in sm.get_opcodes():
            if tag == "equal":
                continue
            hunks.append({"tag": tag, "baseLine": i1 + 1,
                          "before": "".join(old[i1:i2]), "after": "".join(new[j1:j2])})
        diff = "".join(difflib.unified_diff(
            old, new, fromfile="a/" + rel.replace("\\", "/"),
            tofile="b/" + rel.replace("\\", "/"), n=3))
        stem = rel.replace("\\", "__").replace("/", "__")
        (OUT / (stem + ".json")).write_text(json.dumps({
            "source": rel,
            "baselineSha256": "" if is_new else sha(old_b),
            "modifiedSha256": sha(new_b),
            "isNew": is_new,
            "modifiedText": new_b.decode("utf-8"),
            "hunks": hunks,
        }, ensure_ascii=False, indent=2), encoding="utf-8", newline="\n")
        (OUT / (stem + ".diff")).write_text(diff, encoding="utf-8", newline="\n")
        entries.append({
            "id": stem,
            "source": rel,
            "patch": stem + ".json",
            "diff": stem + ".diff",
            "kind": "编译修补" if rel in BUILD_FIX else "自定义逻辑",
            "isNew": is_new,
            "hunks": len(hunks),
            "baselineSha256": "" if is_new else sha(old_b),
            "modifiedSha256": sha(new_b),
            "note": NOTES.get(rel, "自定义逻辑改动（建议在此补充说明）"),
        })

    if deleted:
        print("[FAIL] 检测到删除的源码文件，补丁集不支持删除（不静默跳过）：", file=sys.stderr)
        for d in deleted:
            print("   " + d, file=sys.stderr)
        print("       请恢复文件或手工处理后再生成补丁集", file=sys.stderr)
        return 2

    manifest = {
        "schema": "nextjh-patches/v1",
        "generated": time.strftime("%Y-%m-%d %H:%M:%S"),
        "baselineSource": source,
        "baselineTag": None if dir_mode else args.tag,
        "current": "src",
        "entryCount": len(entries),
        "buildFixCount": sum(1 for e in entries if e["kind"] == "编译修补"),
        "customLogicCount": sum(1 for e in entries if e["kind"] == "自定义逻辑"),
        "newFileCount": sum(1 for e in entries if e["isNew"]),
        "entries": entries,
        "workflow": [
            "1. 新版本游戏到手后：python tools/restore.py --game-dir <新游戏目录> --out restore_out/",
            "2. python patches/apply_patches.py --target restore_out/decompiled --check",
            "3. 去掉 --check 正式重放；CONFLICT 说明官方改过同一处，按同名 .diff 人工对齐",
            "4. 把重放结果作为新 src/，用新版本 Managed 重建 refs/，dotnet build -c Release -t:Rebuild",
            "5. python tools/deploy.py 把 bin/Assembly-CSharp.dll 更新到正式游戏目录",
            "6. 以新版本为新基线：重新提交并打新 tag，或 python patches/build_patches.py --baseline restore_out/decompiled",
        ],
    }
    (OUT / "manifest.json").write_text(
        json.dumps(manifest, ensure_ascii=False, indent=2), encoding="utf-8", newline="\n")
    print(f"[OK] 补丁 {len(entries)} 个 / hunk {sum(e['hunks'] for e in entries)} 处 "
          f"（编译修补 {manifest['buildFixCount']} / 自定义逻辑 {manifest['customLogicCount']} / 新增 {manifest['newFileCount']}）")
    for e in entries:
        print(f"  {e['hunks']:3d} hunk  {e['source']}  {e['note']}")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
