# Windows 持久化重构测试清单（共享引擎 + RegistryLayoutStore）

> 背景：Windows 持久化代码（`PersistencyExtensions`，535 行注册表扩展）已被共享引擎 `LayoutPersistence`（LittleBigMouse.Plugins/Persistence）替代，挂在 `RegistryLayoutStore` 上。模型↔DTO 映射现在在两个平台间只有一份。
>
> Linux 上已验证：46 个测试全绿（in-memory store 上的完整引擎 + JSON 格式），所有项目编译通过，Linux 行为不变（DTO 原样搬迁）。
>
> **剩下要验证的：所有触碰真实 Windows 运行时的地方** — `RegistryLayoutStore` 在 Linux 上无法测试（注册表 API 只在 Windows 上有），它目前只通过代码走查覆盖。

## 0. 准备（启动任何操作之前）

- [ ] 备份注册表：
  `reg export "HKCU\SOFTWARE\Mgth\LittleBigMouse" %USERPROFILE%\lbm-backup.reg`
- [ ] 备份 `%LOCALAPPDATA%\Mgth\LittleBigMouse\Excluded.txt`（并记录同目录其他文件名）
- [ ] 记录计划任务状态：`schtasks /query /fo list | findstr LittleBigMouse`
- [ ] 在 Windows 下完整编译解决方案（Server 项目在 Linux 下因 SDK 环境问题编译失败 — NETSDK1226 — 确认它在 Windows 下能正常编译）

随时回滚：关闭应用，`reg import %USERPROFILE%\lbm-backup.reg`，恢复 Excluded.txt。

## 1. 现有用户兼容（最重要的测试）

注册表现有数据已就位的情况下：

- [ ] 启动应用：布局按原样恢复 — 毫米位置（`XLocationInMm`/`YLocationInMm`）、比例（`PhysicalRatioX/Y`）、`BorderResistance`、活动源、排除的显示器
- [ ] 布局选项已恢复：Enabled, Algorithm, MaxTravelDistance, Freelook*, LoopX/Y, AdjustPointer/Speed, AllowOverlaps/Discontinuity
- [ ] 全局选项已恢复：Pinned, AutoUpdate, StartMinimized, StartElevated, DebugTools, ShowMonitorActionWarning, BorderValues, HideTrayIcon, DaemonPort
- [ ] **纯读取**：`reg export` 启动前/后对比（不点保存）→ 差异为空，例外一项：如果之前没有 `ExcludedDefaultsVersion`，可能首次被写入（迁移补全）。老代码会在加载时 seed 注册表（`GetOrSet`）；新代码除上述外不应再写任何东西。
- [ ] 引擎启动，鼠标正常跨屏（端到端守护进程 sanity 检查）

## 2. 保存 — 字节级一致

- [ ] 拖动一个显示器，保存，在 regedit 中查看：
  `REG_SZ` 类型，十进制用点（不变 culture），bool 用 `"1"`/`"0"`
- [ ] 保存前/后 `reg export` 的 diff：只包含预期变更
- [ ] 重启应用：所有数据都正确重读（完整往返）

## 3. 优先级修复（顺带修的 bug — 确认确实修好了）

之前：`Priority` 保存在根键，但加载时被布局键 seed 的 `"Normal"` 覆盖 → 永远不持久化。

- [ ] 在 UI 把 Priority 改为非 Normal，保存，重启 → 值被保留
- [ ] 在 regedit 中确认 `Layouts\{id}\Priority` 现在在保存时被写入

## 4. 全新安装（首次运行）

把 `HKCU\SOFTWARE\Mgth\LittleBigMouse` 改名（比如加 `.bak` 后缀）并移动 `%LOCALAPPDATA%\Mgth\LittleBigMouse` 目录：

- [ ] 应用以默认状态启动，无错误
- [ ] `Excluded.txt` 被创建，包含 4 个默认项（Epic, steamapps, Riot, XboxGames）
- [ ] 不点保存的话注册表保持（几乎）为空 — 加载时不 seed
- [ ] 显示器从系统配置自动摆放（`Placed` 为假 → 自动摆放）；
  **已知行为变更**：第 2 次启动且未保存时，显示器**仍然**自动摆放（老逻辑会在第 2 次启动时把它们固定 — 新语义与 Linux 一致）
- [ ] 保存 → 该键被完整填充；重启 → 全部恢复

## 5. 老配置迁移

在 regedit 中模拟一个旧配置：

