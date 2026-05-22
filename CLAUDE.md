# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Building, Testing, and Development

### Build Commands

Build the solution (Debug, default):
```bash
pwsh build.ps1
```

Build with Release configuration:
```bash
pwsh build.ps1 -Configuration Release
```

Direct dotnet CLI equivalent:
```bash
dotnet build SjcEBooking.sln -c Debug -m:1 -p:RestoreUseStaticGraphEvaluation=true
```

### Running Tests

Run all tests:
```bash
dotnet test SjcEBooking.sln
```

Run tests with verbose output:
```bash
dotnet test test/SjcEBooking.Tests/SjcEBooking.Tests.csproj --logger "console;verbosity=detailed"
```

Run a single test by name (replace `TestMethodName` with actual method):
```bash
dotnet test test/SjcEBooking.Tests/SjcEBooking.Tests.csproj --filter "FullyQualifiedName~TestMethodName"
```

Run tests by class:
```bash
dotnet test test/SjcEBooking.Tests/SjcEBooking.Tests.csproj --filter "ClassName~TestClassName"
```

The test framework is **xUnit** with **Shouldly** assertions and **Facade.AspNetCore.TestBase** for test infrastructure.

### Code Formatting

No automated linting is configured in the project. If needed, you can use dotnet-format:
```bash
dotnet format SjcEBooking.sln --verify-no-changes  # Check only
dotnet format SjcEBooking.sln                       # Apply formatting
```

The project suppresses XML documentation warnings (CS1591, CS1570, CS1573) via `common.props`.

## High-Level Architecture

This is a **layered .NET 8.0 backend API** built on the **Facade Framework** (which abstracts ABP - Application Blank Platform). It's designed as a shipping/logistics system with Domain-Driven Design principles.

### Dependency Layers

Projects are organized in a strict dependency hierarchy (top to bottom):

```
SjcEBooking.Web.Host (entry point, runs on port 21021)
  ↓ depends on
SjcEBooking.Web.Core (ASP.NET Core middleware, controllers, SignalR hubs, auth)
  ↓ depends on
SjcEBooking.Application (service layer, business rules orchestration)
  ↓ depends on
SjcEBooking.DomainService (domain logic, background jobs, feature flags, settings)
  ↓ depends on
SjcEBooking.DomainService.Share (entity models, repositories, shared DTOs)
  ↓ depends on
SjcEBooking.SqlServer / SjcEBooking.Oracle / SjcEBooking.MySql (database access - pluggable)
```

**Key Design Rule**: Each layer only knows about layers below it. No upward dependencies or circular references.

### Core Components

**SjcEBooking.Web.Host**
- Application entry point (Program.cs/Startup.cs)
- Loads all modules via Facade framework
- Configures Quartz scheduler for background jobs (e.g., `SignalRUpdateSystemSchedule` runs every 5 seconds)

**SjcEBooking.Web.Core**
- `SjcEBookingControllerBase` - Base class for all API controllers
- `SjcEBookingServiceCollectionExtensions` - Middleware pipeline setup:
  - JWT Bearer authentication
  - CORS (allows localhost:4200, 8080, 3000)
  - SignalR at `/signalr` endpoint
  - Request deduplication via `DebounceActionFilter`
  - Localization middleware (supports EN, ZH-Hans)

**SjcEBooking.Application**
- Service classes handling API requests
- Translates HTTP requests to domain operations
- `SjcEBookingApplicationBase` - Generic service base classes with entity CRUD operations

**SjcEBooking.DomainService**
- Core business logic and domain concepts
- **Schedules**: Quartz jobs for scheduled tasks
- **BackgroundWorkers**: Long-running workers (e.g., `ClearLoggerWorker`)
- **Features**: Feature toggles and provider patterns
- **SettingDefinitions**: Configuration providers (email, localization, etc.)
- **Localization**: i18n resources as XML files (English, Simplified Chinese)
- **Navigation**: Menu/navigation structure definitions

**SjcEBooking.DomainService.Share**
- **Po** folder: Entity models (persistence objects)
  - Business: `CON_CONSOL` (consolidation), `CTR_CONTAINER`, `SHP_SHIPMENT`, `JOB_JOB`, `JCH_JOB_CHARGE`, `TTH_TRANSACTION_HEADER`, `TTL_TRANSACTION_LINES`
  - System: `SYS_USER`, `SYS_COMPANY`, `SYS_BRANCH`, `SYS_DEPT`
  - All inherit from ABP's `Entity<TKey>` with soft-delete support
- **App** folder: Configuration and DTOs
- **Repositories** folder: Repository abstractions and implementations

**Database Access Layer**
- **Primary**: `SjcEBooking.SqlServer` - EF Core DbContext (`SjcEBookingSqlServerDbContext`)
  - Uses EF Core 8.0.22
  - Soft-delete pattern on all entities
  - Audit fields: `CreationTime`, `CreatorUserId`, `LastModificationTime`, `LastModifierUserId`, `DeletionTime`, `DeleterUserId`
- **Alternative**: `SjcEBooking.Oracle` and `SjcEBooking.MySql` - Dapper-based implementations (switchable via project references)
- **Database**: `SjcEBookingDb` on localhost (dev: User=sa, Password=123456)

### Key Architectural Patterns

1. **Dependency Injection**: All components use ABP's DI container registered via Facade conventions
2. **Soft Deletes**: All entities support logical deletion (never physically deleted)
3. **Audit Trail**: Automatic tracking of create/modify/delete metadata
4. **Multi-Database Support**: Can switch between SQL Server, Oracle, MySQL by changing project references in `SjcEBooking.DomainService.csproj`
5. **Background Jobs**: Quartz scheduler for scheduled tasks; Hangfire integration supported
6. **Real-Time Updates**: SignalR for client notifications
7. **JWT Authentication**: Token-based auth with configurable expiration (default: 1 day)
8. **Localization**: XML-based i18n, culture resolved from HTTP headers

### Configuration

**appsettings.Development.json** contains:
- Connection strings (Default for Oracle, SqlServer, MySql)
- JWT Bearer security key, issuer, audience
- CORS allowed origins
- Logging levels
- Facade app configuration

**Common MSBuild Properties** (`common.props`):
- Auto-generates XML documentation
- Suppresses documentation warnings for missing comments

### Testing Patterns

- **Test Framework**: xUnit
- **Assertions**: Shouldly (fluent API)
- **Base Class**: `Facade.AspNetCore.TestBase` provides infrastructure for integration tests
- Tests reside in `test/SjcEBooking.Tests/` with a `Health` folder for health check tests

### Code Generation

- **Codex Skills**: `excel-entity-generator` - Generates entities from Excel templates
- **Facade CLI**: Entity generation available via `dotnet tool install --global Facade.ToolCLI`

## Important Notes

- The `.NET SDK` version is pinned to `8.0.416` in `global.json` with `latestFeature` roll-forward
- Build uses `-m:1` (single-threaded) for reproducibility; adjust `-m` flag for faster parallel builds if needed
- Static graph evaluation is enabled for faster dependency resolution
- No automatic code formatting is enforced; coordinate style with the team before making style changes
- All background jobs are managed through Quartz; check `SjcEBooking.DomainService/Schedules` for defined schedules
