# SjcEBooking.Web.Host

## 项目说明

`SjcEBooking.Web.Host` 是 SJC 后端中可运行的 ASP.NET Core 宿主项目。
它负责暴露 HTTP API、组装 Web 应用启动管道、注册 SignalR Hub，并初始化运行时服务，例如定时任务以及 `wwwroot` 下的文件存储目录。

## 项目结构

本项目的主要目录和文件如下：

- `Configuration/`：宿主层配置和启动支持类。
- `Controllers/`：后端宿主暴露的 API 控制器。
- `Hubs/`：SignalR Hub 实现和实时通知支持。
- `PdfTemplates/`：嵌入式 PDF 模板，会复制到构建和发布输出目录。
- `Properties/`：项目级运行时和启动元数据。
- `wwwroot/`：静态 Web 根目录和运行时文件存储位置。
- `Program.cs`：应用程序入口点。
- `Startup.cs`：ASP.NET Core 启动注册和中间件管道。
- `SjcEBookingWebHostModule.cs`：ABP 模块初始化、Quartz 调度和应用目录设置。
- `appsettings.json`：仓库跟踪的基础配置文件。
- `appsettings.Development.json.example`：本地开发覆盖配置模板。
- `Dockerfile`：此宿主项目的容器构建定义。
- `NLog.config`：日志配置。
- `SjcEBooking.Web.Host.csproj`：面向 .NET 8 的项目定义。

## 本地配置

如需为本地环境自定义后端配置：

1. 将 `appsettings.Development.json.example` 复制为一个新文件。
2. 将新文件重命名为 `appsettings.Development.json`。
3. 使用你的本地设置更新 `appsettings.Development.json`。
4. 不要修改任何其他配置文件。

不要将特定机器的配置或敏感值提交到仓库。

## 本地运行

在仓库根目录运行以下命令即可在本地启动宿主项目：

```powershell
dotnet run --project src/SjcEBooking.Web.Host/SjcEBooking.Web.Host.csproj
```

如有需要，可先构建解决方案：

```powershell
pwsh build.ps1
```
