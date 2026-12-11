# AGENTS.md — 接手本工程前必读

本文件是**面向接手者（人或 AI）的操作手册**：工程边界、决策规则、可执行流程、硬禁忌、验收标准。方案总览、目录细节与实测数字以 `README.md` 为唯一真相源；原理、证据链、设计依据、版本更新决策树与故障排查详见 `docs/DESIGN.md`。冲突时以 README 与磁盘实测为准，命令以本文件为准。

## 0. 一句话定位

《下一站江湖Ⅱ》（Unity 2021.2.2f1 / Mono）的 **DLL 逻辑改造工程**：改 `src/` 的反编译 C# → `dotnet build` 生成 `Assembly-CSharp.dll` → `tools/deploy.py` 替换正式游戏目录里的同名 DLL。**工程内没有游戏目录复制品**，测试直接在用户正式游戏目录进行。

链路：`改 src/ → 编译 → 生成补丁 → 部署 → 验证 → git commit`。改动检测由 git 基线 tag 负责，补丁集负责离线重放与版本迁移。

## 1. 接手后先做三项只读检查

```
git log --oneline --decorate --all          # 必须能看到 tag baseline/original
git status --short                          # 应为空；非空先弄清来源再动手
python patches/build_patches.py --help      # 确认工具可用；正式生成时去掉 --help
```
**差异基线 = 提交 `9c1be13` / tag `baseline/original`**（`git rev-parse baseline/original` 应输出 `9c1be130c587e9cbbbd91881c1ee681c7bed7639`）。完整差异：`git diff --name-only baseline/original -- src/`（文件清单）、`git diff baseline/original -- src/`（内容）、`git ls-files --others --exclude-standard src/`（新增未跟踪文件）。`python patches/build_patches.py` 内部就是用这个 tag；**不是跟 `HEAD` 或 `baseline/` 目录比**。

再看 `patches/manifest.json` 的 `baselineSource`（应为 `git:baseline/original`）与 `entryCount`（初始 7）。环境：`dotnet` 9.x、`python` 3.13、`git`，仓库本地 `core.autocrlf=false`，无需 Unity Editor / 联网 NuGet。

## 2. 目录职责

| 路径 | 用途 | 能否改 |
|---|---|---|
| `src/` | 3018 个 `.cs`，全部日常逻辑改动在此 | 改方法体 / 加私有方法 |
| `baseline/` | 纯原版源码**冷备份**，不参与任何对比 | **不要改、不要删** |
| `refs/game`、`refs/unity` | 261 个编译引用 DLL | 仅版本更新且引用集变化时更新 |
| `patches/` | `build_patches.py`（生成）、`apply_patches.py`（重放）、`manifest.json` + `*.json` + `*.diff` | 由脚本写，不手工编 |
| `tools/deploy.py` | 编译 + 备份 + 替换正式游戏目录 DLL + 校验 + 回滚 | 一般不改 |
| `tools/restore.py` | 从游戏 DLL 还原反编译源码与引用 | 一般不改 |
| `tools/dotnet-tools/` | `ilspycmd.exe` 9.1.0.7988 及依赖 | 不改 |

`bin/ obj/ backups/ deploy.config.json restore_out/` 被 `.gitignore` 排除。远端 `origin` = `https://github.com/tanjiazhang/next-jh.git`。

## 3. 接到需求先判类（决策规则）

| 需求 | 载体 | 本工程怎么做 |
|---|---|---|
| 改战斗/技能/任务/背包/移动等 C# 逻辑 | `Assembly-CSharp.dll` → `src/` | 改对应 `.cs` 方法体，编译 + 部署 |
| 改 UI 窗口**行为**（按钮回调、开关条件、数据填充、刷新、快捷键） | `src/*View.cs`、`src/SweetPotato/FormManager.cs` | 同上，这是 DLL 方案最擅长的 |
| 改数值、对话、物品、条件、本地化文本 | `<游戏目录>\下一站江湖Ⅱ_Data\StreamingAssets\DB\db1.txt`（212 张表）、`db2*.txt`（`stringlang`） | 改明文数据，**不用重编译 DLL**；格式 `节名|行数` + `#` 分隔，UTF-8 |
| 改图脚本玩法 | `Graphml/Bin/*.bytes`（6396 条，在 `Prefab/prefabmix.assetbundle` 内） | 数据驱动脚本，格式规范见旧工作区 `D:\work\next-jh\reconstruction\Scripts\SCRIPT_FORMAT.md` |
| 改 UI **布局/图片/字号/颜色/按钮绑定哪个回调** | AssetBundle 的 prefab（RectTransform / Image / TMP / `OnClick`）+ 图集 | **本工程不覆盖**，需另一条资源链路；旧工作区 `web/game/assets/ui/` 有 255 界面描述、5461 精灵 |

