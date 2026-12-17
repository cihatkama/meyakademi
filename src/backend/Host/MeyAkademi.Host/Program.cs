using MeyAkademi.BuildingBlocks;
using MeyAkademi.BuildingBlocks.Modules;
using MeyAkademi.Host;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

// Sırlar: Docker secrets (dosya adı = anahtar, "__" bölüm ayracı).
builder.Configuration.AddKeyPerFile("/run/secrets", optional: true);

builder.WebHost.ConfigureKestrel(options => options.AddServerHeader = false);

// Oturum bileti ve giriş Identity modülünde eklenir; burada yalnız güvenli varsayılanlar vardır.
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "__Host-mey-session";
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.Cookie.SameSite = SameSiteMode.Strict;
        options.Events.OnRedirectToLogin = context =>
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return Task.CompletedTask;
        };
        options.Events.OnRedirectToAccessDenied = context =>
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            return Task.CompletedTask;
        };
    });

builder.Services.AddBuildingBlocks();
builder.Services.AddOpenApi();
builder.Services.AddModules(builder.Configuration, ModuleCatalog.All);

var app = builder.Build();

app.UseExceptionHandler();

app.Use((context, next) =>
{
    // OnStarting: istisna işleyici başlıkları temizlese de eklenir.
    context.Response.OnStarting(() =>
    {
        var headers = context.Response.Headers;
        headers.ContentSecurityPolicy =
            "default-src 'self'; script-src 'self'; object-src 'none'; base-uri 'none'; frame-ancestors 'none'";
        headers.XContentTypeOptions = "nosniff";
        headers["Referrer-Policy"] = "no-referrer";
        if (context.Request.Path.StartsWithSegments("/api", StringComparison.OrdinalIgnoreCase))
            headers.CacheControl = "no-store";
        return Task.CompletedTask;
    });
    return next(context);
});

app.UseStatusCodePages();
app.UseSpa();
app.UseAuthentication();
app.UseAuthorization();

app.MapHealthEndpoints();

if (app.Environment.IsDevelopment() || app.Environment.IsEnvironment("Testing"))
    app.MapOpenApi().AllowAnonymous();

app.MapModules();

await app.RunAsync();
