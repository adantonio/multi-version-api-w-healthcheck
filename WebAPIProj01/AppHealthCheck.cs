using Microsoft.Extensions.Diagnostics.HealthChecks;

public class AppHealthCheck : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        return await Task.FromResult(HealthCheckResult.Healthy("Healthy!"));
    }
}