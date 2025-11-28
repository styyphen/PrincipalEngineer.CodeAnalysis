# Principal Engineer Code Analysis Tool

A .NET 8.0 code analysis platform for architectural review and code quality assessment.

## Project Structure

- **API** - REST API service
- **CLI** - Command-line interface
- **Core** - Domain logic
- **Infrastructure** - Data access and external services
- **Rules** - Analysis rules engine
- **Shared** - Common models and utilities
- **Workers** - Background processing service

## Getting Started

### Prerequisites
- .NET 8.0 SDK
- Docker & Docker Compose

### Run with Docker
```bash
docker-compose -f docker/docker-compose.yml up
```

### Development
```bash
dotnet build
dotnet test
```

## Status
In active development - foundational phase.
