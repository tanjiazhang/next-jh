# 《下一站江湖Ⅱ》加载速度优化记录

> 记录范围：从"启动到登录界面约 15 秒、读档约 20 秒"优化到"登录逻辑约 4.5 秒、读档约 8 秒"的完整过程。
> 只改 `Assembly-CSharp.dll`（`src/` 反编译 C#），不改游戏资源、场景、AssetBundle。
> 版本：`Custom v0.16`（`src/CustomVersion.cs`）。

---

## 一、背景与目标

| 项目 | 内容 |
|---|---|
| 现象 | 启动到登录界面约 15 秒、读档进游戏约 20 秒，Loading 界面长时间停留 |
| 目标 | 缩短"启动 → 登录界面"与"读档 → 进游戏"的耗时 |
| 手段 | 修改反编译 C# 逻辑（`src/`）+ 诊断打点，编译部署 `Assembly-CSharp.dll` |
| 约束 | 不改资源/场景配置；改动需可回退；不碰存档格式 |

---

## 二、诊断方法：先量化，再动手

最初没有数据，只能靠"感知"猜测，导致走了弯路（见第 3 轮"建表并行"）。后来建立了两套手段：

### 2.1 耗时打点（`[DIAG]`）

- `src/Debuger.cs`：普通日志 `EnableLog = false`（默认关闭，省 8.8MB/局的日志写盘），新增独立诊断开关 `DiagLog = true` 与 `Debuger.DiagFormat()`，输出带 `[DIAG]` 前缀，只保留关键耗时点。
- 打点覆盖：`AppGame Awake realtime`、`AppGame Start`、`PreLoadAssetBundle`、`BeginGame` 各段、`loaddb`、`CheckSceneResources`、`AsyncLoad`、`e_LoadingCreateWorld`、`e_LoadingSceneFinished`、`LoadAddRemoveScene bundle/scene done`、`Load Total`、`Npc Calc`、`LoadingPost`。

### 2.2 自动测试闭环

- 目的：不再让用户每次手动启动、手动读档、贴日志。
- 做法：临时在 `AppGame.BeginGame` 读环境变量 `JH_TEST_LOAD`，让游戏自动走"登录 → 读档"；并加 `AppGame.Update` 检测登录表单出现后触发读档（**直接启动即读档会跳过登录初始化，导致 `NullReferenceException`，此路不通**）。
- 流程：`编译部署 → 设环境变量启动游戏 → 等待 70-90 秒 → 读 Player.log 的 [DIAG] → 分析 → 再改`。
- 测试完成后临时 hook 已移除。

---

## 三、优化历程（逐轮）

### 第 1 轮（v0.9）：日志 + 基础逻辑

| 改动 | 文件 | 结果 |
|---|---|---|
| 关闭普通日志，保留诊断打点 | `src/Debuger.cs:5` | 省日志写盘 |
| 建表走并行分支（`m_LoadDBUseTask = true`） | `src/AppGame.cs:241` | **后续证明是负优化** |
| 实体还原预取 `entitysData`/`entityData`（消除重复 `ToString()`+索引） | `src/SweetPotato/GameSaving.cs` | 小幅 |
| 分块场景去掉每 10 块 `WaitForSeconds(0.3f)` | `src/MySceneManager.cs` | 小幅 |
| NPC 模型等待按距离过滤 | `src/SweetPotato/LoadingView.cs` | 收益不确定 |
| 读档跳过 `LearnViewNew` 预加载 | `src/SweetPotato/WorldManager.cs` | 约 -400ms |

**结论**：感知上"提升不明显"。原因是大头不在这些逻辑上，而在没打点的地方。

### 第 2 轮（v0.10-v0.11）：把耗时拆开

- 加 `[DIAG]` 打点到关键路径，首次拿到精确分布。
- **发现 1（负优化）**：建表并行 `2370ms`，反而比串行 `1510ms` 慢。原因是并行分支先对 63MB 的 `db1` 做 `Encoding.UTF8.GetString(bs).Split('\n')` 全量切行（97 万行），产生巨量临时字符串 + GC，开销盖过并行收益。这解释了官方为何默认关闭该开关。
- **发现 2（真大头）**：登录分块场景 `e_LoadingSceneFinished cost 6034ms`、读档 `Load Total 6247ms`、`Npc Calc 3409ms`。

