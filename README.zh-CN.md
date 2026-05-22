# SJC 后端

## 项目概述

本仓库包含一个货运管理系统，覆盖端到端的物流运营流程。系统支持进出口业务流程、提单处理、EDI 集成、报表、财务以及自动化功能，用于提升日常运营和合规工作的效率。

后端基于 .NET 8 构建，并采用分层架构，将 Web 宿主、应用服务、领域服务、共享领域模型和 SQL Server 持久化分别放在独立项目中。

## 核心能力

- 进出口货运流程
- 提单和运输单证处理
- EDI 相关集成支持
- 报表和运营跟踪
- 财务相关业务流程
- 自动化和定时后台任务
- 基于 SignalR 的实时通知

## 解决方案结构

- `src/SjcEBooking.Web.Host/`：API 宿主和运行时入口
- `src/SjcEBooking.Web.Core/`：ASP.NET Core 基础设施、中间件、控制器和认证
- `src/SjcEBooking.Application/`：应用服务和业务用例
- `src/SjcEBooking.DomainService/`：领域逻辑、调度和系统功能
- `src/SjcEBooking.DomainService.Share/`：共享实体、DTO 和仓储契约
- `src/SjcEBooking.SqlServer/`：EF Core 持久化和迁移
- `test/SjcEBooking.Tests/`：自动化测试

## 快速开始

在仓库根目录运行以下命令：

```bash
dotnet build SjcEBooking.sln
dotnet test test/SjcEBooking.Tests/SjcEBooking.Tests.csproj
dotnet run --project src/SjcEBooking.Web.Host/SjcEBooking.Web.Host.csproj
```

## 配置

应用配置存放在 `src/SjcEBooking.Web.Host/appsettings*.json`。在本地运行或部署前，请检查连接字符串和特定环境的配置值。
