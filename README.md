# 下一站江湖Ⅱ 逻辑改造工程（DLL 重编译方案）

> **接手本工程请先读 `AGENTS.md`**（操作流程、决策规则、版本更新完整命令、硬禁忌、验收标准）；原理、证据链、设计依据与故障排查详见 `docs/DESIGN.md`。本文件是方案总览、目录细节与实测数字的唯一真相源。

本工程只负责**改造游戏逻辑 C# 并重新编译 `Assembly-CSharp.dll`**，不含任何游戏目录复制品。测试时直接用你自己的正式游戏目录，由 `tools/deploy.py` 把新 DLL 更新进去。

一句话链路：`改 src/ → dotnet build → tools/deploy.py 替换正式游戏目录的 DLL → 启动游戏验证`。**改动检测由 git 基线 tag 负责**，`patches/` 只负责把改动打包成可离线重放的补丁，`baseline/` 只是冷备份。

## 0. 差异基线速查（最重要的一条）

**当前 `src/` 与提交 `9c1be13`（tag `baseline/original`，完整 SHA `9c1be130c587e9cbbbd91881c1ee681c7bed7639`）对比，就是全部差异。** 该提交里 `src/` 是纯原版反编译的 3018 个 `.cs`，tag 永不移动；**不是跟 `HEAD` 比，也不是跟 `baseline/` 目录比**（后者只是冷备份）。

```
git rev-parse baseline/original                 # 应输出 9c1be130c...
git diff --name-only baseline/original -- src/  # 哪些文件改了（初始 7 个）
git diff --stat baseline/original -- src/       # 差异规模
git diff baseline/original -- src/              # 完整内容差异
git ls-files --others --exclude-standard src/   # 补上未跟踪的新文件
python patches/build_patches.py                 # 用同一 tag 生成可重放补丁集
```

`git diff <tag> -- src/` 比较的是 **tag 的 tree 与当前工作树**（含已提交与未提交的净差异），所以改动 commit 之后依然在差异里。`python patches/build_patches.py` 的 `DEFAULT_TAG` 就是 `baseline/original`；版本更新切到 `baseline/v2` 时用 `--tag` 指定（`AGENTS.md` 第 5 节）。也可用提交号 `9c1be13` 代替 tag，两者 `diff` 输出完全一致（已实测）。

游戏为 Unity 2021.2.2f1 / Mono 后端，逻辑集中在单个 `Assembly-CSharp.dll`（原版 8,232,448 B），其余 100+ 个 DLL 是第三方库与引擎引用，只作编译引用、不反编译。

## 1. 初始状态（已实测核对）

