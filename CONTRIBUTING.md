# CONTRIBUTING

Thank you for contributing to the SJC Freight Management System backend. This document defines the working conventions for this repository.

## 1. Repository Structure

- `sjc_backend/`: .NET 8 backend source code, with `SjcEBooking.sln` as the solution entry point

## 2. Development Environment

- .NET SDK 8.0
- Git

## 3. Quick Start

Run the following commands from the `sjc_backend` directory:

```bash
dotnet build SjcEBooking.sln
dotnet test test/SjcEBooking.Tests/SjcEBooking.Tests.csproj
dotnet run --project src/SjcEBooking.Web.Host/SjcEBooking.Web.Host.csproj
```

## 4. Branching and Development Flow

Use the following workflow:

1. Pull the latest code from `dev` and create a feature branch:

```bash
git checkout dev
git pull origin dev

git checkout -b feature/order-module

git checkout dev
git pull origin dev

git checkout feature/order-module
git merge dev
git push
```

- `feature/<short-description>`
- `fix/<short-description>`
- `refactor/<short-description>`

2. Keep commits small and focused on a single topic.
3. Open a PR after local verification passes.
4. Merge only after code review and CI pass.

## 5. Code Style

- Follow standard C# naming and layered architecture conventions.
- Name new test files with the `*Tests.cs` pattern.
- Run the following before committing:

```bash
dotnet build SjcEBooking.sln
dotnet test test/SjcEBooking.Tests/SjcEBooking.Tests.csproj
```

## 6. Commit Message Guidelines

This repository does not enforce a strict commit format, but use a short prefix plus clear intent when possible:

- `backend: fix invoice status transition`
- `docs: update setup instructions`

Avoid mixing unrelated changes in a single commit.

## 7. Pull Request Guidelines

A PR should include at least:

- A summary of what changed and why
- The affected scope: backend, APIs, database, configuration
- Test evidence: commands executed and results
- Notes for configuration changes, such as new environment variables or settings

Include regression risks and validation steps when relevant.

## 8. Testing and Quality Gates

Before merging, make sure:

- Backend build and tests pass
- Key business paths have been manually verified where needed, such as login, primary submission flows, and important queries

The project does not currently enforce a hard coverage threshold, but new or changed features should include targeted tests.

## 9. Configuration and Security

- Backend configuration uses `appsettings*.json`
- Never commit secrets, passwords, tokens, or database connection strings
- Document new configuration items in the PR description or `README.md`

## 10. Documentation Maintenance

Update documentation when you change:

- Startup, build, or test commands
- Environment variables or configuration
- Important development workflows

---

If this document conflicts with repository automation or CI rules, follow the actual checks and CI results in the repository.
