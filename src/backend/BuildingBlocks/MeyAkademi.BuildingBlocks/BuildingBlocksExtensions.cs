using System.Diagnostics;
using MeyAkademi.BuildingBlocks.Errors;
using MeyAkademi.BuildingBlocks.Health;
using MeyAkademi.BuildingBlocks.Security;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;

namespace MeyAkademi.BuildingBlocks;

public static class BuildingBlocksExtensions
{
    private const string ReadyTag = "ready";

    public static IServiceCollection AddBuildingBlocks(this IServiceCollection services)
    {
        services.AddSingleton(TimeProvider.System);
        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUser, HttpContextCurrentUser>();
        services.AddDefaultDenyAuthorization();

        services.AddSingleton<MessageCatalog>();
        services.AddExceptionHandler<ApiExceptionHandler>();
        services.AddProblemDetails();
        services.AddOptions<ProblemDetailsOptions>()
            .Configure<MessageCatalog>((options, messages) => options.CustomizeProblemDetails = context =>
            {
                var problem = context.ProblemDetails;
                var status = problem.Status ?? context.HttpContext.Response.StatusCode;
                var code = problem.Extensions.TryGetValue(Problems.CodeKey, out var value) ? value as string : null;

                problem.Title = messages.Find(code, status) ?? problem.Title;
                problem.Detail = null;
                problem.Instance = null;
                problem.Extensions["traceId"] = Activity.Current?.Id ?? context.HttpContext.TraceIdentifier;
            });

        services.AddHealthChecks().AddCheck<SqlServerHealthCheck>("sqlserver", tags: [ReadyTag]);
        return services;
    }

    public static IEndpointRouteBuilder MapHealthEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapHealthChecks("/health/live", new HealthCheckOptions { Predicate = _ => false })
            .AllowAnonymous();
        endpoints.MapHealthChecks("/health/ready", new HealthCheckOptions { Predicate = c => c.Tags.Contains(ReadyTag) })
            .AllowAnonymous();
        return endpoints;
    }
}
