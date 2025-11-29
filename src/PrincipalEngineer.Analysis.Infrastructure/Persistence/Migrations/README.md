To scaffold the initial migration locally:

```
dotnet tool install --global dotnet-ef # if not installed
cd /mnt/c/dev/LexisNexis/Principal-Engineer
DOTNET_ENVIRONMENT=Development dotnet ef migrations add InitialCreate -p src/PrincipalEngineer.Analysis.Infrastructure -s src/PrincipalEngineer.Analysis.API -o Persistence/Migrations
```

Apply migration at startup or via CLI:
```
dotnet ef database update -p src/PrincipalEngineer.Analysis.Infrastructure -s src/PrincipalEngineer.Analysis.API
```

For Docker compose, consider a one-off migration job or a startup flag in API/worker to run `Database.Migrate()`.
