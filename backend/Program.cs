using LampOfWisdom.Backend.Extensions;
using LampOfWisdom.Backend.Options;
using LampOfWisdom.Backend.Services;
using LampOfWisdom.Backend.Tests;
using Microsoft.Extensions.Options;

if (args.Contains("--test"))
{
    PayFastIntegrationTests.RunAllTests();
    return;
}

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Lamp of Wisdom™ Authoritative Backend API",
        Version = "v1",
        Description = "ASP.NET Core 8 Authoritative Backend API with PayFast Integration & Commercial Launch Gate Governance."
    });
});

// Register PayFast Services with Strongly Typed Configuration & Startup Validation
builder.Services.AddPayFastServices(builder.Configuration, builder.Environment.IsDevelopment());

var app = builder.Build();

// Execute Startup Configuration Validation
using (var scope = app.Services.CreateScope())
{
    var options = scope.ServiceProvider.GetRequiredService<IOptions<PayFastOptions>>().Value;
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

    var redactedSummary = options.GetRedactedSummary(app.Environment.IsDevelopment());
    logger.LogInformation("===============================================================================");
    logger.LogInformation("Lamp of Wisdom™ — PayFast ASP.NET Core 8 Backend Integration Initialized.");
    logger.LogInformation("Environment: {Environment} | Process URL: {ProcessUrl}", redactedSummary.Environment, redactedSummary.ProcessUrl);
    logger.LogInformation("Merchant ID: {MerchantId} | Merchant Key: {MerchantKey} | Passphrase: {Passphrase}",
        redactedSummary.MerchantIdRedacted, redactedSummary.MerchantKeyRedacted, redactedSummary.PassphraseRedacted);
    logger.LogInformation("Commercial Launch Gate Safeguard: ALL 5 SWITCHES STRICTLY BLOCKED.");
    logger.LogInformation("===============================================================================");
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();
app.MapControllers();

app.Run();
