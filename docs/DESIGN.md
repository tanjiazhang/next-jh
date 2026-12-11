# 详细设计：下一站江湖Ⅱ DLL 逻辑改造工程

本文描述**原理、证据与设计依据**，供接手者理解"为什么这样做"。三份文档的分工：

| 文档 | 职责 | 何时读 |
|---|---|---|
| `README.md` | 方案总览、目录细节、实测数字的**唯一真相源** | 想了解工程全貌 |
| `AGENTS.md` | 操作流程、决策规则、完整可执行命令、硬禁忌、验收标准 | 接手后动手前 |
| `docs/DESIGN.md`（本文） | 逆向链路、基线/补丁机制内部、版本更新决策树、故障排查 | 需要理解原理或遇到异常 |

命令以 `AGENTS.md` 为准，数字以 `README.md` 与磁盘实测为准；本文不重复维护这两者。

---

## 1. 工程目标与边界

### 1.1 目标

把游戏主程序集 `Assembly-CSharp.dll` 的托管逻辑反编译成可编译 C# 工程，使"改逻辑 → 重新编译 → 替换进正式游戏目录 → 运行验证"成为可重复、可 git 管理、可跨游戏版本迁移的常规开发流程。

### 1.2 明确不做的事

- 不含游戏目录复制品（18.76 GiB 的 `ModdedGame` 副本属于旧工作区，不在本工程）；测试直接在用户正式游戏目录进行。
- 不还原 Unity 工程、不还原美术/Shader/动画状态机、不做 Web 复刻（旧工作区 `web/` 已放弃）。
- 不反编译第三方 DLL、平台 SDK、Unity 引擎 DLL；它们只作编译引用。
- 不修改游戏目录里除 `_Data/Managed/Assembly-CSharp.dll` 之外的文件。

### 1.3 为什么选 DLL 重编译

游戏逻辑有三条可改路径，代价不同：

| 路径 | 能改什么 | 局限 |
|---|---|---|
| 改明文数据（`db1.txt` / `db2*.txt` / `*.bytes`） | 数值、对话、文本、图脚本玩法 | 不能改代码行为（如"不按方向键不能施展轻身功"这种输入判定） |
| 改 DLL（本工程） | 全部托管 C# 行为，含 322 个 View 类型的窗口逻辑 | 官方更新会整体换掉 DLL，改动需靠补丁迁移 |
| 改 AssetBundle 资源 | UI 布局、图片、按钮绑定、模型 | 另一条工具链，本工程不覆盖 |

选 DLL 重编译是因为游戏是 **Unity 2021.2.2f1 / Mono 后端、未混淆**：主程序集 8,232,448 B 是标准 .NET PE，ilspycmd 可还原 3018 个 `.cs`，且只需 8 处最小修补就能 0 错误重新编译。这比 IL2CPP 逆向或资源级复刻成本低得多。

---

## 2. 逆向链路：怎么从游戏得到这个工程

### 2.1 游戏构成取证

| 事实 | 证据 |
|---|---|
| Unity 2021.2.2f1、Mono 后端、无 `GameAssembly.dll` / `global-metadata.dat` | 旧工作区 `analysis/00_toolchain.md`、`02_assets_format.md` |
| 逻辑集中在 `Assembly-CSharp.dll`，其余 100+ DLL 为第三方/框架/引擎引用 | `_Data/Managed/` 目录、`ScriptingAssemblies.json` |
| 未混淆，符号明文可读 | ilspycmd `-p` 成功导出 3018 个 `.cs` |

### 2.2 反编译

```
tools\dotnet-tools\ilspycmd.exe -p --disable-updatecheck -o <输出目录> ^
  "<游戏目录>\下一站江湖Ⅱ_Data\Managed\Assembly-CSharp.dll"
```

