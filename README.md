# SJC Backend

## Project Overview

This repository contains a freight management system that covers end-to-end logistics operations. It supports import and export workflows, bill of lading processing, EDI integration, reporting, finance, and automation features to streamline daily operations and compliance.

The backend is built on .NET 8 and follows a layered architecture with separate projects for web hosting, application services, domain services, shared domain models, and SQL Server persistence.

## Core Capabilities

- Import and export shipment workflows
- Bill of lading and shipping document processing
- EDI-related integration support
- Reporting and operational tracking
- Finance-related business flows
- Automation and scheduled background jobs
- Real-time notifications with SignalR

## Solution Structure

- `src/SjcEBooking.Web.Host/`: API host and runtime entry point
- `src/SjcEBooking.Web.Core/`: ASP.NET Core infrastructure, middleware, controllers, and authentication
- `src/SjcEBooking.Application/`: application services and business use cases
- `src/SjcEBooking.DomainService/`: domain logic, scheduling, and system features
- `src/SjcEBooking.DomainService.Share/`: shared entities, DTOs, and repository contracts
- `src/SjcEBooking.SqlServer/`: EF Core persistence and migrations
- `test/SjcEBooking.Tests/`: automated tests

## Getting Started

Run the following commands from the repository root:

```bash
dotnet build SjcEBooking.sln
dotnet test test/SjcEBooking.Tests/SjcEBooking.Tests.csproj
dotnet run --project src/SjcEBooking.Web.Host/SjcEBooking.Web.Host.csproj
```

## Configuration

Application settings are stored in `src/SjcEBooking.Web.Host/appsettings*.json`. Review connection strings and environment-specific values before running locally or deploying.
