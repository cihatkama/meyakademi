using Microsoft.Net.Http.Headers;

namespace MeyAkademi.Host;

/// <summary>
/// SPA kabuğunu wwwroot'tan sunar (ADR-009). wwwroot yalnız arayüz derleme çıktısını içerir ve anonim okunur.
/// Uç nokta eklenmez; yetkilendirmenin varsayılan reddi değişmez.
/// </summary>
internal static class SpaExtensions
{
    private const string Index = "/index.html";

    // Sunucuya ait yollar hiçbir zaman index.html'e dönüşmez.
    private static readonly PathString[] ServerPaths = ["/api", "/health", "/openapi"];

    public static WebApplication UseSpa(this WebApplication app)
    {
        // Uzantısız, uç noktası olmayan GET/HEAD istekleri istemci rotasıdır.
        app.Use((context, next) =>
        {
            var request = context.Request;
            if ((HttpMethods.IsGet(request.Method) || HttpMethods.IsHead(request.Method))
                && context.GetEndpoint() is null
                && !Path.HasExtension(request.Path.Value)
                && !ServerPaths.Any(p => request.Path.StartsWithSegments(p, StringComparison.OrdinalIgnoreCase)))
            {
                request.Path = Index;
            }

            return next(context);
        });

        // Var olmayan dosya yetkilendirmeye düşer (anonim için 401).
        app.UseStaticFiles(new StaticFileOptions
        {
            // Eski index.html, silinmiş varlık adlarını istemesin.
            OnPrepareResponse = file =>
            {
                if (string.Equals(file.File.Name, "index.html", StringComparison.OrdinalIgnoreCase))
                    file.Context.Response.Headers[HeaderNames.CacheControl] = "no-cache";
            },
        });

        return app;
    }
}
