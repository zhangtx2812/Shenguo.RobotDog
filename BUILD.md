# RobotDog ABP 项目

原 WPF 桌面版已移至 `legacy/RobotDogViewer/`，当前为 **ABP 10 + Blazor WebAssembly** 架构。

## 环境要求

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [FFmpeg](https://ffmpeg.org/download.html)（远程推流需要，加入 PATH）

## 启动

在**解决方案根目录**（含 `RobotDog.slnx`）执行：

```bash
# 1. 数据库迁移（首次运行）
dotnet ef database update --project src/RobotDog.EntityFrameworkCore --startup-project src/RobotDog.DbMigrator
dotnet run --project src/RobotDog.DbMigrator

# 2. 启动 API 宿主
dotnet run --project src/RobotDog.HttpApi.Host

# 3. 启动 Blazor 前端（新终端）
dotnet run --project src/RobotDog.Blazor
```

数据库文件：`RobotDog.db`（自动定位到解决方案根目录）

- API：https://localhost:44385
- Blazor UI：https://localhost:44378
- 默认账号：`admin` / `1q2w3E*`

## 功能模块

| 页面 | 路径 | 说明 |
|------|------|------|
| 视频监控 | `/monitoring` | 选择设备、查看 RTSP 与 WiFi 信息 |
| 设备管理 | `/devices` | CRUD 管理机器狗设备（内置设备不可删） |
| 远程推流 | `/stream-push` | FFmpeg 将 RTSP 推送到云端 RTMP |

## 解决方案结构

```
src/
├── RobotDog.Domain              # 实体、数据种子
├── RobotDog.Application         # 应用服务、推流管理
├── RobotDog.Application.Contracts
├── RobotDog.EntityFrameworkCore # EF Core + SQLite
├── RobotDog.HttpApi.Host        # API + 认证
└── RobotDog.Blazor              # Blazor WASM 宿主
```