- [ ] 从根键删除 `Priority`, `Pinned`, `AutoUpdate`, `StartMinimized`, `StartElevated`, `HomeCinema` 并在 `Layouts\{id}` 下创建同名键 → 加载时值被读取；保存后值进入根键
- [ ] 把 `ShowMonitorActionWarning` 改名为旧名 `ShowAttachDetachWarning` → 值仍被读取；保存后新名字被写入

## 6. 排除列表 top-up 迁移（#494）

- [ ] 在 `Excluded.txt` 中只写 3 个老默认项（Epic, steamapps, Riot），删除 `ExcludedDefaultsVersion` 值 → 启动时： `\XboxGames\` 被追加到文件，`ExcludedDefaultsVersion=1` 写入根键
- [ ] 自定义列表（去掉一个老默认项）→ 不追加内容，但版本号仍会被写入
- [ ] 重启 → 迁移不重复执行（每个版本只跑一次）

## 7. 开机自启 / SaveEnabled / 提权

- [ ] 勾选 LoadAtStartup 并保存 → 创建计划任务；取消勾选 → 删除
- [ ] StartElevated 变体：任务以 RunLevel Highest 创建
- [ ] **加载时提权场景**（守住 `IsLoading`）：LoadAtStartup + StartElevated 都启用，重启应用 → 任务保持提权状态（选项加载过程中不应重新调度任务而丢失提权）
- [ ] 不点保存切换引擎开/关（走 `SaveEnabled` 路径）：`Layouts\{id}\Enabled` 被更新，**布局键中的其他值保持不变**（现在是完整文档的 read-modify-write — 确认没有值丢失或被改动），计划任务同步

## 8. 每显示器边框（PR #503 的对等 — 重构的初衷）

- [ ] PerModel 模式：保存 → `PhysicalMonitors\{id}` 下**没有** `Borders` 子键
- [ ] 不重启切换到 PerMonitor：边框取自当前模型值
- [ ] 只编辑一个显示器的边框，保存 → `Borders\Left/Top/Right/Bottom` 只为该显示器写入
- [ ] 重启 → `BordersCustomized` 恢复，值正确，另一个显示器仍跟随其型号
- [ ] 之后再切回 PerModel 模式保存 → 每显示器边框配置保留
- [ ] 型号边框（`monitors\{pnp}\Borders` + `Size\Width/Height`）：编辑、保存、重读 OK

## 9. 源 / 附加-分离

- [ ] `ActiveSource`, `DisplayName`, `Primary` 写入 `PhysicalMonitors\{id}\{sourceId}\` 下
- [ ] 从桌面分离一个显示器再附加 → 它的像素几何从 store 恢复
- [ ] **已知行为变更**：几何不在加载时保存（仅在保存时保存）；首次保存前的分离操作没有可恢复的数据 — 与 Linux 行为一致，极少遇到

## 10. SaveLive（立即应用的选项）

- [ ] 不点保存按钮就改 StartMinimized / AutoUpdate / Pinned / DebugTools → 立即写入根键；下次启动生效
- [ ] **已知行为变更**：SaveLive 现在写入**所有**全局选项（与 Linux 行为一致），不再只是历史上的 6 个 — 确认没有可见副作用（例如编辑了但未保存的 HideTrayIcon 反而被持久化）
- [ ] live-save 循环在加载期间不应响应（启动时不应回写）

## 11. 多布局 & 其他

- [ ] 改变拓扑（拔插屏幕、扩展坞）→ 每种组合保留自己的 `Layouts\{id}` 键及值，互不污染
- [ ] 注册表里自定义的 `DaemonPort` → 始终生效（加载时不再 seed，但保存时会被写入）
- [ ] 管理员启动 → 检测到 `Elevated`，UI 一致
- [ ] 进程排除：在一个被排除路径下启动游戏 → LBM 不跨屏（守护进程始终读同一个 `Excluded.txt`，路径未变）

## 已接受的行为变更（不要当成 bug 报告）

1. 加载时不再 seed 注册表 — 值会在首次保存时出现
2. `Placed` 只有在真正保存后才为真（全新安装：未保存前每次启动都自动摆放）
3. `SaveLive` 写入所有全局选项，不再只是历史上的 6 个
4. `SaveEnabled` 重写完整布局文档（值不变）而不是只写 `Enabled` 这一个值
5. `HomeCinema` 不再写入布局键（仅全局；旧值在布局键仍可作为 fallback 读取）
6. `Priority`/`PriorityUnhooked` 现在也会写入布局键（这是第 3 节的修复）
7. 附加源的几何不在加载时保存（只在保存时保存）
