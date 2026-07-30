# Hisense VIDAA 投影机控制

VCP 视图现在为 EDID 厂商为 `HEC`（包括 C1）的显示器提供 Hisense VIDAA 控制卡片。输入投影机 IP，LittleBigMouse 即可从网络路由中导出控制器 MAC（跨路由子网也支持）。投影机 MAC 是可选项，仅用于 Wake-on-LAN。导航按键通过本地 VIDAA MQTT 端点（TLS，端口 36669）发送；Wake 使用标准的广播魔术包。

配对前，LittleBigMouse 直接通过 IP 读取投影机的 UPnP 描述符，并根据 `transport_protocol` 选择协议。老的 RemoteNOW 设备（如 C1，即 `2160`）使用静态 MQTT 服务凭据和 `<CONTROLLER MAC>$normal` 主题。新的 VIDAA 设备使用基于时间的凭据和访问令牌。如果描述符不可用，会按顺序尝试新的凭据算法。

C1 需要官方 Android VIDAA 应用中附带的私有客户端证书。该证书不能与 LittleBigMouse 一起分发。请提取 PKCS#12 文件（`client_mobile_android.p12`，或在混淆 APK 中的 `res/3R.p12`），并复制到 `~/.config/LittleBigMouse/vidaa-client.p12`。密码会自动检测。连接使用双向 TLS 1.2，然后显示投影机 PIN 并保存签发的 VIDAA 访问令牌。
