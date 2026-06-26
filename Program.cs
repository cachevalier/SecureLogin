using Microsoft.AspNetCore.HttpOverrides;
using Objectware.SecureLoginService;
using Scalar.AspNetCore;
using SecureLoginDemo.Logging;
using SecureLoginDemo.Models;
using Serilog;
using Serilog.Formatting.Json;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
});

// Configuration Serilog : JSON structuré + enrichers OWASP
builder.Host.UseSerilog((ctx, config) =>
    config
        .ReadFrom.Configuration(ctx.Configuration)  // lit MinimumLevel et Properties depuis appsettings.json
        .Enrich.FromLogContext()
        .Enrich.WithMachineName()                   // -> hostname
        .Enrich.WithClientIp()                      // -> source_ip
        .Enrich.WithRequestHeader("User-Agent")     // -> useragent
        .WriteTo.Console(new JsonFormatter()));

builder.Services.AddHttpContextAccessor();
builder.Services.AddOpenApi();

var app = builder.Build();

app.UseForwardedHeaders();
app.MapOpenApi();
app.MapScalarApiReference();

// Endpoint de démonstration : POST /login
// Simule une authentification avec logging OWASP sur succès et échec
app.MapPost("/login", (LoginRequest request, ILogger<Program> logger) =>
{
    // Simulation : seul "admin" avec le mot de passe "secret" est accepté
    var isValid = request.Username == "admin" && request.Password == "secret";

    if (!isValid)
    {
        // ❌ Log classique — à ne pas faire
        // logger.LogWarning("Échec de connexion pour {Username}", request.Username);

        // ✅ Log conforme OWASP
        logger.LogSecurityEvent(
            eventName: OWASPEvents.Authn.LoginFail(request.Username),
            description: "Échec de connexion pour l'utilisateur {Username}",
            LogLevel.Warning,
            request.Username);

        return Results.Unauthorized();
    }

    logger.LogSecurityEvent(
        eventName: OWASPEvents.Authn.LoginSuccess(request.Username),
        description: "Connexion réussie pour l'utilisateur {Username}",
        LogLevel.Information,
        request.Username);

    return Results.Ok(new { message = "Authentification réussie" });
});

app.Run();
