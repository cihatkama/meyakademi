using System.Diagnostics;
using MeyAkademi.BuildingBlocks.Modules;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace MeyAkademi.BuildingBlocks.Errors;

/// <summary>
/// İstisna iletisi kişisel veri (ör. anahtar değeri) içerebildiği için ne loglanır ne yanıta yazılır (M-06).
/// </summary>
internal sealed partial class ApiExceptionHandler(
    IProblemDetailsService problemDetails, ILogger<ApiExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        // İstisna ara katmanı seçili uç noktayı temizler; özgün uç nokta özellikten okunur.
        var endpoint = httpContext.Features.Get<IExceptionHandlerFeature>()?.Endpoint;
        var module = endpoint?.Metadata.GetMetadata<ModuleMetadata>()?.Name ?? "app";
        var sqlError = (exception as DbUpdateException)?.InnerException is SqlException sql ? sql.Number : (int?)null;
        var (status, code) = Map(exception, sqlError, module);

        var traceId = Activity.Current?.Id ?? httpContext.TraceIdentifier;
        if (status >= StatusCodes.Status500InternalServerError)
            LogFailure(logger, exception.GetType().Name, sqlError, traceId, exception.StackTrace);
        else
            LogRejected(logger, exception.GetType().Name, sqlError, traceId);

        httpContext.Response.StatusCode = status;
        var context = new ProblemDetailsContext { HttpContext = httpContext };
        context.ProblemDetails.Status = status;
        if (code is not null)
            context.ProblemDetails.Extensions[Problems.CodeKey] = code;

        await problemDetails.TryWriteAsync(context);
        return true;
    }

    internal static (int Status, string? Code) Map(Exception exception, int? sqlError, string module) =>
        (exception, sqlError) switch
        {
            (DbUpdateConcurrencyException, _) => (StatusCodes.Status409Conflict, $"{module}.concurrency"),
            (_, 2601 or 2627) => (StatusCodes.Status409Conflict, $"{module}.duplicate"),
            (_, 547) => (StatusCodes.Status400BadRequest, $"{module}.constraint"),
            (BadHttpRequestException bad, _) => (bad.StatusCode, null),
            _ => (StatusCodes.Status500InternalServerError, null),
        };

    [LoggerMessage(Level = LogLevel.Error,
        Message = "İşlenmeyen hata {ExceptionType}, SQL {SqlError}, iz {TraceId}\n{StackTrace}")]
    private static partial void LogFailure(ILogger logger, string exceptionType, int? sqlError, string traceId, string? stackTrace);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Reddedilen istek {ExceptionType}, SQL {SqlError}, iz {TraceId}")]
    private static partial void LogRejected(ILogger logger, string exceptionType, int? sqlError, string traceId);
}