判不准时先 `grep` `src/` 里的类名与方法名确认归属，不要凭命名猜。

## 4. 日常任务标准流程

```
# 1. 改逻辑（例：src/LoginView.cs:62 OnButtonNewGame）
# 2. 编译并部署到正式游戏目录（deploy.py 内部会编译）
python tools/deploy.py --game-dir "<正式游戏目录>"      # 首次指定一次，之后直接 python tools/deploy.py
# 3. 固化改动到补丁集（每加一处改动就跑，别拖）
python patches/build_patches.py
# 4. 验收：见第 7 节
# 5. 提交
git add -A && git commit -m "logic: <改动说明>"
```

`build_patches.py` 的清单来自 `git diff --name-only baseline/original -- src/` ∪ `git ls-files --others --exclude-standard src/`，**改动被 commit 之后仍在清单里**，所以第 3 步与第 5 步先后顺序不影响完整性。

部署辅助：`--dry-run` 看计划、`--status` 比对哈希、`--no-build` 用已有产物、`--rollback` 从 `backups/` 恢复。只替换 `<游戏目录>\下一站江湖Ⅱ_Data\Managed\Assembly-CSharp.dll` 一个文件，替换前自动备份、替换后读回 SHA256 校验，游戏进程运行时拒绝替换。

## 5. 游戏版本更新（完整流程）

**目标**：官方换掉整个 `Assembly-CSharp.dll` 后，把本工程所有自定义改动无损迁到新版，并把基线切到新版。

```
# 步骤 1：还原新版源码与引用（独立输出目录，不覆盖工程）
python tools/restore.py --game-dir "<新版游戏目录>" --out restore_out/v2
#   通过标准：restore.json 里 decompiledCs ≈ 3018、refs/game 193、refs/unity 68

# 步骤 2：干跑看结论
python patches/apply_patches.py --target restore_out/v2/decompiled --check
#   APPLIED(干跑显示 OK) = 官方没改该文件，改动 100% 无损
#   UNCHANGED = 已是补丁态
#   CONFLICT  = 官方改过同一文件 → 走步骤 2b，不要强行覆盖

# 步骤 2b（仅 CONFLICT 时）：按提示的同名 .diff，把自定义 hunk 手工合进新版同名文件，
#      编译验证后再继续；无法自动做三方语义合并，这是刻意的安全行为。

# 步骤 3：正式重放
python patches/apply_patches.py --target restore_out/v2/decompiled

# 步骤 4：把重放结果装进工程（只复制 .cs；引用集有变化再同步 refs）
python - <<'PY'
from pathlib import Path
import shutil
src, dst = Path('restore_out/v2/decompiled'), Path('src')
shutil.rmtree(dst); dst.mkdir()
n = 0
for p in src.rglob('*.cs'):
    q = dst / p.relative_to(src); q.parent.mkdir(parents=True, exist_ok=True)
    shutil.copy2(p, q); n += 1
print('已装入', n, '个 .cs')
PY
# 引用集变化时：把 restore_out/v2/refs/game|unity 覆盖到 refs/game|unity，并核对 csproj 的 164 个 HintPath

# 步骤 5：编译 + 部署 + 验收
dotnet build Assembly-CSharp.csproj -c Release --nologo -v:m -t:Rebuild
python tools/deploy.py --game-dir "<新版游戏目录>"
#   通过标准：0 错误；deploy --status 显示一致；Player.log 启动链无 TypeLoad/MissingMethod/FileLoad/DllNotFound

# 步骤 6：把基线切到新版（两步提交，与初始化时同一模式）
git add -A && git commit -m "v2: 迁移自定义改动"
python - <<'PY'
from pathlib import Path
import shutil
src, dst = Path('restore_out/v2/decompiled'), Path('src')
shutil.rmtree(dst); dst.mkdir()
for p in src.rglob('*.cs'):
    q = dst / p.relative_to(src); q.parent.mkdir(parents=True, exist_ok=True)
    shutil.copy2(p, q)
PY
git add src && git commit -m "baseline: v2 原版反编译源码" && git tag baseline/v2
python patches/apply_patches.py --target src --check
python patches/apply_patches.py --target src
python patches/build_patches.py --tag baseline/v2
git add -A && git commit -m "v2: 以新 tag 重建补丁集"
```

步骤 6 的语义：先提交含改动的工作态 → 临时把 `src/` 换成**纯新版源码**、提交并打新 tag → 重放补丁回 `src/` → 以新 tag 重建补丁集。此后 `baseline/original` 保留为历史锚点，新 diff 口径走 `baseline/v2`：**此后每次 `build_patches.py` 都必须带 `--tag baseline/v2`**，或把 `build_patches.py` 的 `DEFAULT_TAG` 改成 `baseline/v2` 并同步改 README / 本文件后提交，否则会退回用旧 tag 算差异。

