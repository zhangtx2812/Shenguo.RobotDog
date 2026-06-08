# 编译 & 运行说明

## 环境要求

- Windows 10/11
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [FFmpeg](https://ffmpeg.org/download.html)（远程推流功能需要）— 加入系统 PATH

## 编译运行

```bash
cd RobotDogViewer
dotnet restore          # 下载 NuGet 包（LibVLCSharp + VLC 本体）
dotnet run              # 调试运行

dotnet publish -c Release -r win-x64 --self-contained  # 发布独立包
```

> 首次 `dotnet restore` 会下载约 80 MB 的 VLC 本体库（VideoLAN.LibVLC.Windows）

## 功能说明

### 📹 视频监控
- 选择内置设备（ZSL-1 / 钢镚 L1）或手动输入 RTSP 地址
- 点击「连接」实时查看视频，支持全屏和截图
- 自动解码 H.264，低延迟播放

### 📡 远程推流（4G/5G 巡检）
1. 填写云服务器 IP（需先部署 `cloud_server/` 中的 Docker 服务）
2. 点击「开始推流」，通过 FFmpeg 将 RTSP 转推到云端 RTMP
3. 任意设备浏览器访问 `http://云服务器IP:5000` 即可查看

### ⚙️ 设备管理
- 内置 ZSL-1 和钢镚 L1 配置（不可删除）
- 可新增、编辑、删除自定义设备
- 配置自动保存到 `settings.json`

## 云端服务部署（远程推流需要）

```bash
cd cloud_server
docker compose up -d
```

开放端口：1935（RTMP）、8080（SRS HLS/API）、5000（Web 查看器）
