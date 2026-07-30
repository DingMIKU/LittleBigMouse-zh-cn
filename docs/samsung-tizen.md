# Samsung Tizen 显示器控制

当 DDC/CI 不可用时，LittleBigMouse 可以通过网络控制 Samsung 智能显示器，例如 Odyssey OLED G8 G80SD。

## 配对

1. 把电脑和显示器接入同一个 LAN/VLAN。
2. 打开 Samsung 显示器的 VCP 视图。
3. 点击「搜索」（**Discover**），或手动输入显示器 IPv4 地址。
4. 点击「配对」（**Pair**），并在显示器弹出的提示中允许 `LittleBigMouse`。

配对前，先开启 **设置 > 全部设置 > 连接 > 网络 > 专家设置 > 通过移动设备开机** 和 **IP Remote** 两项。Samsung 文档说明，通过移动设备开机是本机型启用 IP Remote 的前置条件。**访问通知（Access Notification）** 属于另一套移动/内容分享设备管理功能，**不会**启用 IP 控制通道。

如果显示器弹出配对提示，请允许 `LittleBigMouse`。根据「访问通知」设置和固件版本，显示器可能直接放行而不显示提示。

Wi-Fi 关联信息、MAC 地址和 Tizen 遥控 token 会按 EDID 显示器分别存储在 LittleBigMouse 配置目录的 `samsung-tizen.json` 中。MAC 地址从 Samsung 的 device-information API 自动获取；手动输入仅作为兜底。在 Unix 系统上，文件以仅当前用户可读的方式创建。

## 控制项

面板提供关机、Wake-on-LAN、Home、Settings、Source 以及方向键等遥控按键。Wake-on-LAN 还需要启用显示器的网络唤醒选项；不同固件版本的措辞和菜单位置可能不同。

Tizen 的本地遥控通道不暴露可读的亮度、对比度或 RGB 数值。画面设置可以通过显式的按键宏来自动化执行。宏由 `KEY_` 名称和可选的毫秒延时组成：

```text
KEY_MENU,700,KEY_DOWN,KEY_ENTER
```

逗号、分号和 `+` 都可作为分隔符。数字会改变前一个按键的延时；否则按键间默认等待 150 毫秒。延时上限为 10 秒。请针对显示器当前的固件和画面模式录制宏，因为 Samsung 在 SDR、HDR、游戏模式和不同固件版本之间的菜单顺序可能不一致。

## 网络细节

- 发现设备使用 SSDP 多播，并可平滑回退到手动 IPv4 输入。
- 设备信息从 `http://MONITOR:8001/api/v2/` 读取。
- 遥控指令使用配对后的 TLS WebSocket 端点（端口 8002）。
- 显示器使用设备自生成的 TLS 证书，证书仅在客户端显式选择该 IPv4 地址时接受。
- 开机指令会向 UDP 9 端口发送三份标准 Wake-on-LAN 魔术包。
