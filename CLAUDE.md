# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Quick Start

This is an ASP.NET Core 9.0 REST API for searching cars. The project uses:
- **Framework**: ASP.NET Core 9.0
- **Language**: C# with nullable reference types enabled
- **API Documentation**: OpenAPI / Swagger UI
- **Structure**: Controllers-based REST API

## Build & Run Commands

```powershell
# Restore dependencies
dotnet restore

# Build the project
dotnet build

# Run the application (starts on https://localhost:5001 by default)
dotnet run

# Run in Release mode
dotnet build -c Release
dotnet run -c Release

# Clean build artifacts
dotnet clean
```

The application includes Swagger UI for testing endpoints. When running locally, navigate to `https://localhost:5001/swagger/ui` to view the API documentation.

## Project Architecture

The project follows a simple controller-based REST API pattern:

- **[Program.cs](CarsSearcher/Program.cs)**: ASP.NET Core application setup. Configures services (Controllers, OpenAPI), middleware pipeline (HTTPS redirection, authorization), and Swagger UI in development.
- **[CarsController.cs](CarsSearcher/Controllers/CarsController.cs)**: Single API endpoint at `/cars` that returns a hardcoded list of cars. This is the main entry point for the API.
- **[Car.cs](CarsSearcher/Car.cs)**: Simple data model representing a car with properties: Id, Make, Model, and Year.
- **[appsettings.json](CarsSearcher/appsettings.json)**: Configuration file for application settings.
- **[CarsSearcher.csproj](CarsSearcher/CarsSearcher.csproj)**: Project file defining target framework (.NET 9.0), compiler options, and NuGet dependencies.

## Key Dependencies

- **Microsoft.AspNetCore.OpenApi**: Provides OpenAPI (Swagger) support for the API
- **Swashbuckle.AspNetCore.SwaggerUI**: Provides Swagger UI for interactive API documentation

## Development Notes

- **Comments**: Use comments sparingly. Only comment complex code where the intent is not obvious from reading it. Avoid comments that simply restate what the code does.
- Nullable reference types are enabled (`<Nullable>enable</Nullable>`), so always consider nullability when adding properties or parameters.
- Implicit usings are enabled, so common namespaces (System, System.Collections.Generic, etc.) don't need explicit using statements.
- The API currently returns hardcoded data; when adding persistence or a data source, consider adding a service layer or repository pattern.
