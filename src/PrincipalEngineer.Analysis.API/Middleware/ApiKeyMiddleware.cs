using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using PrincipalEngineer.Analysis.Infrastructure.Options;

namespace PrincipalEngineer.Analysis.API.Middleware;

public class ApiKeyMiddleware
{
    private readonly RequestDelegate _next;
    private readonly AuthOptions _options;

    public ApiKeyMiddleware(RequestDelegate next, IOptions<AuthOptions> options)
    {
        _next = next;
        _options = options.Value;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // If no API key is configured, allow all traffic (dev/default behavior)
        if (string.IsNullOrWhiteSpace(_options.ApiKey))
        {
            await _next(context);
            return;
        }

        var headerName = string.IsNullOrWhiteSpace(_options.ApiKeyHeader) ? "X-API-KEY" : _options.ApiKeyHeader;
        if (!context.Request.Headers.TryGetValue(headerName, out var providedKey) || providedKey != _options.ApiKey)
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsync("Unauthorized");
            return;
        }

        await _next(context);
    }
}
