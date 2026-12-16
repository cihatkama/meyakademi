using Microsoft.AspNetCore.Http;

namespace MeyAkademi.BuildingBlocks.Errors;

/// <summary>Kodlu ProblemDetails yanıtları. Başlık, kaynak dosyasından doldurulur.</summary>
public static class Problems
{
    internal const string CodeKey = "code";

    public static IResult NotFound(string code) => Create(StatusCodes.Status404NotFound, code);

    public static IResult Conflict(string code) => Create(StatusCodes.Status409Conflict, code);

    public static IResult Forbidden(string code) => Create(StatusCodes.Status403Forbidden, code);

    public static IResult Validation(string code, IDictionary<string, string[]>? errors = null) =>
        errors is null
            ? Create(StatusCodes.Status400BadRequest, code)
            : TypedResults.ValidationProblem(errors, extensions: Extensions(code));

    private static IResult Create(int status, string code) =>
        TypedResults.Problem(statusCode: status, extensions: Extensions(code));

    private static Dictionary<string, object?> Extensions(string code) => new() { [CodeKey] = code };
}
