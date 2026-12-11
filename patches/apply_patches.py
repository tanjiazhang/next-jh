#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""把补丁集完整重放到新版本的反编译源码目录。

用法：
  python patches/apply_patches.py --target <新反编译目录> --check   # 干跑，只报告
  python patches/apply_patches.py --target <新反编译目录>           # 正式应用

策略（整文件替换 + 基线哈希校验，避免短片段歧义）：
  目标哈希 == modifiedSha256  -> UNCHANGED，已是补丁后状态
  目标哈希 == baselineSha256  -> APPLIED，直接写入补丁里的修改后全文（改动 100% 无损迁移）
  其它                        -> CONFLICT，官方改过该文件，按同名 .diff 人工对齐后再用 build_patches.py 重建补丁集
"""
from __future__ import annotations

import argparse
import hashlib
import json
import sys
from pathlib import Path

HERE = Path(__file__).resolve().parent
MANIFEST = HERE / "manifest.json"


def sha(b: bytes) -> str:
    return hashlib.sha256(b).hexdigest()


def main() -> int:
    ap = argparse.ArgumentParser(description="重放逻辑改动补丁到新版本反编译源码")
    ap.add_argument("--target", required=True, help="新版本 ilspycmd 反编译出的源码目录")
    ap.add_argument("--check", action="store_true", help="干跑，不写文件")
    ap.add_argument("--json", help="可选：把结果写成 JSON 文件")
    args = ap.parse_args()

    target = Path(args.target)
    if not target.is_dir():
        print("[FAIL] 目标目录不存在:", target, file=sys.stderr)
        return 2
    mf = json.loads(MANIFEST.read_text(encoding="utf-8"))
    results = []
    applied = conflicts = unchanged = 0

    for e in mf["entries"]:
        rel = e["source"]
        f = target / rel
        rec = {"source": rel, "status": "", "reason": "", "note": e["note"], "diff": e["diff"]}
        if not f.is_file():
            # 补丁集里的新增文件：目标不存在属预期，按补丁正文创建
            p_new = json.loads((HERE / e["patch"]).read_text(encoding="utf-8"))
            if e.get("isNew") and p_new.get("isNew") and f.parent.is_dir():
                rec["status"] = "OK" if args.check else "APPLIED"
                rec["reason"] = "干跑可新建（补丁标记为新增文件）" if args.check else "已创建新增文件"
                applied += 1
                if not args.check:
                    f.write_bytes(p_new["modifiedText"].encode("utf-8"))
            else:
                rec["status"] = "CONFLICT"
                rec["reason"] = "目标文件不存在（新版本可能改了文件名/命名空间）"
                conflicts += 1
            results.append(rec)
            continue
        raw = f.read_bytes()
        digest = sha(raw)
        p = json.loads((HERE / e["patch"]).read_text(encoding="utf-8"))
        if digest == e["modifiedSha256"]:
            rec["status"] = "UNCHANGED"
            rec["reason"] = "已是补丁后状态"
            unchanged += 1
            results.append(rec)
            continue
        if digest != e["baselineSha256"]:
            rec["status"] = "CONFLICT"
            rec["reason"] = "目标文件与反编译基线不一致（官方改过该文件），请按 " + e["diff"] + " 人工对齐后重建补丁集"
            conflicts += 1
            results.append(rec)
            continue
        rec["status"] = "OK" if args.check else "APPLIED"
        rec["reason"] = "干跑可应用（基线一致）" if args.check else "已整文件写入补丁后内容"
        applied += 1
        if not args.check:
            f.write_bytes(p["modifiedText"].encode("utf-8"))
        results.append(rec)

    summary = {"target": str(target), "check": args.check, "total": len(results),
               "applied": applied, "conflicts": conflicts, "unchanged": unchanged, "results": results}
    print(f"补丁重放：共 {len(results)} 项 / 可应用 {applied} / 冲突 {conflicts} / 已是补丁态 {unchanged}" + ("（干跑）" if args.check else ""))
    for r in results:
        print(f"  {r['status']:<10} {r['source']}  {r['reason']}")
    if args.json:
        Path(args.json).write_text(json.dumps(summary, ensure_ascii=False, indent=2), encoding="utf-8", newline="\n")
    return 1 if conflicts else 0


if __name__ == "__main__":
    raise SystemExit(main())
