# Little Big Mouse（中文版）

<p align="center">
    <img src="https://raw.githubusercontent.com/mgth/LittleBigMouse/master/LittleBigMouse.Ui/LittleBigMouse.Ui.Avalonia/Assets/lbm.png" width="200" alt="Little Big Mouse Logo"/>
</p>

> [!TIP]
> ## 🌐 New: [littlebigmouse.mgth.fr](https://littlebigmouse.mgth.fr/) — the official website
> Little Big Mouse now has a home of its own: **[littlebigmouse.mgth.fr](https://littlebigmouse.mgth.fr/)** — what it does, downloads, and guides, always in sync with this repository.
>
> ⚠️ Please note that **littlebigmouse.com is not affiliated with this project**. We don't operate that site, don't know who does, and can't vouch for anything it publishes. The only official sources for Little Big Mouse are this repository — with its [Releases](https://github.com/mgth/LittleBigMouse/releases) page — and [littlebigmouse.mgth.fr](https://littlebigmouse.mgth.fr/).

> [!TIP]
> ## 🐧 New: Little Big Mouse is on the AUR
> Arch Linux users get a real package — no more cloning and building by hand:
>
> ```bash
> paru -S littlebigmouse   # or: yay -S littlebigmouse
> ```
>
> [![AUR version](https://img.shields.io/aur/version/littlebigmouse?logo=archlinux&logoColor=white&label=AUR)](https://aur.archlinux.org/packages/littlebigmouse)
> [![AUR last modified](https://img.shields.io/aur/last-modified/littlebigmouse?label=updated)](https://aur.archlinux.org/packages/littlebigmouse)
>
> It builds from the tagged sources and ships the desktop entry, the icon and the udev
> rule for `/dev/uinput`. One manual step remains — joining the `input` group — see
> [Linux](#linux-experimental).

> [!IMPORTANT]
> ## 🎉 5.6.0 is out!
> **Your monitors land where Windows has them.** The automatic placement lost the vertical offset between neighbouring screens, so a monitor sitting a little higher than the one beside it came out stacked a whole screen height away — and the first layout you were shown never matched what *Place from windows config* gave you afterwards (#531). Both are fixed, and the two directions now round-trip.
>
> **Border resistance, drawn where you want it** (#522): sections along any edge, each with its own resistance, and separate settings for moving and for dragging a window. **Live update** (#525) sends your changes to the mouse engine as you make them, so you can feel a layout before keeping it — pick it from the arrow next to the apply button. And when a layout traps the cursor somewhere you cannot click, **hold `Ctrl+Alt+Shift+M`** to get the mouse back (#528) — configurable in the options.
>
> Closing with unsaved changes now asks first (#530), and the C++ hook is gone: the Rust daemon is the only one, and the test suites finally run in CI (#524).
>
> **[⬇ Download 5.6.0](https://github.com/mgth/LittleBigMouse/releases/tag/v5.6.0)** — requires the [.NET 10 Runtime (x64)](https://dotnet.microsoft.com/en-us/download/dotnet/10.0).
>
> The rescue shortcut is Windows-only for now; the Linux release follows separately.
> [!IMPORTANT]
> ## 🎉 5.5.0 已发布！
> UI 与鼠标守护进程现在通过 **每用户本地安全通道** 通信，不再占用 TCP 端口（#519）：没有端口冲突，守护进程被杀后能瞬间重启，启动配置在崩溃后能从自动备份恢复。**跨屏时的点击和滚轮** 现在能落到正确位置，把带反作弊的特权游戏加入排除列表会真正暂停 hook（#518）。显示器控制面板新增可选的**实时回读**以跟随 OSD 变更，显示器拓扑和克隆模式处理也更加安全（#517）。
>
> **[⬇ 下载 5.5.0](https://github.com/mgth/LittleBigMouse/releases/tag/v5.5.0)** — 需要 [.NET 10 Runtime (x64)](https://dotnet.microsoft.com/en-us/download/dotnet/10.0)。
>
> 遇到问题？[告诉我们](https://github.com/mgth/LittleBigMouse/issues) 🙏

**Little Big Mouse（LBM）** 是一个开源软件，专为 Windows 10/11 的多显示器场景打造：在多 DPI 显示器环境下提供精确的鼠标跨屏位置定位。当你同时使用 4K 和全高清显示器时尤其有用。

本仓库为 **DingMIKU 维护的中文汉化版**（[fork](https://github.com/DingMIKU/LittleBigMouse-zh-cn)），保留原始项目名、注册表 AppId 和所有技术术语，**与原版可并存或无缝升级**。请到 [Releases](https://github.com/DingMIKU/LittleBigMouse-zh-cn/releases) 下载中文版安装包。

## 捐赠

如果觉得 Little Big Mouse 有用，欢迎给原项目捐款支持，您的贡献会帮助项目持续维护和改进。

[![Sponsor on GitHub](https://img.shields.io/badge/Sponsor-mgth-ea4aaa?logo=githubsponsors&logoColor=white)](https://github.com/sponsors/mgth)
[![ko-fi](https://ko-fi.com/img/githubbutton_sm.svg)](https://ko-fi.com/G5X022D1RW)
[![Donate using Liberapay](https://liberapay.com/assets/widgets/donate.svg)](https://liberapay.com/mgth/donate)

## 演示视频

看看 Trouble Chute 制作的精彩视频（非常感谢他）：

[![TroubleChute](https://img.youtube.com/vi/6D46stJMP68/0.jpg)](https://www.youtube.com/watch?v=6D46stJMP68)


## 主要特性

- **Smooth Mouse Transitions**: Ensures smooth and accurate mouse movement across screens with different DPI settings.
- **Screen Looping**: Lets the cursor wrap around the desktop — leave the last screen and re-enter from the first, horizontally or vertically.
- **Display Size Adjustments**: Allows for adjustments in the relative sizes of displays.
- **Border Resistance**: Allow some resistance before crossing.
- **Rescue Shortcut**: A keyboard way out when a layout leaves the cursor somewhere it cannot escape — the one recovery that does not need a click.
- **Live Update**: Feel a layout while you edit it. Changes go straight to the mouse engine as you make them, without being saved, so you can try a resistance or a position with the real mouse instead of applying it and undoing it.
- **Display Color and Brightness Balancing**: Offers control over color and brightness profiles of displays.
- **Access to Display Debugging Information**: Provides detailed information from your displays and drivers.
- **平滑鼠标过渡**：在不同 DPI 设置的屏幕之间移动鼠标时，确保平滑且准确。
- **DPI 感知鼠标移动**：自动调整鼠标速度，让鼠标在不同 DPI 显示器之间表现一致。
- **无限滚屏**：在多个显示器之间无缝移动光标，水平或垂直方向均可。
- **显示尺寸调整**：可以调整各显示器的相对尺寸。
- **边框阻力**：在跨越屏幕边界前提供一定阻力。
- **显示器颜色和亮度均衡**：提供显示器颜色和亮度配置文件的控制。
- **显示器调试信息**：提供显示器和驱动的详细信息。

## 安装

1. 在 [Releases](https://github.com/DingMIKU/LittleBigMouse-zh-cn/releases) 页面下载最新版本。
2. 双击运行 Little Big Mouse 安装包。
3. （可选）修改默认安装路径。
4. 等待安装完成。
5. 从开始菜单启动程序。

## Linux（实验性）

The Linux port works, but is still experimental. Mouse routing uses an evdev/uinput
backend — it grabs the physical mice and drives a virtual pointer, exactly like the
Windows hook — with Wayland-portal and X11 fallbacks. It is developed and tested on
KDE Plasma 6 (Wayland); feedback from other desktops is very welcome on the
[issues](https://github.com/mgth/LittleBigMouse/issues) page.

### Arch Linux — install from the AUR

[![AUR version](https://img.shields.io/aur/version/littlebigmouse?logo=archlinux&logoColor=white&label=AUR)](https://aur.archlinux.org/packages/littlebigmouse)

```bash
paru -S littlebigmouse   # or: yay -S littlebigmouse
```

That is the whole install. The package builds the Rust hook daemon and the Avalonia UI
from the tagged sources, and lays down:

- the app in `/usr/lib/littlebigmouse` with `littlebigmouse` on your `PATH`;
- a desktop entry and the icon, so it shows up in your launcher;
- a udev rule granting the `input` group write access to `/dev/uinput`.

It depends on `dotnet-runtime-10.0` rather than bundling .NET, so runtime security
updates come through pacman. `ddcutil`, `kscreen` and `argyllcms` are optional
dependencies — install them for monitor brightness/contrast control, Plasma layout
detection and colorimeter support respectively.

**One manual step remains**, because a package cannot add you to a group:

```bash
sudo gpasswd -a "$USER" input   # then log out and back in
```

Without it the daemon falls back to the Wayland portal or X11, which cannot intercept
the cursor crossing between adjacent screens on KWin. Note that `input` group membership
lets every program you run read all keyboard and mouse events.

The packaging recipe lives in [`packaging/arch`](packaging/arch); issues with the
package go to the [issue tracker](https://github.com/mgth/LittleBigMouse/issues) like
anything else.

### Other distributions — build from source
Linux 移植版本可用，但仍处于实验阶段，目前只能从源码构建。鼠标路由使用 evdev/uinput 后端——抓取物理鼠标设备并驱动一个虚拟指针（和 Windows 的 hook 实现完全相同），并提供 Wayland-portal 和 X11 兜底实现。本项目在 KDE Plasma 6（Wayland）上开发和测试；其他桌面环境的反馈非常欢迎，请到 [Issues](https://github.com/mgth/LittleBigMouse/issues) 页面提交。

### 依赖

- **.NET 10 SDK**（仅运行时不足以构建）和 **Rust 工具链**（`cargo`）：
  - Arch / CachyOS: `sudo pacman -S dotnet-sdk rust`
  - 其他发行版：[.NET SDK](https://dotnet.microsoft.com/download/dotnet/10.0) 和 [rustup](https://rustup.rs)
- 访问 `/dev/input` 和 `/dev/uinput`（evdev 后端）：把自己加到 `input` 组（`sudo usermod -aG input $USER`），然后**注销并重新登录**——没有权限的话守护进程会静默回退到 portal/X11 后端。

### 编译并运行

```bash
git clone --recursive https://github.com/mgth/LittleBigMouse.git
cd LittleBigMouse
./run-lbm.sh
```

`run-lbm.sh` 会编译 hook 守护进程（cargo）和 UI（dotnet），把所有产物摆好并重新启动应用。UI 和守护进程日志会落到 `/tmp/lbm-ui.log`。如果克隆时漏了 `--recursive`，请先运行 `git submodule update --init --recursive`——HLab 项目是子模块。

### Tests

```bash
dotnet test LittleBigMouse.sln
cargo test --manifest-path LittleBigMouse-Hook-Rust/Cargo.toml
```

Both are what CI runs, before it builds anything for shipping.

## Usage

Documentation : https://littlebigmouse.mgth.fr/docs/ and https://github.com/mgth/LittleBigMouse/wiki
## 使用

文档：https://github.com/mgth/LittleBigMouse/wiki

Little Big Mouse 提供单窗口界面，包含三个主要部分：

- **Top Panel**: Access view tabs for display and display adapter information, changing relative sizes and positions of displays, and adjusting color and brightness profiles.
- **Center Panel**: Displays information about your display devices, including makes and models, capabilities, adapters, and relative positions.
- **Bottom Panel**: Exporting or copying the layout, and the operations that act on it — save, apply, stop, undo.

### Applying a layout

The apply button hands the layout to the mouse engine and saves it. The arrow next to it
chooses *how* changes get there:

- **Apply on click** — the default. Nothing reaches the engine until you press the button.
- **Live update** — every change reaches the running engine as you make it, so the layout
  can be felt with the real mouse straight away.

Live update saves nothing: the button is still what keeps a layout, and **Undo** goes back
to the last saved one. Nothing about it survives closing the app either — a restarted
engine comes back to the layout you last applied, never to something you were only trying
out.

### If the cursor gets trapped

A layout can leave the cursor somewhere it cannot get out of — and then Undo, Stop and the
tray menu are all behind a click you cannot make. **Hold `Ctrl+Alt+Shift+M` for about a
second** and the mouse comes back:

- while **live update** is on, the layout you were trying is thrown away and the engine
  goes back to the one you saved;
- otherwise the engine stops, and the mouse behaves the way Windows alone would until you
  start it again.

The combination is yours to change under **Options → Mouse → Rescue shortcut**: click it
and press the one you want. If another application already owns that combination, the
setting says so — a rescue you only discover is missing when you need it would be worse
than none.

Windows only for now — the setting is not shown elsewhere. Wayland has no global
shortcut without a portal, and reading one from evdev would mean opening the keyboard
devices, which is a great deal more than a mouse utility should ask for.
- **顶部面板**：访问显示和显示适配器信息的视图标签页，修改显示器的相对尺寸和位置，调整颜色和亮度配置。
- **中央面板**：显示你的显示设备信息，包括品牌和型号、能力、适配器以及相对位置。
- **底部面板**：提供选项和操作，包括复制配置到剪贴板、启用/禁用 LBM 功能、调整速度、指针大小和拐角穿越。

## 支持

如果遇到问题或有改进建议，请在 [Issues](https://github.com/mgth/LittleBigMouse/issues) 页面开 issue。我们感谢你的反馈，并始终致力于改进这个工具。

**欢迎贡献**：您的帮助是无价的！无论是报告 bug、提出新功能还是提交 PR，我们都鼓励您参与。您的贡献会对 Little Big Mouse 的开发产生重大影响。**第一次贡献？** 看看 [这个指南](https://github.com/firstcontributions/first-contributions) 入门。

## 致谢

- **HLab 项目**：Little Big Mouse 的功能依赖 HLab 项目。查看 [HLab](https://github.com/mgth/HLab.Core) 和 [HLab.Avalonia](https://github.com/mgth/HLab.Avalonia) 仓库了解更多信息。
- **MouseKeyboardActivityMonitor**：受 [MouseKeyboardActivityMonitor](https://github.com/gmamaladze/globalmousekeyhook) 项目启发。
- **Task Scheduler Managed Wrapper**：使用 [Task Scheduler Managed Wrapper](https://github.com/dahall/TaskScheduler) 进行任务调度。

感谢使用 Little Big Mouse！