### 第 3 轮（v0.12-v0.14）：分块场景与登录界面

| 改动 | 文件 | 效果 |
|---|---|---|
| 回退建表并行，恢复串行 | `src/SweetPotato/DataMgr.cs` | `2370 → 1384ms` |
| 分块 bundle 改为每批 8→16 个并发加载 | `src/MySceneManager.cs:320-356` | bundle 读取 `→ 216ms` |
| 实体还原拆锁：`Task.Run` 只 Load，`AddEntity` 收进 `ConcurrentQueue` 后主线程统一加 | `src/SweetPotato/GameSaving.cs` | `Npc Calc 3409 → 3053ms` |
| 登录界面只加载地形（`type==3` 跳过 Tiny/Big） | `src/MySceneManager.cs:733-737` | 分块 `6034 → 2058ms` |
| 登录界面（`type==3`）`Update` 直接 return，完全不加载分块场景 | `src/MySceneManager.cs:692-698` | 分块 `→ 115ms` |

**结论**：登录分块场景从 6 秒砍到 0.1 秒。但用户实测仍有 15 秒——说明还有更大头没找到。

### 第 4 轮（v0.15）：引擎启动与 Floyd 寻路

- **发现 3**：`AppGame Awake realtime = 5.85s`，即 AppGame 的 `Awake` 在游戏启动 5.85 秒后才执行，这部分是 Unity 引擎初始化（UnityPlayer、D3D、Mono、首场景），**DLL 完全碰不到**。
- **发现 4**：`AppGame Start 1451ms` 里，`BeginGame AddManagers 1028ms`，其中 `FloydManager.Load()` 独占 **1000ms**（寻路数据 `JsonMapper.ToObject(Resources.Load("floyd").text)`，登录界面完全不需要）。
- 改动：Floyd 从启动流程移除，改为进游戏时（有玩家实体）加载一次。

| 指标 | 之前 | 现在 |
|---|---|---|
| `AppGame Start` | 1451ms | **461ms** |
| `BeginGame Floyd` | 1013ms | 7.7ms |

### 第 5 轮（v0.16）：`loadingCount` 泄漏——最大发现

用户反馈："进度 99% 还卡四五秒。"

打点实测：

```
[DIAG] LoadingPost cost 10028ms loadingCount=1 wait=10.00112s
```

- 耗时 10 秒，但 `loadingCount` 只剩 1，且等满 10 秒上限。
- 根因：`ResourceManager.LoadAssetBundle()`（`src/SweetPotato/ResourceManager.cs:301-317`）中，`loadingCount++` 无条件执行，而 `loadingCount--` 写在 `if (assetResourcePath.Length != 0)` 内部——**找不到资源路径时计数永远减不掉，泄漏 1**。
- `LoadingView.e_LoadingSubSceneFinishedPost`（`src/SweetPotato/LoadingView.cs:555-585`）里等 `ResourceManager.loadingCount == 0`，等不到就硬等满 `m_WaitLoadingCount < 10f` 的 10 秒上限才关闭 Loading。

修复：把 `m_LoadingBundle.Remove()` 与 `loadingCount--` 移出 `if`，无论成功与否都减。

| 指标 | 修复前 | 修复后 |
|---|---|---|
| `LoadingPost` | **10028ms** | **14.4ms** |
| `loadingCount` | 1（泄漏） | 0 |

**这是整轮最大收益：一次省 10 秒。**

---

## 四、最终效果

### 登录界面（启动 → 登录）

| 环节 | 最初 | 现在 | 说明 |
|---|---|---|---|
| 引擎启动（Awake 前） | 5.85s | 5.85s | Unity 内部，DLL 改不了 |
| AppGame Start | 1.45s | **0.46s** | Floyd 延迟 |
| 建表 loaddb | 1.51s | **1.38s** | 回退串行 |
| CheckSceneResources | — | 0.44s | 基础 bundle + Shader 预热 |
| AsyncLoad（登录主场景） | — | 1.78s | Unity 加载场景 |
| 场景回调 | 0.37s | 0.37s | — |
| 分块场景 | 6.03s | **0.12s** | 登录不加载分块 |
| 99% 等待（LoadingPost） | **10.0s** | **0.014s** | loadingCount 泄漏修复 |

