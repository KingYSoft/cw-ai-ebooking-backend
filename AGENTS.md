# Repository Guidelines

## Project Structure & Module Organization
`SjcEBooking.sln` is the backend solution entry point. Main code lives under `src/`: `SjcEBooking.Web.Host` is the runnable API host, `SjcEBooking.Web.Core` contains web pipeline code, `SjcEBooking.Application` handles application services, `SjcEBooking.DomainService` contains domain logic and scheduled jobs, and `SjcEBooking.DomainService.Share` holds shared entities and repository contracts. Database-specific code is in `src/SjcEBooking.SqlServer`; `test/SjcEBooking.Tests` contains the xUnit test suite; `tools/SjcEBooking.EntityGenerate` contains entity generation utilities; `docs/` stores supporting design and API notes.

## Build, Test, and Development Commands
Use .NET SDK `8.0.416` from `global.json`.

- `pwsh build.ps1` builds `SjcEBooking.sln` in `Debug`.
- `pwsh build.ps1 -Configuration Release` builds a release package.
- `dotnet test test/SjcEBooking.Tests/SjcEBooking.Tests.csproj` runs the full test suite.
- `dotnet test test/SjcEBooking.Tests/SjcEBooking.Tests.csproj --filter "FullyQualifiedName~Health"` runs a targeted test slice.
- `dotnet run --project src/SjcEBooking.Web.Host/SjcEBooking.Web.Host.csproj` starts the API host locally.
- `dotnet format SjcEBooking.sln --verify-no-changes` checks formatting when you need a style gate.

## Coding Style & Naming Conventions
Follow existing C# conventions: 4-space indentation, PascalCase for types and public members, camelCase for locals and parameters, and one class per file. Keep project layering strict: web -> application -> domain -> shared/data access. Name tests `*Tests.cs`; keep generated or database-backed entity files in their established folders such as `Po/`, `Migrations/`, and `Generates/`.

## Testing Guidelines
Tests use `xUnit` with `Shouldly` and `Facade.AspNetCore.TestBase`. Add focused tests for each bug fix or feature, especially around health checks, logs, PDF flows, and repository behavior. Prefer narrow `dotnet test --filter` runs during development, then run the full `test/SjcEBooking.Tests/SjcEBooking.Tests.csproj` before opening a PR.

## Commit & Pull Request Guidelines
Local `.git` history is not available in this workspace snapshot, so use the repository's documented conventions. Keep branch names descriptive, such as `feature/order-module`, `fix/pdf-storage-path`, or `refactor/user-cache`. Write small, single-purpose commits with concise prefixes like `backend: fix invoice status transition` or `docs: update setup instructions`. PRs should include a change summary, impacted modules, test evidence, and any config or schema changes.

## Security & Configuration Tips
Do not commit secrets, tokens, or connection strings. Keep environment-specific values in `appsettings*.json` or user secrets, and document any new settings in `README.md` or `docs/` when behavior changes.
