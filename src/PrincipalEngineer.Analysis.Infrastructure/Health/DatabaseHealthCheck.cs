using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using PrincipalEngineer.Analysis.Infrastructure.Persistence;

namespace PrincipalEngineer.Analysis.Infrastructure.Health;

public class DatabaseHealthCheck : IHealthCheck
{
    private readonly AnalysisDbContext _dbContext;

    public DatabaseHealthCheck(AnalysisDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        try
        {
            await _dbContext.Database.ExecuteSqlRawAsync("SELECT 1", cancellationToken);
            return HealthCheckResult.Healthy();
        }
        catch (System.Exception ex)
        {
            return HealthCheckResult.Unhealthy("Database unreachable", ex);
        }
    }
}
