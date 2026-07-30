# LittleBigMouse.Hook — the daemon

The separate process that installs the low-level mouse hook and repositions the
cursor across multi-DPI monitors. A memory-safe Rust rewrite of the native C++
daemon it replaced, and since 5.4 the only one — the C++ implementation was
removed from the tree once it had stopped speaking the current wire protocol.

The daemon is language-agnostic behind its contract with the C# UI — per-user
local IPC (a per-session named pipe on Windows, a 0600 Unix socket in
`$XDG_RUNTIME_DIR` on Linux) exchanging length-prefixed UTF-8 XML frames.
# LittleBigMouse.Hook — Rust 移植版

原生 C++ `LittleBigMouse.Hook` 守护进程的内存安全 Rust 重写版：这是一个独立的进程，负责安装 Windows 底层鼠标 hook 并在多 DPI 显示器之间重新定位光标。

该守护进程通过与 C# UI 之间的契约做到语言无关 — 通过每用户本地 IPC（Windows 上是 per-session 命名管道，Linux 上是 `$XDG_RUNTIME_DIR` 里的 0600 Unix 套接字）交换带长度前缀的 UTF-8 XML 帧 — 所以这个进程可以作为 C++ 版的直接替换。

## 为什么用 Rust

C++ 守护进程用裸 owning 指针（`Zone*`/`ZoneLink*`/`unordered_map<Zone*>`）管理 zone 图，这是反复出现的 use-after-free 崩溃的根源（热加载布局后的残留 `_oldZone`、异步客户端删除等）。在 Rust 版中，zone 图放在按 `ZoneId` 索引的分代 [`slotmap`] arena 中：热加载时直接丢掉 arena 并递增代，任何过期 id 都会解析为 `None`，而不是解引用已释放的内存 — 那一类崩溃在类型层面就被消除了。唯一用到 `unsafe` 的地方是薄薄的 Win32 FFI 适配层；引擎、zones、几何计算和 IPC 全部是 100% safe 的 Rust。

## 模块布局

| 模块 | 对应 C++ 部分 |
|---|---|
| `ipc/` | `Remote/` — 本地 IPC 服务端，u32 长度帧，`CommandMessage`/`DaemonMessage` |
| `hook/` | `Hook/Hooker*` — `WH_MOUSE_LL`、WinEvents、显示器窗口、消息泵 |
| `geometry/` | `Geometry/*.h` — `Point`/`Rect`/`Line`/`Segment`，基于 `Coord` trait |
| `zones/` | `Engine/Zone`、`ZoneLink`、`ZonesLayout`，运行在 arena 上 |
| `engine/` | `Engine/MouseEngine` — 直线/拐角穿越、阻力、自由视角 |
| `platform/` | `MouseHelper` + 进程/父进程检测 |

引擎只通过 `CursorEnv` trait 与操作系统交互，所以整个穿越算法可以在测试中用一个假光标确定性地跑。

## 编译和测试

```
cargo build
cargo test
cargo clippy --all-targets
```

## 可执行文件名

Cargo rejects a target named with a `.`, so the binary builds as **`lbm-hook.exe`**
and must be renamed to **`LittleBigMouse.Hook.exe`** (the name the UI's
`FindHookPath` / `GetProcessesByName` and the installer expect) when staging.
`stage.ps1` does this; CI does it in the "Stage hook next to UI output" step.

## Environment overrides

| Variable | Effect |
|---|---|
| `LBM_HOOK_ENDPOINT` | Listen on a non-default endpoint — the **full** pipe path on Windows (`\\.\pipe\my-test`), the socket path elsewhere. The UI honours it too, so a test daemon/UI pair runs side by side with the production pair |
| `LBM_HOOK_UI` | Force UI mode (wait for socket commands) instead of parent-process detection — used by test scripts |
| `LBM_HOOK_DEBUG` | Print a stderr heartbeat: `hooked` / `mouse_events` / `crossings` |

## CI

`.github/workflows/dotnet-desktop.yml` builds and ships this daemon, and runs its
tests alongside the managed ones. It is the only hook: the C++ implementation was
removed once this port had passed it, having stopped speaking the current wire
protocol.
Cargo 拒绝名字中带 `.` 的 target，所以二进制产物是 **`lbm-hook.exe`**，在 stage 时必须重命名为 **`LittleBigMouse.Hook.exe`**（UI 的 `FindHookPath` / `GetProcessesByName` 以及安装器都依赖这个文件名）。`stage.ps1` 会做这个事；CI 在 `HOOK_IMPL=rust` 的「Stage hook」步骤也会做。
