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

# Karpathy Guidelines

Behavioral guidelines to reduce common LLM coding mistakes, derived from [Andrej Karpathy's observations](https://x.com/karpathy/status/2015883857489522876) on LLM coding pitfalls.

**Tradeoff:** These guidelines bias toward caution over speed. For trivial tasks, use judgment.

## 1. Think Before Coding

**Don't assume. Don't hide confusion. Surface tradeoffs.**

Before implementing:

- State your assumptions explicitly. If uncertain, ask.
- If multiple interpretations exist, present them - don't pick silently.
- If a simpler approach exists, say so. Push back when warranted.
- If something is unclear, stop. Name what's confusing. Ask.

## 2. Simplicity First

**Minimum code that solves the problem. Nothing speculative.**

- No features beyond what was asked.
- No abstractions for single-use code.
- No "flexibility" or "configurability" that wasn't requested.
- No error handling for impossible scenarios.
- If you write 200 lines and it could be 50, rewrite it.

Ask yourself: "Would a senior engineer say this is overcomplicated?" If yes, simplify.

## 3. Surgical Changes

**Touch only what you must. Clean up only your own mess.**

When editing existing code:

- Don't "improve" adjacent code, comments, or formatting.
- Don't refactor things that aren't broken.
- Match existing style, even if you'd do it differently.
- If you notice unrelated dead code, mention it - don't delete it.

When your changes create orphans:

- Remove imports/variables/functions that YOUR changes made unused.
- Don't remove pre-existing dead code unless asked.

The test: Every changed line should trace directly to the user's request.

## 4. Goal-Driven Execution

**Define success criteria. Loop until verified.**

Transform tasks into verifiable goals:

- "Add validation" → "Write tests for invalid inputs, then make them pass"
- "Fix the bug" → "Write a test that reproduces it, then make it pass"
- "Refactor X" → "Ensure tests pass before and after"

For multi-step tasks, state a brief plan:

```
1. [Step] → verify: [check]
2. [Step] → verify: [check]
3. [Step] → verify: [check]
```

Strong success criteria let you loop independently. Weak criteria ("make it work") require constant clarification.