### 读档（读档 → 进游戏）

| 指标 | 最初 | 现在 |
|---|---|---|
| `loaddb`（重载表） | 1529ms | ~370ms |
| `Load Npc Calc` | 3409ms | ~2600-3000ms |
| `Load Total` | 6247ms | ~4000ms |
| 分块场景 | 6603ms | ~4700ms |

---

## 五、关键技术发现汇总

1. **`loadingCount` 泄漏（省 10 秒）**：`LoadAssetBundle` 失败分支漏减计数，Loading 等满 10 秒。修复后 `LoadingPost 10028ms → 14.4ms`。
2. **建表并行是负优化（省 946ms，靠回退）**：并行分支的全量 `Split('\n')` 开销 > 并行收益。
3. **登录界面无需 3D 分块场景（省约 6 秒）**：登录地图 `type==3` 时不加载 Tiny/Terrain/Big/BigLP。
4. **Floyd 寻路数据可延迟（省 1 秒）**：登录不需要寻路，进游戏时加载。
5. **引擎启动 5.85s 是 DLL 天花板**：UnityPlayer/D3D/Mono/首场景，改不了。
6. **AsyncLoad 1.78s 不能跳过**：跳过 `SceneManager.LoadSceneAsync` 会导致状态机死循环（实测 `LoadSceneComplete` 重复 4047 次、空引用 4050 次），只能保留。
7. **实体还原拆锁收益有限（~350ms）**：`AddEntity` 本身是字典操作，大头是 `NpcEntity.Load` 反序列化。
8. **游戏固有噪音**：进游戏后 `ChatBubble.UpdateBubble → NpcBubbleChatView` 持续空引用，出现在 `Load Total` 完成之后，与加载优化无关，不影响运行。

---

## 六、剩余限制与可选优化

| 点 | 现状 | 备注 |
|---|---|---|
| 引擎启动 | 5.85s | DLL 改不了 |
| AsyncLoad | 1.78s | 跳过会死循环，不可动 |
| CheckSceneResources | 0.44s | 可延迟到进游戏，但登录可能依赖基础 bundle |
| NpcEntity.Load | ~2.6s | 2000 行大类反序列化，高风险 |
| 登录界面画面 | 只剩 UI + 地形壳 | 登录场景无实质功能，用户已确认可接受 |

---

## 七、附录：改动文件清单

| 文件 | 关键改动 |
|---|---|
| `src/Debuger.cs` | `EnableLog=false`；新增 `DiagLog` / `DiagFormat` |
| `src/SweetPotato/ResourceManager.cs:301-317` | **修复 `loadingCount` 泄漏**（Remove/-- 移出 if） |
| `src/MySceneManager.cs:692-698` | 登录地图 `type==3` 时 `Update` 直接 return |
| `src/MySceneManager.cs:320-356` | 分块 bundle 每批 16 个并发加载 |
| `src/SweetPotato/DataMgr.cs` | 回退建表并行（`s_ForceParallelDB=false`，判断改为纯代码开关） |
| `src/SweetPotato/GameSaving.cs` | 实体还原预取 `entityData`；拆锁用 `ConcurrentQueue` 统一 `AddEntity` |
| `src/AppGame.cs` | 移除启动期 `FloydManager.Load`；`BeginGame` 分段打点；Floyd 由 `LoadingView` 延迟加载 |
| `src/SweetPotato/FloydManager.cs` | 新增 `s_Loaded` 加载标志 |
| `src/SweetPotato/LoadingView.cs` | 进游戏时按需加载 Floyd；LoadingPost 打点；`e_LoadingSubSceneFinishedPost` 诊断 |
| `src/SweetPotato/WorldManager.cs` | 读档跳过 `LearnViewNew` 预加载 |
| `src/LoadComplete.cs` | 关键耗时改 `DiagFormat` |
| `src/CustomVersion.cs` | `Custom v0.16` |

> 说明：本次提交同时包含"存档机制改进"的收尾改动（`FileView.cs` 过滤 `.tmp`、`PlayerQuest.cs` 等自动存档完成替代硬等 3 秒、`LoginViewNew.cs` 继续游戏按钮排序），非本次加载优化内容，一并提交。