`-p` 按命名空间建目录、每个类型一个 `.cs`，并生成一份原始 csproj。本工程 `baseline/` 与基线 tag 里的 `src/` 就是这份产物的全部 3018 个 `.cs`。工具版本 9.1.0.7988 及其 `.store` 依赖随工程提交，离线可用。

`tools/restore.py` 封装了这一步，并同时重建引用（见 2.3），版本更新时直接调用。

### 2.3 编译引用

| 目录 | 来源 | 数量 |
|---|---|---|
| `refs/game/` | 游戏 `_Data/Managed/*.dll`，**排除 `Assembly-CSharp.dll` 自身**，保留 `Assembly-CSharp-firstpass.dll` | 193 |
| `refs/unity/` | Unity Editor `Data/Managed/UnityEngine.dll` + `Data/Managed/UnityEngine/UnityEngine.*.dll` | 68 |

引擎引用优先取 Editor 版本（csproj 的 `UnityEngine.*` 指向 `refs/unity`）；无 Editor 时 `restore.py` 退化为取游戏 Managed 里的 `UnityEngine*.dll`，在报告里标注降级。把引用复制进工程是为了重定向 ilspycmd 原 csproj 中指向只读游戏目录的 HintPath，构建不依赖游戏目录。

### 2.4 csproj 关键设置与理由

