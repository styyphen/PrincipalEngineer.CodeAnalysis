using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace PrincipalEngineer.Analysis.Infrastructure.Persistence;

public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<AnalysisDbContext>
{
    public AnalysisDbContext CreateDbContext(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json", optional: true)
            .AddEnvironmentVariables()
            .Build();

        var optionsBuilder = new DbContextOptionsBuilder<AnalysisDbContext>();
        var connectionString = configuration.GetConnectionString("Default") ??
                               "Host=localhost;Port=5432;Database=pe_tool;Username=pe_user;Password=pe_pass";
        optionsBuilder.UseNpgsql(connectionString);

        return new AnalysisDbContext(optionsBuilder.Options);
    }
}