| 项 | 值 |
|---|---|
| git 历史 | `9c1be13` **tag `baseline/original`**：`src/` = 纯原版 3018 个 `.cs`；`a39183e` (master)：工程文件 + 7 文件 / 8 处编译修补 |
| `baseline/` | 3018 个原版反编译 `.cs`，**仅作最原始干净源码的冷备份**，不参与任何对比逻辑 |
| `src/` | 3018 个 `.cs` = 纯原版 + 仅 7 个文件 / 8 处「编译必需修补」 |
| 玩法改动 | **0 处**。轻身功「无方向即向前」与 `OnGUI` 左上角黄字探针**均未纳入本工程**（它们只存在于旧工作区 `D:\work\next-jh\reconstruction\ModdedGame`） |
| `refs/` | 261 个引用 DLL：`game/` 193、`unity/` 68；csproj 内 164 个 `<Reference>` |
| `Assembly-CSharp.csproj` | `netstandard2.1` / LangVersion 12 / AllowUnsafeBlocks / 164 个相对 `refs\` 的 HintPath |
| 编译 | `0 错误 / 66 警告`，约 8.5 秒；产物 `bin/Assembly-CSharp.dll` 8,234,496 B，SHA256 `6eedcbe26853de4767f690356835412548d4ff55720141f4d0b6334904a6ba70`（与最初重建 DLL 字节一致，证明源码无残留改动） |
| `patches/manifest.json` | 初始 7 个补丁 / 8 个 hunk，全部为「编译修补」，自定义逻辑 0 项；`baselineSource: git:baseline/original` |
| 换行口径 | `.gitattributes` 的 `* -text` + 仓库本地 `core.autocrlf=false`，保证 git 对象里的 `.cs` 与反编译原文件字节一致（双哈希判定依赖这一点） |
| 工程体积 | 约 114 MiB（不含被 `.gitignore` 排除的 `bin/obj` 等） |

## 2. 目录结构

| 路径 | 职责 | git |
|---|---|---|
| `src/` | 工作源码，所有逻辑改动都写在这里 | 提交 |
| `baseline/` | 纯净原版源码冷备份，永不在此改代码；脚本不读取它 | 提交 |
| `refs/game`、`refs/unity` | 编译引用 DLL，本地副本，构建不依赖游戏目录 | 提交 |
| `Assembly-CSharp.csproj` | 编译工程，HintPath 全部相对路径 | 提交 |
| `patches/` | `manifest.json`、`*.json`（补丁正文含修改后全文）、`*.diff`、`build_patches.py`、`apply_patches.py` | 提交 |
| `tools/dotnet-tools/` | `ilspycmd.exe` 9.1.0.7988 及其 `.store` 依赖（离线可用） | 提交 |
| `tools/deploy.py` | **编译 + 备份 + 更新正式游戏目录 DLL + 读回校验 + 回滚** | 提交 |
| `tools/restore.py` | 从游戏 DLL 还原反编译源码与引用（版本升级用） | 提交 |
| `tools/deploy.bat` | 双击入口，等价于 `python tools/deploy.py` | 提交 |
| `.gitattributes`、`core.autocrlf=false` | 禁用换行转换，守住字节级哈希口径 | 提交 / 本地配置 |
| `.gitignore` | 排除 `bin/ obj/ *.log backups/ deploy.config.json restore_out/ patches/_selftest/` | 提交 |
| `bin/`、`obj/` | 构建产物 | 忽略 |
| `backups/` | 每次替换前的游戏 DLL 备份 | 忽略 |
| `deploy.config.json` | 本机游戏目录（首次 `--game-dir` 后生成，含绝对路径） | 忽略 |

## 3. 环境与依赖

- `dotnet` 9.x（`TargetFramework=netstandard2.1`，SDK 自带引用程序集，无需联网 NuGet）
- `python` 3.13（仅标准库）
- `git`（**基线机制的真相源**）
- `tools/dotnet-tools/ilspycmd.exe`（ILSpy 9.1.0.7988，随工程提交）
- 不需要 Unity Editor、不需要许可证、不需要 WebGL/Web 运行时

仓库已初始化并打好基线 tag，直接 `git log --oneline --decorate --all` 可见两次提交与 tag。后续按常规开发提交即可；**tag `baseline/original` 永不移动、不重建**。

## 4. 日常开发流程

```
# 1. 改逻辑：编辑 src/<类>.cs（按命名空间分目录，如 SweetPotato\、ModSpace\）
# 2. 编译（deploy.py 内部会自动执行，也可单独跑）
dotnet build Assembly-CSharp.csproj -c Release --nologo -v:m -t:Rebuild

# 3. 更新到正式游戏目录（首次指定一次目录，之后会记住）
python tools/deploy.py --game-dir "D:\gamesrun\下一站江湖Ⅱ\下一站江湖Ⅱ"
python tools/deploy.py                      # 之后直接这一条

# 4. 固化本次改动到补丁集（重要：每加一处逻辑改动就跑一次）
python patches/build_patches.py

