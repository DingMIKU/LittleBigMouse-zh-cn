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

Cargo 拒绝名字中带 `.` 的 target，所以二进制产物是 **`lbm-hook.exe`**，在 stage 时必须重命名为 **`LittleBigMouse.Hook.exe`**（UI 的 `FindHookPath` / `GetProcessesByName` 以及安装器都依赖这个文件名）。`stage.ps1` 会做这个事；CI 在 `HOOK_IMPL=rust` 的「Stage hook」步骤也会做。