`Assembly-CSharp.csproj` 含 **164 个 `<Reference>`**，全部用相对 `refs\` 的 HintPath：

| 设置 | 值 | 理由 |
|---|---|---|
| `AssemblyName` | `Assembly-CSharp` | 必须与原版一致，否则 Mono 找不到程序集 |
| `TargetFramework` | `netstandard2.1` | 与 ilspycmd 原 csproj 一致，SDK 自带引用程序集，**无需联网 NuGet** |
| `LangVersion` | `12` | 反编译产物使用 C#10 文件范围命名空间、C#11 内插字符串换行；9/10 会产生数千条 `CS8773`/`CS8967` |
| `EnableDefaultCompileItems` | `false` + `Compile Include="src\**\*.cs"` | 精确控制 3018 个源文件 |
| `AllowUnsafeBlocks` | `true` | 反编译产物含 unsafe / fixed |
| `GenerateAssemblyInfo`、`GenerateTargetFrameworkAttribute` | `false` | 避免重复程序集特性 |
| `Deterministic` / `DebugType none` / `Optimize` | `true` / `none` / `true` | 产物可复现 |
| `NoWarn` | 反编译固有警告列表 | 目标是 0 错误，不让固有警告淹没输出 |

框架 facade（`mscorlib`、`netstandard`、`System*`、`Mono.*` 等 28 个）被排除，避免与 netstandard2.1 隐式引用冲突。

### 2.5 8 处编译修补（7 个文件）

ilspycmd 产物不能原样编译，原因是反编译器信息丢失。这些是**还原必需修补，不是玩法改动**，也是 `src/` 相对基线 tag 的初始全部差异：

| 文件 | 修补 | 成因 |
|---|---|---|
| `DamageableExample.cs`、`ExampleDamageable.cs`、`UnityEngine.UI\ToggleEx.cs` | `[SpecialName]` 显式接口 getter 方法 → 属性 | ilspycmd 把显式接口属性输出成方法 |
| `MapViewNew.cs`、`XuanShangBangView.cs` | 加 `using Sequence = DG.Tweening.Sequence` | 工程同时引用 DOTween 与 Unity.VisualScripting，同名类型二义 |
| `PatchManager.cs` | 用方法四个参数替换遗漏的 `<>c__DisplayClass56_0` 闭包字段 | 反编译器遗漏闭包类定义 |
| `SweetPotato\PlayerEntity.cs`（2 处） | `Math.Clamp` 补显式 `sbyte`/`int` 转换 | netstandard2.1 `Math.Clamp` 重载二义 |

逐处 unified diff 见 `patches/*.diff`，补丁正文见 `patches/*.json`。`build_patches.py` 的 `BUILD_FIX` 集合只用于给这几个文件打「编译修补」标签，**不决定差异对比范围**。

### 2.6 编译与可加载性验收

- `dotnet build -c Release -t:Rebuild`：**0 错误 / 66 警告**，约 8.5 秒；产物 `bin/Assembly-CSharp.dll` 8,234,496 B，SHA256 `6eedcbe26853de4767f690356835412548d4ff55720141f4d0b6334904a6ba70`。
- 该哈希与旧工作区最初重建 DLL **字节一致**，证明本工程 `src/` 不含任何玩法改动残留。
- 旧工作区 `analysis/05_recompile.md` 用 Unity 自带 Mono 6.13 的 `ikdasm` 完整反汇编验证 PE 可加载；`analysis/06_runtime.md` 与 `Runtime/evidence/mvid_proof.txt` 用栈帧 MVID 证明 Mono 加载的是重建程序集，`Player.log` 走到 `InitGame end` / `LoadSceneComplete LoadingLoginScene`，`TypeLoadException` / `MissingMethodException` / `FileLoadException` / `DllNotFoundException` 全 0。

---

## 3. 工程结构与数据流

### 3.1 三层真相源

| 层 | 载体 | 职责 |
|---|---|---|
| 差异检测真相源 | git tag `baseline/original` = 提交 `9c1be13`（完整 SHA `9c1be130c587e9cbbbd91881c1ee681c7bed7639`）的 tree，内含纯原版 3018 个 `.cs` | 回答"哪些文件改了、改动前原始字节是什么" |
| 冷备份 | `baseline/` 目录 | 最原始干净源码备份，特殊情况（git 历史损坏、核对 ilspycmd 产物）使用，**脚本不读取** |
| 迁移真相源 | `patches/manifest.json` + `*.json` 补丁正文 | 含 `baselineSha256`、`modifiedSha256`、`modifiedText` 全文，自包含、离线可重放 |

### 3.2 一次改动的完整数据流

```
编辑 src/<类>.cs
   ↓ git diff --name-only baseline/original -- src/   （git 对象模型给出改动集合，不靠清单）
python patches/build_patches.py
   ↓ 每个改动文件：git show <tag>:src/<path> 取基线字节 → 算双哈希 → 写 *.json / *.diff / manifest
dotnet build → bin/Assembly-CSharp.dll
   ↓ tools/deploy.py：备份游戏旧 DLL → 替换 → 读回 SHA256 校验
启动游戏 / Player.log / --status 验证
   ↓
git add -A && git commit
```

关键点：`build_patches.py` 的候选清单来自 `git diff --name-only <tag> -- src/` ∪ `git ls-files --others --exclude-standard src/`。因为 tag 不随 HEAD 移动，**改动被 commit 之后仍在清单里**，所以"先提交还是先生成补丁"不影响完整性。

---

## 4. 基线与补丁机制（设计细节）

### 4.1 为什么用 git tag 而不是物理目录或记录清单

早期方案是"物理 `baseline/` 全量扫描"，实测代价：枚举 3018 个 `.cs` 15.6 ms，全量读+比较+差异哈希 **3264.9 ms / 31.4 MiB / 6036 次文件读取**。绝对成本不算致命，但在 git 工程里用第二份物理目录当基线属于职责重复。

若改用"把改动文件记进 manifest 当候选清单"，则有漏记风险；若用 `git diff HEAD`，改动一经 commit 就为空、必然漏。正确锚点是**不可移动的基线 tag**：由 git 的 tree 比较保证不漏，且只处理 N 个差异文件（当前 N=7）。

### 4.2 换行口径陷阱（必须守住）

本机 git 默认 `core.autocrlf=true`。实测 `src/AGGlobalSettings.cs`：工作树 1413 B / 60 CRLF，被转换后 git 对象 1353 B / 0 CRLF — **字节不等**。若用 `git show` 出的字节算 `baselineSha256`，所有双哈希判定会全部失真。

工程因此加了 `.gitattributes` 的 `* -text`（禁用换行转换，不影响 `git diff` 的文本差异能力）并设置仓库本地 `core.autocrlf=false`。验收证据：tag 里 `src/` 的 3018 个文件与 `baseline/` 冷备份 **git blob 哈希全等，0 不一致**。这两项配置与 tag 一样不可改动。

### 4.3 双哈希判定（`apply_patches.py`）

| 目标文件状态 | 判定 | 行为 |
|---|---|---|
| 哈希 `== modifiedSha256` | `UNCHANGED` | 已是补丁态 |
| 哈希 `== baselineSha256` | `APPLIED` | 官方没改这个文件，写入 `modifiedText` 全文，**改动 100% 无损** |
| 其它 | `CONFLICT` | 官方改过同一处，停止并指向同名 `.diff`，绝不静默覆盖 |
| 补丁 `isNew` 且目标不存在 | `APPLIED` | 创建新增文件（父目录存在时） |

`--check` 干跑与正式应用判定逻辑完全一致，便于先看结论。

### 4.4 为什么整文件替换而不是短 hunk 合并

早期尝试过"按短文本块替换"的自测，同一片段在重复代码里出现**匹配 0 / 6 / 9 次**的歧义，无法可靠重放。改为"基线哈希锚定 + 整文件写入补丁全文"后，自测 7/7 逐字节一致；冲突时明确报出而不是猜。`patches/*.diff` 保留给人读，用于人工对齐。

### 4.5 补丁正文格式

`patches/<源文件名，路径分隔符换 __>.json` 字段：

| 字段 | 含义 |
|---|---|
| `source` | 相对 `src/` 的路径 |
| `baselineSha256` | 纯原版文件哈希（新增文件为空串） |
| `modifiedSha256` | 补丁后文件哈希 |
| `isNew` | 是否为新增文件 |
| `modifiedText` | 修改后全文（UTF-8，保留原始 CRLF） |
| `hunks` | `difflib.SequenceMatcher` 得到的差异块，含 `tag` / `baseLine` / `before` / `after` |

`manifest.json` 另有 `schema`、`generated`、`baselineSource`（`git:<tag>` 或 `dir:<路径>`）、`baselineTag`、`entryCount`、`buildFixCount`、`customLogicCount`、`newFileCount`、`workflow`。

### 4.6 边界

- 新增 `.cs`：`git ls-files --others` 捕获 → 补丁标 `isNew` → 重放时创建文件（沙盒实测 1/1）。
- 删除 `.cs`：**不支持**，`build_patches.py` 明确报 FAIL 并列出文件，不静默跳过。
- `--baseline <目录>`：无 git 环境或"以新版反编译目录为新基线"时降级为全量扫描。
- `--tag <tag>`：切换基线 tag 时指定；默认值在 `build_patches.py` 的 `DEFAULT_TAG`。

---

## 5. 游戏版本更新：决策与执行

### 5.1 会发生什么

官方更新整体替换 `Assembly-CSharp.dll`，重新反编译出的 3018 个 `.cs` 是**新基线**；旧 `src/` 里的自定义改动若不迁移会全部丢失。可能同时发生：官方改了某个被我们改过的文件（冲突）、新增/删除引用 DLL、改了类名或命名空间。

### 5.2 决策树

完整可执行命令与逐步通过标准在 `AGENTS.md` 第 5 节（步骤 1～6），此处只列判定逻辑：

```
restore.py 还原新版 → apply_patches.py --check
   ├─ 全部 OK/UNCHANGED、冲突 0  → 正式重放 → 装入 src/ → 编译部署 → 切基线（5.4）
   └─ 出现 CONFLICT             → 5.3 分类处理 → 回到 --check 直到冲突 0
```

### 5.3 CONFLICT 分类与处理

| 类型 | 现象 | 处理 |
|---|---|---|
| 官方改了同一文件但不含我们的 hunk | `目标文件与反编译基线不一致` | 打开提示的 `*.diff`，把自定义 hunk 手工合进新版同名文件，编译验证 |
| 新版本改了文件名/命名空间 | `目标文件不存在` | 找到新位置，人工迁移改动，随后重建补丁集 |
| 引用集变化 | 编译报缺引用 / `MSB3245` | 用 `restore.py` 产出的 `refs/game|unity` 更新 `refs/`，核对 csproj 164 个 HintPath |

无法自动做三方语义合并，报冲突是刻意的安全行为。绝不静默覆盖官方改动。

### 5.4 切换基线 tag 的两步提交模式

新基线 tag 必须打在"**纯新版反编译源码**"的提交上，否则 `git diff <tag> -- src/` 会把我们的改动当作基线内容、补丁集会漏掉它们。所以顺序固定：

1. 提交含改动的工作态（保存成果）；
2. 临时把 `src/` 换成纯新版源码 → 提交 → 打 `baseline/v2`；
3. `apply_patches.py --target src` 重放改动；
4. `build_patches.py --tag baseline/v2` 以新 tag 重建补丁集（此时 `baselineSha256` 变为新版原版文件哈希）；
5. 提交。

此后每次 `build_patches.py` 都要带 `--tag baseline/v2`，或改 `DEFAULT_TAG` 并同步 README / AGENTS 后提交。`baseline/original` 保留为历史锚点。

### 5.5 迁移后验收清单

- `0 错误 / 66 警告`；`deploy.py --status` 显示游戏 DLL 与产物一致；
- `Player.log` 有 `InitGame end` / `LoadingLoginScene`，加载异常 0；
- `restore.py` → `apply_patches --check`（冲突 0）→ 重放 → 结果与 `src/` 3018 个 `.cs` 逐字节全等；
- `refs/game 193`、`refs/unity 68` 与工程 `refs/` 哈希全等；
- `git status --short` 为空。

### 5.6 本轮实测闭环

`restore.py` 从游戏原版 DLL 还原出 3018 个 `.cs` + 193/68 引用 → `apply_patches --check` 得 `7/7 可应用 / 0 冲突` → 重放 `APPLIED 7` → 结果与 `src/` **内容不一致 0**、两侧文件集合相同；`refs` 哈希全等。`git diff --name-only baseline/original -- src/` 列出的 7 个文件全部位于第二次提交，证明已 commit 的改动不会被漏。

---

## 6. 游戏逻辑的构成与可改范围

### 6.1 四层载体

| 层 | 载体 | 规模 | 改动方式 |
|---|---|---|---|
| 托管 C# 主逻辑 | `Assembly-CSharp.dll` → `src/` | 3018 个 `.cs` / 3502 个类型声明 | 本工程：改方法体 → 编译 → 部署 |
| 数据表 | `StreamingAssets/DB/db1.txt` | 212 张表 / 971,854 行，格式 `节名\|行数` + `#` 分隔，UTF-8 | 明文直接改，无需重编译（`reconstruction/Data/IMPORT_REPORT.json`） |
| 本地化文本 | `db2*.txt` 的 `stringlang` | 21 万条，5 语言 | 明文直接改（`LocalMgr.cs` 读取） |
| 图脚本 | `Graphml/Bin/*.bytes` | 6396 条字节码 | 数据驱动玩法，格式规范见 `reconstruction/Scripts/SCRIPT_FORMAT.md` |
| UI/场景资源 | AssetBundle prefab / 图集 / 字体 | 255 个界面描述、5461 精灵 | 另一条资源链路，本工程不覆盖 |
| 引擎与原生 | Unity 运行时、`lib_burst_generated.dll`、24 个 x86_64 原生 DLL、平台 SDK | — | 不可还原源码，只作引用 |

### 6.2 UI 窗口分三层

`src/` 里 UI 类非常齐全：含 `View` 322、`Panel` 75、`Form` 44、`UI` 152、`Layer` 56、`Controller` 34、`Manager` 103 个类型；框架在 `src/SweetPotato/FormManager.cs`（519 行）、`MainUILayer.cs`、`UILayerStack.cs`。

| 想改什么 | 在哪 | 本工程 |
|---|---|---|
| 按钮回调、窗口开关条件、数据填充/刷新、快捷键 | `src/*View.cs` 的方法体 | **能改**，DLL 方案最擅长 |
| 窗口文字 | `db2.txt` 的 `stringlang` | **能改**，不动 DLL |
| 布局、控件位置尺寸、图片、字号颜色、按钮绑定哪个回调 | AssetBundle prefab 的 RectTransform / Image / TMP / `OnClick` | **不覆盖** |

证据锚点：`src/LoginView.cs:62` `OnButtonNewGame()`、`:64` `FormManager.Instance.Find("FileView")`；`src/BagTipView.cs:59` `public Button btn_Mask`、`:117` `onClick.AddListener(CloseBag)`、`:120` `OnOpen()`、`:310` `RefreshBag()`；`src/SweetPotato/FormManager.cs:354` `Create(string prefabPathName, ...)` 与 `:332` `Object.Instantiate(prefab)` — 窗口实例由 prefab 生成，控件引用是 DLL 里的序列化字段，但控件对象与 `OnClick` 绑定在 prefab 里。

### 6.3 硬约束（尤其改 UI 时）

- **不改类名、命名空间、`[SerializeField]` 字段名**（如 `btn_Mask`）：prefab 的 `m_Script` GUID 与序列化字段名绑定控件，改了会 Missing Script / 控件丢失。
- 只用 `netstandard2.1` API（运行时 Mono 6.13），程序集名保持 `Assembly-CSharp`。
- 不删除 `.cs`；新增 `.cs` 会进补丁集。
- 不把 ilspycmd 原始产物整目录覆盖回 `src/`（会丢 8 处编译修补），用 `apply_patches.py` 重放。

---

## 7. 部署脚本内部机制（`tools/deploy.py`）

| 阶段 | 行为 |
|---|---|
| 定位 | `--game-dir` / `deploy.config.json` / 环境变量 `NEXTJH_GAME_DIR` / 候选目录自动探测；多候选时要求显式指定一次 |
| 前置检查 | 目标 `<游戏目录>\下一站江湖Ⅱ_Data\Managed\Assembly-CSharp.dll` 与 exe 存在；`tasklist` 检测游戏进程，运行中拒绝替换 |
| 编译 | `dotnet build -c Release -t:Rebuild`，失败打印最后 30 行；产物校验 `MZ` 头 |
| 备份 | 旧 DLL 复制到 `backups/<时间戳>_<原哈希前8位>/`，附 `backup.json`（时间、游戏目录、前后哈希） |
| 替换 | 只写目标 DLL 一个文件；`PermissionError` 时保留备份并提示 `--rollback` |
| 校验 | 读回 SHA256 与产物比对，不一致即报错 |
| 回滚 | `--rollback` 从 `backups/` 最近一次备份恢复 |

辅助参数：`--dry-run`（只报告）、`--status`（哈希比对）、`--no-build`（用已有产物）。`tools/deploy.bat` 是双击入口。

---

## 8. 验收与证据链

### 8.1 各层验收标准

| 检查 | 通过标准 |
|---|---|
| 编译 | 0 错误 / 66 警告，产物 8,234,496 B |
| 补丁集 | 条目数、`kind` 分类与本次改动一致；`baselineSource` = `git:<当前tag>` |
| 迁移闭环 | 还原 → `--check` 冲突 0 → 重放 → 与 `src/` 3018 个 `.cs` 逐字节全等 |
| 字节口径 | `git show <tag>:src/<文件>` 与工作树字节一致 |
| 部署 | `--status` 一致；`Player.log` 启动链存在、加载异常 0 |
| 仓库 | `git status --short` 为空 |

### 8.2 关键数字总表

| 项 | 值 |
|---|---|
| `src/` / `baseline/` | 各 3018 个 `.cs` |
| `refs/` | 261 个 DLL（game 193 / unity 68），csproj 164 个 Reference |
| 初始补丁集 | 7 个文件 / 8 个 hunk，全为编译修补，自定义逻辑 0 |
| 编译产物 | 8,234,496 B，SHA256 `6eedcbe2…6a70` |
| 原版 DLL | 8,232,448 B，SHA256 `b1c0169a…` |
| git | tag `baseline/original` 在纯原版源码提交；`origin` = `https://github.com/tanjiazhang/next-jh.git` |

### 8.3 故障排查

| 症状 | 原因 | 检查命令 |
|---|---|---|
| `CONFLICT` 大量出现 | 官方改过这些文件，或换行口径被破坏 | `git config --get core.autocrlf`；比对 `git show <tag>:src/<文件>` 与工作树字节 |
| 编译突然多出大量 `CS8773` / `CS8967` | `LangVersion` 被改低 | `grep LangVersion Assembly-CSharp.csproj` |
| `MSB3245` / 缺引用 | `refs/` 与新版 Managed 不同步 | 重跑 `restore.py`，核对 164 个 HintPath |
| 补丁集漏了某个改动 | 忘了跑 `build_patches.py`，或 tag 被移动 | `git diff --name-only <tag> -- src/` 与 `manifest.json` 的 `entries` 对照 |
| 部署后游戏仍像原版 | DLL 未替换 / 游戏进程占用 / 权限 | `python tools/deploy.py --status`；`Player.log`；`backups/` 最新 `backup.json` |
| `Missing Script` / 控件丢失 | 改了类名、命名空间或序列化字段名 | 对照 `baseline/` 的类型与字段声明 |
| 补丁重放短片段歧义 | 试图手工做 hunk 合并 | 用 `apply_patches.py` 的整文件替换，不要自己拼片段 |

---

## 9. 附录

### 9.1 命令索引

完整可执行序列见 `AGENTS.md` 第 4、5 节与 `README.md` 第 10 节。核心几条：

```
git log --oneline --decorate --all
git diff --name-only baseline/original -- src/
python patches/build_patches.py [--tag <tag> | --baseline <目录>]
python patches/apply_patches.py --target <目录> [--check]
python tools/restore.py --game-dir <游戏目录> --out restore_out
dotnet build Assembly-CSharp.csproj -c Release --nologo -v:m -t:Rebuild
python tools/deploy.py [--dry-run | --status | --rollback | --no-build]
```

### 9.2 旧工作区证据路径（`D:\work\next-jh\`，只读参考）

| 主题 | 路径 |
|---|---|
| 编译工程与 8 处修补 | `analysis/05_recompile.md` |
| Mono 加载与 MVID 证据 | `analysis/06_runtime.md`、`reconstruction/Runtime/evidence/mvid_proof.txt` |
| 逆向总报告 | `analysis/09_final_report.md` |
| 数据表导入报告 | `reconstruction/Data/IMPORT_REPORT.json` |
| 图脚本格式规范 | `reconstruction/Scripts/SCRIPT_FORMAT.md` |
| UI 界面与精灵清单 | `web/game/assets/ui/index.json`、`sprites_used.json` |

### 9.3 术语

- **基线 tag**：内容为纯原版反编译源码的 git tag，差异检测的锚点，永不移动。
- **编译修补**：反编译器信息丢失导致的 8 处最小源码修正，非玩法改动。
- **双哈希**：`baselineSha256`（原版文件）与 `modifiedSha256`（补丁后文件），冲突检测的判据。
- **图脚本**：`Graphml/Bin/*.bytes` 的栈式字节码，由 `AutomatScript.Execute` 解释，属数据驱动玩法。
- **冷备份**：`baseline/` 目录，只备份不被脚本读取。