# 5. 提交
git add -A && git commit -m "logic: <改动说明>"
```

`build_patches.py` 的清单来自 `git diff --name-only baseline/original -- src/`，**改动被 commit 之后依然在清单里**（tag 不随 HEAD 移动），所以第 4 步与第 5 步的先后顺序不影响完整性。`deploy.py` 可先用 `--dry-run` 看计划、`--status` 比对哈希、`--rollback` 回滚。

改逻辑的**安全区**：方法体内的语句、新增私有方法、局部常量。战斗/技能/任务/背包/公式等典型类在 `AppGame.cs`、`SweetPotato\DataMgr.cs`、`WorldManager.cs`、`AutomatManager.cs`、`CallFunc.cs`、`BagSystem.cs`、`SpellAura.cs`、`PlayerStateComponent.cs` 等。

## 5. 怎么从游戏还原出项目源码

这套流程既解释了本工程是怎么来的，也是将来版本更新时重建基线的依据。已封装成 `tools/restore.py`，一条命令完成 5.1～5.3：

```
python tools/restore.py --game-dir "D:\gamesrun\下一站江湖Ⅱ\下一站江湖Ⅱ" --out restore_out
```

本轮实测输出：`3018` 个 `.cs`、`refs/game 193`、`refs/unity 68`，与工程内 `baseline/`、`refs/` 逐字节/哈希全等。

### 5.1 反编译主程序集

```
tools\dotnet-tools\ilspycmd.exe -p --disable-updatecheck -o restore_out\decompiled ^
  "<游戏目录>\下一站江湖Ⅱ_Data\Managed\Assembly-CSharp.dll"
