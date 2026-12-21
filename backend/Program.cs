using LampOfWisdom.Backend.Extensions;
using LampOfWisdom.Backend.Options;
using LampOfWisdom.Backend.Services;
using LampOfWisdom.Backend.Tests;
using Microsoft.Extensions.Options;

if (args.Contains("--test"))
{
    PayFastIntegrationTests.RunAllTests();
    Console.WriteLine();
    LiveKitIntegrationTests.RunAllTests();
    Console.WriteLine();
    AiIntegrationTests.RunAllTests();
    Console.WriteLine();
    AiHardeningTests.RunAllTests();
    Console.WriteLine();
    AiPostgresDistributedTests.RunAllTests();
    Console.WriteLine();
    AiPostgresMultiProcessRunner.RunAllTests();
    Console.WriteLine();
    AiPostgresAuthoritativeTests.RunAllTests();
    return;
}

var builder = WebApplication.CreateBuilder(args);

// Configure Kestrel port for Railway (Railway injects PORT env var)
var port = Environment.GetEnvironmentVariable("PORT") ?? "8080";
builder.WebHost.UseUrls($"http://*:{port}");

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Lamp of Wisdom™ Authoritative Backend API",
        Version = "v1",
        Description = "ASP.NET Core 8 Authoritative Backend API with PayFast, LiveKit SFU Media & OpenAI AI Consolidation."
    });
});

// Configure CORS Policy for official custom domains and web workspaces
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowStagingFrontend", policy =>
    {
        policy.WithOrigins(
            "https://www.lampofwisdom.com",
            "https://lampofwisdom.com",
            "https://lamp-wisdom-frontend-staging.up.railway.app",
            "http://localhost:5173",
            "http://localhost:8080"
        )
        .SetIsOriginAllowedToAllowWildcardSubdomains()
        .AllowAnyHeader()
        .AllowAnyMethod()
        .AllowCredentials();
    });
});

// Register PayFast Services with Strongly Typed Configuration & Startup Validation
builder.Services.AddPayFastServices(builder.Configuration, builder.Environment.IsDevelopment());

// Register LiveKit Services with Strongly Typed Configuration & Options Validation
builder.Services.AddLiveKitServices(builder.Configuration);

// Register Consolidated AI Services & Cost Governance with Options Validation
builder.Services.AddAiServices(builder.Configuration);

// Register Global Academic Intelligence Service
builder.Services.AddSingleton<IAcademicIntelligenceService, AcademicIntelligenceService>();

// Register Platform Nervous System Communication Broker
builder.Services.AddSingleton<IPlatformNervousSystemBroker, PlatformNervousSystemBroker>();

var app = builder.Build();

// Execute Startup Configuration Validation (Resilient to missing env vars)
using (var scope = app.Services.CreateScope())
{
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    try
    {
        var pfOptions = scope.ServiceProvider.GetRequiredService<IOptions<PayFastOptions>>().Value;
        var lkOptions = scope.ServiceProvider.GetRequiredService<IOptions<LiveKitOptions>>().Value;
        var aiOptions = scope.ServiceProvider.GetRequiredService<IOptions<AiOptions>>().Value;

        var pfSummary = pfOptions.GetRedactedSummary(app.Environment.IsDevelopment());
        var lkSummary = lkOptions.GetRedactedSummary();
        var aiSummary = aiOptions.GetRedactedSummary();

        logger.LogInformation("===============================================================================");
        logger.LogInformation("Lamp of Wisdom™ — ASP.NET Core 8 Authoritative Backend API Initialized.");
        logger.LogInformation("PayFast Environment: {Environment} | Process URL: {ProcessUrl}", pfSummary.Environment, pfSummary.ProcessUrl);
        logger.LogInformation("PayFast Merchant ID: {MerchantId} | Passphrase: {Passphrase}", pfSummary.MerchantIdRedacted, pfSummary.PassphraseRedacted);
        logger.LogInformation("LiveKit SFU Mode: {Mode} | URL: {Url} | Key: {ApiKey}", lkSummary.IsCloud ? "Cloud" : "Local Docker", lkSummary.Url, lkSummary.ApiKeyRedacted);
        logger.LogInformation("OpenAI API Configured: {IsConfigured} | Default Model: {Model} | Key: {ApiKey}", aiSummary.IsConfigured, aiSummary.DefaultModel, aiSummary.ApiKeyRedacted);
        logger.LogInformation("Commercial Launch Gate Safeguard: ALL 5 SWITCHES STRICTLY BLOCKED.");
        logger.LogInformation("===============================================================================");
    }
    catch (Exception ex)
    {
        logger.LogWarning(ex, "Startup options validation encountered missing environment variables. Running in resilient startup mode.");
    }
}

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Lamp of Wisdom API v1");
});

app.UseCors("AllowStagingFrontend");
app.UseAuthorization();
app.MapControllers();

app.MapGet("/", () => Results.Ok(new
{
    status = "online",
    service = "Lamp of Wisdom™ ASP.NET Core 8 Backend API",
    timestamp = DateTime.UtcNow,
    swagger = "/swagger/index.html"
}));

app.Run();
