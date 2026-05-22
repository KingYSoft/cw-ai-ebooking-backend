# SjcEBooking.Web.Host

## Project Description

`SjcEBooking.Web.Host` is the runnable ASP.NET Core host project for the SJC backend.
It exposes HTTP APIs, wires up the web application startup pipeline, registers SignalR hubs, and initializes runtime services such as scheduled jobs and file storage folders under `wwwroot`.

## Project Structure

The main folders and files in this project are:

- `Configuration/`: host-level configuration and startup support classes.
- `Controllers/`: API controllers exposed by the backend host.
- `Hubs/`: SignalR hub implementations and real-time notification support.
- `PdfTemplates/`: embedded PDF templates copied to build and publish output.
- `Properties/`: project-level runtime and launch metadata.
- `wwwroot/`: static web root and runtime file storage location.
- `Program.cs`: application entry point.
- `Startup.cs`: ASP.NET Core startup registration and middleware pipeline.
- `SjcEBookingWebHostModule.cs`: ABP module initialization, Quartz scheduling, and application folder setup.
- `appsettings.json`: base configuration file tracked by the repository.
- `appsettings.Development.json.example`: template for local development overrides.
- `Dockerfile`: container build definition for this host project.
- `NLog.config`: logging configuration.
- `SjcEBooking.Web.Host.csproj`: project definition targeting .NET 8.

## Local Configuration

To customize the backend configuration for your local environment:

1. Copy `appsettings.Development.json.example` to a new file.
2. Rename the new file to `appsettings.Development.json`.
3. Update `appsettings.Development.json` with your local settings.
4. Do not modify any other configuration files.

Do not commit machine-specific or sensitive values to the repository.

## Run Locally

Use the following command from the repository root to start the host project locally:

```powershell
dotnet run --project src/SjcEBooking.Web.Host/SjcEBooking.Web.Host.csproj
```

If needed, build the solution first:

```powershell
pwsh build.ps1
```