```

`-p` 导出整个 C# 工程（每个类型一个 `.cs` 并按命名空间建目录）加一份原始 csproj。游戏未混淆，符号完整；本工程基线 tag 里的 `src/` 就是这份产物的全部 `.cs`。

### 5.2 编译引用 DLL

| 目录 | 来源 | 数量 |
|---|---|---|
| `refs/game/` | 游戏 `_Data/Managed/*.dll`，**排除 `Assembly-CSharp.dll` 自身**，保留 `Assembly-CSharp-firstpass.dll` | 193 |
| `refs/unity/` | Unity Editor `Data/Managed/UnityEngine.dll` + `Data/Managed/UnityEngine/UnityEngine.*.dll` | 68 |

`restore.py` 在无 Unity Editor 时会退化为取游戏 Managed 里的 `UnityEngine*.dll`；`--unity-editor` 可显式指定 Editor 目录。当前工程自带的 68 个引擎引用取自 2021.2.2f1c1 Editor，日常改逻辑无需重跑这一步。

### 5.3 csproj 关键设置

`Assembly-CSharp.csproj` 是把 ilspycmd 生成的 csproj 里指向只读游戏目录的 HintPath 全部重定向到 `refs\` 后的版本，关键项：

| 设置 | 值 | 原因 |
|---|---|---|
| `AssemblyName` | `Assembly-CSharp` | 必须与原版一致，否则 Mono 找不到程序集 |
| `TargetFramework` | `netstandard2.1` | 与 ilspycmd 原 csproj 一致，SDK 离线可得 |
| `LangVersion` | `12` | 反编译产物使用 C#10 文件范围命名空间与 C#11 内插字符串换行 |
| `EnableDefaultCompileItems` | `false` + `Compile Include="src\**\*.cs"` | 精确控制 3018 个源文件 |
| `GenerateAssemblyInfo` / `GenerateTargetFrameworkAttribute` | `false` | 避免重复程序集特性 |
| `NoWarn` | 反编译产物固有警告 | 让它 0 错误而非被警告淹没 |

### 5.4 为什么有 7 个文件 / 8 处「编译修补」

ilspycmd 产物本身**不能原样编译**，有 8 处反编译器信息丢失，属于还原工程的必需修补而非玩法改动。相对基线 tag，`src/` 只多这些：

| 文件 | 修补 |
|---|---|
| `DamageableExample.cs`、`ExampleDamageable.cs`、`UnityEngine.UI\ToggleEx.cs` | 显式接口属性 getter 被输出成 `[SpecialName]` 方法，改回属性 |
| `MapViewNew.cs`、`XuanShangBangView.cs` | 加 `using Sequence = DG.Tweening.Sequence` 消除同名类型二义 |
| `PatchManager.cs` | 反编译器遗漏闭包类定义，改用方法四个参数 |
| `SweetPotato\PlayerEntity.cs` | 两处 `Math.Clamp` 补显式 `sbyte`/`int` 转换 |

`build_patches.py` 用 `BUILD_FIX` 集合把这几个文件固定归类为「编译修补」，**该集合只做说明性分类，不决定对比范围**；其余任何相对基线的差异都自动归类为「自定义逻辑」，因此不需要手工登记改了哪些文件。

## 6. 版本更新：通过对比基线同步全部改动

### 6.1 原理（git 基线）

**基线 = git tag `baseline/original` 的 tree**，其内容就是纯原版反编译源码。不依赖物理目录、不依赖 manifest 记录、不依赖任何手工清单：

| 环节 | 由谁保证 |
|---|---|
| 哪些文件改了 | `git diff --name-only baseline/original -- src/` ∪ `git ls-files --others --exclude-standard src/`（未跟踪新文件） |
| 改动前原始字节 | `git show baseline/original:src/<路径>` |
| 「官方改过同一处」的判定 | 补丁正文里的 `baselineSha256`（纯原版文件哈希） |
| 迁移时写入什么 | `manifest.json` + `*.json` 补丁正文（含修改后全文，自包含、离线可用） |

`build_patches.py` 默认走 git 模式，只处理这 N 个差异文件（当前 N=7），**不再全量扫描 3018 个文件**；实测输出与旧物理目录模式完全一致（7 补丁 / 8 hunk、双哈希相同）。`--baseline <目录>` 是无 git 环境或"以新版反编译目录为新基线"时的降级路径，此时退回全量扫描。

`apply_patches.py` 按双哈希判定重放（**整文件替换**，不用易歧义的短片段匹配）：

| 目标文件哈希 | 判定 | 行为 |
|---|---|---|
| `== modifiedSha256` | `UNCHANGED` | 已是补丁态 |
| `== baselineSha256` | `APPLIED` | 官方没改这个文件，写入补丁全文，**改动 100% 无损** |
| 其它 | `CONFLICT` | 官方改过同一处，停止并指向同名 `.diff`，绝不静默覆盖 |
| 补丁标记 `isNew` 且目标不存在 | `APPLIED` | 创建新增文件 |

### 6.2 完整流程

```
# 1. 新版游戏还原源码与引用（输出到独立目录，不覆盖工程）
python tools/restore.py --game-dir "<新版游戏目录>" --out restore_out/v2

# 2. 干跑看迁移结论
python patches/apply_patches.py --target restore_out/v2/decompiled --check

# 3. 正式重放全部改动
python patches/apply_patches.py --target restore_out/v2/decompiled

# 4. 用重放结果替换 src/，引用集若变化则用 restore_out/v2/refs 更新 refs/
# 5. 编译并部署
dotnet build Assembly-CSharp.csproj -c Release -t:Rebuild
python tools/deploy.py --game-dir "<新版游戏目录>"

# 6. 版本对齐后把基线切到新版（两步提交模式）
#    提交含改动的工作态 → 换成纯新版源码并提交、git tag baseline/v2
#    → apply_patches.py --target src → build_patches.py --tag baseline/v2
python patches/build_patches.py --tag baseline/v2
```

**第 4/6 步的完整可执行命令（含 `src/` 装入、tag 迁移、逐步通过标准）见 `AGENTS.md` 第 5 节**，接手者直接照抄即可；本节只描述原理与判定口径。降级路径（无 git 环境 / 临时验证）：`python patches/build_patches.py --baseline restore_out/v2/decompiled`。

`CONFLICT` 处理：打开提示的 `.diff`，把自定义 hunk 手工合进新版同名文件，编译验证后重跑第 6 步；这是刻意的安全行为，无法自动做三方语义合并。

### 6.3 本轮闭环实测

- tag 里 `src/` 的 3018 个文件与 `baseline/` 冷备份**git blob 哈希全等**（0 不一致）；
- `git diff --name-only baseline/original -- src/` 列出 7 个编译修补文件，且这些改动位于第二次提交中 —— 证明**已 commit 的改动不会被漏**；
- `restore.py` 从游戏原版 DLL 重新还原 → `apply_patches.py` 干跑 `7/7 可应用 / 0 冲突`，正式重放 `APPLIED 7` → 结果 3018 个 `.cs` 与 `src/` **逐字节全等**；
- `refs/game 193`、`refs/unity 68` 与工程 `refs/` 哈希全等。

## 7. 部署脚本 `tools/deploy.py`

| 参数 | 作用 |
|---|---|
| （无） | 编译 → 备份 → 替换 → 读回 SHA256 校验 |
| `--game-dir <目录>` | 首次指定正式游戏目录（含 `下一站江湖Ⅱ.exe`），写入 `deploy.config.json` 记住 |
| `--dry-run` | 只输出计划，不编译不写入 |
| `--status` | 比对游戏 DLL 与工程产物哈希，判断是否已更新 |
| `--no-build` | 跳过编译，用现有 `bin/Assembly-CSharp.dll` |
| `--rollback` | 从 `backups/` 最近一次备份恢复到游戏目录 |

安全措施：只替换 `<游戏目录>\下一站江湖Ⅱ_Data\Managed\Assembly-CSharp.dll` 这一个文件；每次替换前把旧 DLL 备份到 `backups/<时间戳>_<哈希前8位>/` 并写 `backup.json`；替换后读回哈希校验；检测到游戏进程在运行时拒绝替换。程序目录若需管理员权限，写入失败会保留备份并提示 `--rollback`。

也可设环境变量 `NEXTJH_GAME_DIR` 指定目录，优先级低于 `--game-dir`。

## 8. 约束与坑

1. 程序集名必须保持 `Assembly-CSharp`；MVID 变化不影响 Mono 加载（旧项目已用栈帧 MVID 验证过）。
2. **不要改类名、命名空间、`[SerializeField]` 字段名**：prefab / scene 的 `m_Script` GUID 与序列化字段名绑定，改了会 Missing Script。方法体内改动、加私有方法是安全的。
3. 只用 `netstandard2.1` 可用 API（运行时是 Unity 自带 Mono 6.13），不要用 .NET 6+ 新 API。
4. 别把 ilspycmd 原始产物整目录覆盖回 `src/`，否则 8 处编译修补丢失、编译报错；用 `apply_patches.py` 重放。
5. **tag `baseline/original` 永不移动**；若误删或重建，diff 口径会漂移。`.gitattributes` 与 `core.autocrlf=false` 也不能改，否则基线字节变化会让所有双哈希判定失真。
6. 新增 `.cs` 文件会由 `git ls-files --others` 捕获并进入补丁集；**删除 `.cs` 不被支持**，`build_patches.py` 会明确报 FAIL 而不是静默跳过，避免漏项。
7. 官方更新会整体换掉 DLL，改动只能靠 `patches/` 迁移；**每加一处逻辑改动就跑 `build_patches.py`**，让补丁集成为离线重放的唯一真相源。
8. 改数据表 `StreamingAssets/DB/db1.txt` 与图脚本 `Graphml/Bin/*.bytes` 不属于本工程范围，它们是明文数据，可直接改游戏目录。

## 9. 怎么确认新 DLL 真的生效

- `python tools/deploy.py --status`：一致说明游戏里已是工程产物；
- 比较 `Player.log` 的启动链（`InitGame start/end`、`LoadSceneComplete LoadingLoginScene`），异常关键字 `TypeLoadException` / `MissingMethodException` / `FileLoadException` / `DllNotFoundException` 应为 0；
- 用 `tools\dotnet-tools\ilspycmd.exe -t <类名> "<游戏目录>\...\Assembly-CSharp.dll"` 反编译部署后的 DLL，确认改动进入 IL；
- 需要画面内可见探针时自己在 `AppGame.OnGUI` 加（本工程基线**不含**任何探针，避免污染正式逻辑）。

## 10. 复现命令速查

```
git log --oneline --decorate --all
git diff --name-only baseline/original -- src/
dotnet build Assembly-CSharp.csproj -c Release --nologo -v:m -t:Rebuild
python patches/build_patches.py
python patches/build_patches.py --baseline <反编译目录>      # 降级/新基线
python patches/apply_patches.py --target <新反编译目录> --check
python tools/restore.py --game-dir <游戏目录> --out restore_out
python tools/deploy.py --dry-run
python tools/deploy.py --status
python tools/deploy.py --rollback
```
