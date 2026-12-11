#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""从原版反编译基线 baseline/ 与当前工作源码 src/ 生成可重放的补丁集。

用法：
  python patches/build_patches.py                            # 用工程内 baseline/ 作基线
  python patches/build_patches.py --baseline <新反编译目录>    # 新版本到手后换基线

输出（写在本脚本所在 patches/ 目录）：
  manifest.json            改动清单：每个文件的双哈希、分类、说明
  <文件名>.json            补丁正文：修改后全文 + hunk + 双哈希（自包含）
  <文件名>.diff            人读 unified diff，冲突时用于人工对齐

约定：BUILD_FIX 里的 7 个文件属于「反编译还原必需的编译修补」，
其余任何与基线不同的文件一律视为「自定义逻辑」，会自动进入补丁集。
"""
from __future__ import annotations

import argparse
import difflib
import hashlib
import json
import sys
import time
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
OUT = Path(__file__).resolve().parent

# 反编译产物为通过 dotnet build 所必需的最小修补（非玩法改动）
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


def main() -> int:
    ap = argparse.ArgumentParser(description="生成可重放的逻辑改动补丁集")
    ap.add_argument("--baseline", default=str(ROOT / "baseline"), help="原版反编译基线目录（默认 baseline/）")
    ap.add_argument("--current", default=str(ROOT / "src"), help="当前工作源码目录（默认 src/）")
    args = ap.parse_args()

    base, cur = Path(args.baseline), Path(args.current)
    if not base.is_dir() or not cur.is_dir():
        print("[FAIL] 基线或源码目录不存在", file=sys.stderr)
        return 2

    entries = []
    for p in sorted(cur.rglob("*.cs")):
        rel = str(p.relative_to(cur))
        b = base / rel
        if not b.is_file():
            print("[WARN] 基线缺文件，跳过:", rel)
            continue
        old_b, new_b = b.read_bytes(), p.read_bytes()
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
            "baselineSha256": sha(old_b),
            "modifiedSha256": sha(new_b),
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
            "hunks": len(hunks),
            "baselineSha256": sha(old_b),
            "modifiedSha256": sha(new_b),
            "note": NOTES.get(rel, "自定义逻辑改动（建议在此补充说明）"),
        })

    manifest = {
        "schema": "nextjh-patches/v1",
        "generated": time.strftime("%Y-%m-%d %H:%M:%S"),
        "baseline": "baseline",
        "current": "src",
        "baselineDirUsed": str(base),
        "entryCount": len(entries),
        "buildFixCount": sum(1 for e in entries if e["kind"] == "编译修补"),
        "customLogicCount": sum(1 for e in entries if e["kind"] == "自定义逻辑"),
        "entries": entries,
        "workflow": [
            "1. 新版本游戏到手后：python tools/restore.py --game-dir <新游戏目录> --out restore_out/",
            "2. python patches/apply_patches.py --target restore_out/decompiled --check 查看可应用/冲突项",
            "3. 去掉 --check 正式重放；CONFLICT 说明官方改过同一处，按同名 .diff 人工对齐",
            "4. 把重放后的源码作为新 src/，用新版本 Managed 重建 refs/，dotnet build -c Release -t:Rebuild",
            "5. python tools/deploy.py 把 bin/Assembly-CSharp.dll 更新到正式游戏目录",
            "6. 以新版本反编译目录为新基线：python patches/build_patches.py --baseline restore_out/decompiled",
        ],
    }
    (OUT / "manifest.json").write_text(
        json.dumps(manifest, ensure_ascii=False, indent=2), encoding="utf-8", newline="\n")
    print(f"[OK] 补丁 {len(entries)} 个 / hunk {sum(e['hunks'] for e in entries)} 处 "
          f"（编译修补 {manifest['buildFixCount']} / 自定义逻辑 {manifest['customLogicCount']}）")
    for e in entries:
        print(f"  {e['hunks']:3d} hunk  {e['source']}  {e['note']}")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
