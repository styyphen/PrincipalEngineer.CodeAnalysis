## Migration usage

- One-off migration:
  `dotnet run --project src/PrincipalEngineer.Analysis.API/PrincipalEngineer.Analysis.API.csproj -- --migrate`

- Docker migrate job:
  `docker compose -f docker/compose-migrate.yml up migrate`
