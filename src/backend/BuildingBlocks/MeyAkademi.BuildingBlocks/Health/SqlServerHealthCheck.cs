using MeyAkademi.BuildingBlocks.Modules;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace MeyAkademi.BuildingBlocks.Health;

/// <summary>
/// ConnectionStrings altındaki her bağlantıyı ve etkin modüllerin bağlantılarını sınar.
/// Hiç bağlantı yoksa hazır sayılmaz. Hata ayrıntısı yanıta ve loga verilmez.
/// </summary>
internal sealed class SqlServerHealthCheck(IConfiguration configuration, ModuleRegistry modules) : IHealthCheck
{
    private const int TimeoutSeconds = 3;

    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        var names = configuration.GetSection("ConnectionStrings").GetChildren().Select(c => c.Key)
            .Union(modules.Enabled.Where(m => m.Schema is not null).Select(m => m.Name), StringComparer.OrdinalIgnoreCase)
            .ToArray();

        if (names.Length == 0)
            return HealthCheckResult.Unhealthy("Bağlantı dizesi tanımlı değil.");

        var results = await Task.WhenAll(names.Select(n => CanQueryAsync(configuration.GetConnectionString(n), cancellationToken)));

        return results.All(ok => ok)
            ? HealthCheckResult.Healthy()
            : HealthCheckResult.Unhealthy("SQL Server erişilemiyor.");
    }

    private static async Task<bool> CanQueryAsync(string? connectionString, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
            return false;

        try
        {
            var builder = new SqlConnectionStringBuilder(connectionString) { ConnectTimeout = TimeoutSeconds };
            await using var connection = new SqlConnection(builder.ConnectionString);
            await connection.OpenAsync(ct);
            await using var command = new SqlCommand("SELECT 1", connection) { CommandTimeout = TimeoutSeconds };
            await command.ExecuteScalarAsync(ct);
            return true;
        }
        catch (Exception e) when (e is SqlException or ArgumentException or InvalidOperationException)
        {
            return false;
        }
    }
}
