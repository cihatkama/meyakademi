using System.Net;
using Testcontainers.MsSql;

namespace MeyAkademi.BuildingBlocks.Tests;

public sealed class SqlServerTests
{
    [Fact]
    public async Task Readiness_succeeds_against_real_sql_server()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var sql = new MsSqlBuilder("mcr.microsoft.com/mssql/server:2025-latest").Build();
        await sql.StartAsync(ct);
        await using var app = new TestApp(sql.GetConnectionString());

        var response = await app.CreateClient().GetAsync("/health/ready", ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
