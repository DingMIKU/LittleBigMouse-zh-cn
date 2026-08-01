# Little Big Mouse（中文版）

<p align="center">
    <img src="https://raw.githubusercontent.com/mgth/LittleBigMouse/master/LittleBigMouse.Ui/LittleBigMouse.Ui.Avalonia/Assets/lbm.png" width="200" alt="Little Big Mouse Logo"/>
</p>

> [!TIP]
> ## 🌐 新：[littlebigmouse.mgth.fr](https://littlebigmouse.mgth.fr/) — 官方网站
> Little Big Mouse 终于有了自己的家：**[littlebigmouse.mgth.fr](https://littlebigmouse.mgth.fr/)** — 功能介绍、下载链接和使用指南，始终与本仓库保持同步。
>
> ⚠️ 请注意 **littlebigmouse.com 与本项目无关**。我们不运营该网站，也不知道是谁在运营，更无法为其发布的内容背书。Little Big Mouse 的唯一官方来源是本仓库（含 [Releases](https://github.com/mgth/LittleBigMouse/releases) 页面）和 [littlebigmouse.mgth.fr](https://littlebigmouse.mgth.fr/)。

> [!TIP]
> ## 🐧 新：Little Big Mouse 已上架 AUR
> Arch Linux 用户现在可以直接装包了——不用再手动克隆源码编译：
>
> ```bash
> paru -S littlebigmouse   # 或: yay -S littlebigmouse
> ```
>
> [![AUR version](https://img.shields.io/aur/version/littlebigmouse?logo=archlinux&logoColor=white&label=AUR)](https://aur.archlinux.org/packages/littlebigmouse)
> [![AUR last modified](https://img.shields.io/aur/last-modified/littlebigmouse?label=updated)](https://aur.archlinux.org/packages/littlebigmouse)
>
> 该包从 tag 源码构建，包含 desktop entry、图标和 `/dev/uinput` 的 udev 规则。还剩一个手动步骤——把自己加进 `input` 组，详见 [Linux](#linux实验性)。

> [!IMPORTANT]
> ## 🎉 5.6.0 已发布！
> **显示器位置跟 Windows 一致了。** 自动布局之前会丢失相邻屏幕之间的纵向偏移——一台比旁边那台高一点的显示器，结果整个堆到了一整屏高度之外，导致你看到的第一版布局和之后"按 Windows 配置布置"的结果对不上（#531）。现在这个问题已修复，两个方向能互相 round-trip。
>
> **边框阻力，在你想画的位置**（#522）：可以沿着任意边画分区，每个分区有自己的阻力，移动窗口和拖动窗口也有独立的设置。**实时更新**（#525）：你边改，鼠标引擎边收到，能在保存之前就感受布局——从「应用」按钮旁边的箭头里挑。当布局把光标困在无法点击的位置时，**按住 `Ctrl+Alt+Shift+M`** 就能把鼠标救回来（#528）——这个快捷键可以在选项里改。
>
> 现在退出时如果有未保存的修改会先询问（#530），C++ hook 已经被移除——只剩 Rust 守护进程，测试套件也终于在 CI 里跑起来了（#524）。
>
> **[⬇ 下载 5.6.0](https://github.com/mgth/LittleBigMouse/releases/tag/v5.6.0)** — 需要 [.NET 10 Runtime (x64)](https://dotnet.microsoft.com/en-us/download/dotnet/10.0)。
>
> 脱困快捷键目前仅 Windows 可用，Linux 版本后续单独发布。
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

- **平滑鼠标过渡**：在不同 DPI 设置的屏幕之间移动鼠标时，确保平滑且准确。
- **屏幕环绕**：光标可以从桌面最后一台显示器绕回第一台，水平或垂直方向均可。
- **显示尺寸调整**：可以调整各显示器的相对尺寸。
- **边框阻力**：在跨越屏幕边界前提供一定阻力。
- **脱困快捷键**：当布局把光标困在无法逃离的位置时，提供一个不需要点击的键盘出口。
- **实时更新**：编辑时直接感受布局效果。修改会在保存之前实时送到鼠标引擎，方便你用真鼠标试阻力或位置，而不必先应用再撤销。
- **显示器颜色和亮度均衡**：提供显示器颜色和亮度配置文件的控制。
- **显示器调试信息**：提供显示器和驱动的详细信息。

## 安装

1. 在 [Releases](https://github.com/DingMIKU/LittleBigMouse-zh-cn/releases) 页面下载最新版本。
2. 双击运行 Little Big Mouse 安装包。
3. （可选）修改默认安装路径。
4. 等待安装完成。
5. 从开始菜单启动程序。

## Linux（实验性）

Linux 移植版可用，但仍处于实验阶段。鼠标路由使用 evdev/uinput 后端——抓取物理鼠标设备并驱动一个虚拟指针（和 Windows 的 hook 实现完全一样），并提供 Wayland-portal 和 X11 兜底实现。本项目在 KDE Plasma 6（Wayland）上开发和测试；其他桌面环境的反馈非常欢迎，请到 [Issues](https://github.com/mgth/LittleBigMouse/issues) 页面提交。

### Arch Linux — 从 AUR 安装

[![AUR version](https://img.shields.io/aur/version/littlebigmouse?logo=archlinux&logoColor=white&label=AUR)](https://aur.archlinux.org/packages/littlebigmouse)

```bash
paru -S littlebigmouse   # 或: yay -S littlebigmouse
```

这就是完整的安装步骤。该包从 tag 源码构建 Rust hook 守护进程和 Avalonia UI，并安装：

- 应用本体到 `/usr/lib/littlebigmouse`，`littlebigmouse` 也会加到你的 `PATH`；
- desktop entry 和图标，可以在启动器中找到；
- udev 规则，授予 `input` 组对 `/dev/uinput` 的写权限。

它依赖 `dotnet-runtime-10.0` 而不打包 .NET，所以运行时安全更新会通过 pacman 走。`ddcutil`、`kscreen` 和 `argyllcms` 是可选依赖——分别用于显示器亮度/对比度控制、Plasma 布局检测和校色仪支持。

**还有一步需要手动操作**，因为包不能把你加进用户组：

```bash
sudo gpasswd -a "$USER" input   # 然后注销并重新登录
```

不加的话守护进程会回退到 Wayland portal 或 X11，那两种方式都没法在 KWin 上拦截相邻屏幕之间的光标穿越。需要注意的是，加入 `input` 组意味着你运行的任何程序都可以读取所有键盘和鼠标事件。

打包配方在 [`packaging/arch`](packaging/arch)；包的问题和其他问题一样，请提交到 [issue tracker](https://github.com/mgth/LittleBigMouse/issues)。

### 其他发行版 — 从源码构建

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

### 测试

```bash
dotnet test LittleBigMouse.sln
cargo test --manifest-path LittleBigMouse-Hook-Rust/Cargo.toml
```

CI 也是跑这两条命令，跑完才会开始构建可发布的产物。

## 使用

文档：https://littlebigmouse.mgth.fr/docs/ 和 https://github.com/mgth/LittleBigMouse/wiki

Little Big Mouse 提供单窗口界面，包含三个主要部分：

- **顶部面板**：访问显示和显示适配器信息的视图标签页，修改显示器的相对尺寸和位置，调整颜色和亮度配置。
- **中央面板**：显示你的显示设备信息，包括品牌和型号、能力、适配器以及相对位置。
- **底部面板**：导出或复制布局，以及作用于布局的操作——保存、应用、停止、撤销。

### 应用布局

「应用」按钮把布局交给鼠标引擎并保存。旁边的箭头用来选择修改如何送达：

- **点击时应用**（默认）：不按按钮，修改就不会送出去。
- **实时更新**：每改一处，运行的引擎都会立即收到——可以用真鼠标直接感受布局。

实时更新不会保存任何东西：真正把布局留下来的还是那个按钮，**撤销**会回到上次保存的版本。关掉应用之后这些也都不复存在——重启引擎时它只会回到你上次应用的布局，绝不会回到你只是"试试"的那个。

### 光标被困住了怎么办

布局有时会把光标留在一个出不去的位置——这时撤销、停止、托盘菜单都藏在一个你点不到的点击之后。**按住 `Ctrl+Alt+Shift+M` 大约一秒钟**鼠标就能回来：

- 如果当前是**实时更新**模式，刚才在试的那个布局会被丢掉，引擎回到你保存的那个；
- 否则引擎会停止，鼠标按 Windows 单独工作时那样运行，直到你再次启动。

这个组合可以在 **选项 → 鼠标 → 脱困快捷键** 里改：点一下再按下你想要的那个即可。如果其他程序已经占了这个组合，设置会告诉你——一个只有真正需要时才发现失灵的脱困方式，比没有更糟。

目前仅 Windows 可用——该设置在别处不会显示。Wayland 没有 portal 就没有全局快捷键，而从 evdev 读取键盘事件意味着要打开键盘设备，这对一个鼠标工具来说要求太高了。

## 支持

如果遇到问题或有改进建议，请在 [Issues](https://github.com/mgth/LittleBigMouse/issues) 页面开 issue。我们感谢你的反馈，并始终致力于改进这个工具。

**欢迎贡献**：您的帮助是无价的！无论是报告 bug、提出新功能还是提交 PR，我们都鼓励您参与。您的贡献会对 Little Big Mouse 的开发产生重大影响。**第一次贡献？** 看看 [这个指南](https://github.com/firstcontributions/first-contributions) 入门。

## 致谢

- **HLab 项目**：Little Big Mouse 的功能依赖 HLab 项目。查看 [HLab](https://github.com/mgth/HLab.Core) 和 [HLab.Avalonia](https://github.com/mgth/HLab.Avalonia) 仓库了解更多信息。
- **MouseKeyboardActivityMonitor**：受 [MouseKeyboardActivityMonitor](https://github.com/gmamaladze/globalmousekeyhook) 项目启发。
- **Task Scheduler Managed Wrapper**：使用 [Task Scheduler Managed Wrapper](https://github.com/dahall/TaskScheduler) 进行任务调度。

感谢使用 Little Big Mouse！