降级路径：无 git 环境或临时验证时 `python patches/build_patches.py --baseline <反编译目录>`，退回全量扫描。

## 6. 硬禁忌

1. **tag `baseline/original`（及后续 `baseline/v2`）永不移动、不重建**；`.gitattributes` 的 `* -text` 与 `core.autocrlf=false` 不能改，否则基线字节漂移、双哈希判定全错（`README.md` 第 1/8 节有取证）。
2. **不改类名、命名空间、`[SerializeField]` 字段名**（如 `BagTipView.cs:59` 的 `btn_Mask`）：prefab 的 `m_Script` GUID 与序列化字段绑定，改了会 Missing Script / 控件丢失。
3. 只用 `netstandard2.1` 可用 API（运行时是 Unity 自带 Mono 6.13），不用 .NET 6+ 新 API；程序集名保持 `Assembly-CSharp`。
4. **不删除 `.cs`**：`build_patches.py` 会明确报 FAIL 而非静默跳过。新增 `.cs` 会被 `ls-files --others` 捕获并进补丁集。
5. 不动游戏目录里除 `_Data/Managed/Assembly-CSharp.dll` 之外的任何文件；`baseline/` 是冷备份，脚本不读取它。
6. 别把 ilspycmd 原始产物整目录覆盖回 `src/`（会丢 8 处编译修补），用 `apply_patches.py` 重放。
7. **不执行 `git push`**，除非用户明确要求；远端已配置。
8. 不修改 `.gitignore` 里排除的本机配置/备份，不提交 `deploy.config.json`（含本机绝对路径）。

## 7. 验收标准（结论必须带证据）

| 检查 | 通过标准 |
|---|---|
| 编译 | `0 错误 / 66 警告`，产物 `bin/Assembly-CSharp.dll` 8,234,496 B（无自定义改动时 SHA256 `6eedcbe2…6a70`） |
| 补丁集 | `python patches/build_patches.py` 输出的条目数、`kind` 分类与本次改动一致；`manifest.json` 的 `baselineSource` 为 `git:<当前tag>` |
| 迁移闭环 | `restore.py` 还原 → `apply_patches.py --target <还原目录> --check` 冲突 0 → 重放 → 结果与 `src/` 3018 个 `.cs` **逐字节全等** |
| 字节口径 | `git show <tag>:src/<文件>` 与工作树文件字节一致（CRLF 不变） |
| 部署 | `python tools/deploy.py --status` 显示游戏 DLL 与工程产物一致；`Player.log` 的 `InitGame end` / `LoadingLoginScene` 存在、加载异常 0 |
| 仓库 | `git status --short` 为空（改动已提交） |

## 8. 常见任务速查

- **改某 UI 窗口的按钮行为**：`grep -n "On" src/<名字>View.cs` 找回调 → 改方法体 → 第 4 节流程。
- **改窗口上的文字**：改 `db2.txt` 的 `stringlang`，不动 DLL。
- **改按钮位置/图片/绑定关系**：资源侧的 prefab，本工程做不到，见第 3 节。
- **加了改动但忘了 `build_patches.py`**：补丁集缺这一项，版本更新时该改动不会迁移；补跑即可（清单由 git 提供，不漏）。
- **部署后想恢复**：`python tools/deploy.py --rollback`。
- **确认新 DLL 是否生效**：`--status` 比哈希；或 `tools/dotnet-tools/ilspycmd.exe -t <类名> "<游戏目录>\...\Assembly-CSharp.dll"` 反编译看 IL。

## 9. 定制版本号（所有对话必须遵守）

**唯一真相源**：`src/CustomVersion.cs` 的 `CustomVersion.Text`。

1. 只要本工程有任何改动（`src/` 逻辑、新增/删除 `.cs`、`patches/`、`AGENTS.md` / `README.md` / `docs/`、`db1.txt` / `db2*.txt` 明文数据、工具脚本），**当次对话必须把版本号尾号 +1**（如 `v0.3` → `v0.4`），并随本次改动一起编译、固化补丁、部署；一次对话内多步改动只递增一次。
2. 显示位置：游戏内左下角由 `src/AppGame.cs` 的 `OnGUI()` 用 `GUI.Label` 常显 `CustomVersion.Text`；登录界面 `banbentext`（`src/SweetPotato/LoginViewNew.cs` 初始化末尾 `SetLocalText(1172, ...)`）也追加同一常量。文本保持纯 ASCII `Custom vX.Y`（IMGUI 默认字体没有中文字形）；不为此新增 UI 控件、不改 prefab。
3. 每次交付汇报必须写明当前版本号；验收时除第 7 节各项外，还要确认登录界面左下角显示的是新版本号。
4. 禁止只改逻辑不更版本号，禁止在其它文件硬编码第二份版本号。
