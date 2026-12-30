using LampOfWisdom.Backend.Extensions;
using LampOfWisdom.Backend.Data;
using LampOfWisdom.Backend.Middleware;
using LampOfWisdom.Backend.Models;
using LampOfWisdom.Backend.Options;
using LampOfWisdom.Backend.Services;
using LampOfWisdom.Backend.Tests;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Extensions.Options;
using System.Security.Claims;
using System.Text;
using System.Threading.RateLimiting;

if (args.Contains("--test-tutor-applications"))
{
    TutorApplicationWorkflowTests.RunAllTests();
    return;
}

if (args.Contains("--test-curriculum-catalogue"))
{
    CurriculumCatalogueTests.RunAllTests();
    return;
}

if (args.Contains("--test-career-guidance"))
{
    CareerGuidanceTests.RunAllTests();
    return;
}

if (args.Contains("--test-curriculum-map-governance"))
{
    await CurriculumMapGovernanceTests.RunAllTestsAsync();
    return;
}

if (args.Contains("--test-assessment-workflow"))
{
    await AssessmentWorkflowTests.RunAllTestsAsync();
    return;
}

if (args.Contains("--test-platform-nervous-system"))
{
    PlatformNervousSystemBrokerTests.RunAllTests();
    return;
}

if (args.Contains("--test-email"))
{
    EmailDeliveryTests.RunAllTests();
    return;
}

if (args.Contains("--test-school-admin-enrollment"))
{
    await SchoolAdminEnrollmentTests.RunAllTestsAsync();
    return;
}

if (args.Contains("--test-learner-dashboard-availability"))
{
    LearnerDashboardAvailabilityTests.RunAllTests();
    return;
}

if (args.Contains("--test-academic-unavailable-workflows"))
{
    AcademicUnavailableWorkflowTests.RunAllTests();
    return;
}

if (args.Contains("--test-api-exceptions"))
{
    await ApiExceptionHandlingTests.RunAllTestsAsync();
    return;
}

if (args.Contains("--test-classroom-workflow"))
{
    ClassroomWorkflowTests.RunAllTests();
    return;
}

if (args.Contains("--test-classroom-lesson-workflow"))
{
    await ClassroomLessonWorkflowTests.RunAllTestsAsync();
    return;
}

if (args.Contains("--test-classroom-postgres"))
{
    await ClassroomPostgresIntegrationTests.RunAllTestsAsync();
    return;
}

if (args.Contains("--test-platform-owner-authorization"))
{
    PlatformOwnerAuthorizationTests.RunAllTests();
    return;
}

if (args.Contains("--test-npgsql-compatibility"))
{
    NpgsqlCompatibilityTests.RunAllTests();
    return;
}

if (args.Contains("--test-database-connection-strings"))
{
    DatabaseConnectionStringTests.RunAllTests();
    return;
}

if (args.Contains("--test-hosted-service-lifecycle"))
{
    await HostedServiceLifecycleTests.RunAllTestsAsync();
    return;
}

if (args.Contains("--test-enterprise-overview"))
{
    await EnterpriseOverviewTests.RunAllTestsAsync();
    return;
}

if (args.Contains("--test-super-admin-library"))
{
    await SuperAdminLibraryControllerTests.RunAllTestsAsync();
    return;
}

if (args.Contains("--test-parent-link-availability"))
{
    await ParentLinkAvailabilityTests.RunAllTestsAsync();
    return;
}

if (args.Contains("--test-livekit"))
{
    LiveKitIntegrationTests.RunAllTests();
    return;
}

if (args.Contains("--test"))
{
    TutorApplicationWorkflowTests.RunAllTests();
    Console.WriteLine();
    CurriculumCatalogueTests.RunAllTests();
    Console.WriteLine();
    CareerGuidanceTests.RunAllTests();
    Console.WriteLine();
    PlatformNervousSystemBrokerTests.RunAllTests();
    Console.WriteLine();
    EmailDeliveryTests.RunAllTests();
    Console.WriteLine();
    await SchoolAdminEnrollmentTests.RunAllTestsAsync();
    Console.WriteLine();
    await ApiExceptionHandlingTests.RunAllTestsAsync();
    Console.WriteLine();
    NpgsqlCompatibilityTests.RunAllTests();
    Console.WriteLine();
    DatabaseConnectionStringTests.RunAllTests();
    Console.WriteLine();
    await HostedServiceLifecycleTests.RunAllTestsAsync();
    Console.WriteLine();
    ClassroomWorkflowTests.RunAllTests();
    Console.WriteLine();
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
var isDevelopment = builder.Environment.IsDevelopment();
var databaseUrl = builder.Configuration["DATABASE_URL"] ?? builder.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrWhiteSpace(databaseUrl))
{
    throw new InvalidOperationException("DATABASE_URL or ConnectionStrings__DefaultConnection must be configured before the backend can start.");
}
var connectionString = DatabaseConnectionString.FromEnvironment(databaseUrl);
var emailOptions = EmailOptions.FromConfiguration(builder.Configuration);
var emailPayloadProtectionOptions = EmailPayloadProtectionOptions.FromConfiguration(builder.Configuration);
if (!emailPayloadProtectionOptions.HasValidEncryptionKey)
{
    throw new InvalidOperationException(
        $"{EmailPayloadProtectionOptions.EncryptionKeyVariable} must contain at least " +
        $"{EmailPayloadProtectionOptions.MinimumEncryptionKeyBytes} UTF-8 bytes before the backend can start.");
}

var jwtOptions = new JwtAuthOptions
{
    SigningKey = builder.Configuration[JwtAuthOptions.SigningKeyVariable] ?? string.Empty,
    Issuer = builder.Configuration["JWT_ISSUER"] ?? "lamp-of-wisdom",
    Audience = builder.Configuration["JWT_AUDIENCE"] ?? "lamp-of-wisdom-web",
    AccessTokenMinutes = int.TryParse(builder.Configuration["JWT_ACCESS_TOKEN_MINUTES"], out var accessMinutes) ? accessMinutes : 10,
    RefreshTokenDays = int.TryParse(builder.Configuration["JWT_REFRESH_TOKEN_DAYS"], out var refreshDays) ? refreshDays : 30
};
if (Encoding.UTF8.GetByteCount(jwtOptions.SigningKey) < JwtAuthOptions.MinimumSigningKeyBytes)
{
    if (!isDevelopment)
    {
        throw new InvalidOperationException($"{JwtAuthOptions.SigningKeyVariable} must contain at least 32 bytes before the backend can serve production traffic.");
    }

    jwtOptions.SigningKey = Convert.ToBase64String(System.Security.Cryptography.RandomNumberGenerator.GetBytes(48));
}
if (jwtOptions.AccessTokenMinutes is < 1 or > 60 || jwtOptions.RefreshTokenDays is < 1 or > 90)
{
    throw new InvalidOperationException("JWT_ACCESS_TOKEN_MINUTES must be 1-60 and JWT_REFRESH_TOKEN_DAYS must be 1-90.");
}

// Configure Kestrel port for Railway (Railway injects PORT env var)
var port = Environment.GetEnvironmentVariable("PORT") ?? "8080";
builder.WebHost.UseUrls($"http://*:{port}");

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy("authentication", context =>
        RateLimitPartition.GetFixedWindowLimiter(
            context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 20,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0,
                AutoReplenishment = true
            }));
});
builder.Services.AddSingleton(jwtOptions);
builder.Services.AddSingleton(emailOptions);
builder.Services.AddSingleton<IOptions<EmailOptions>>(Options.Create(emailOptions));
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IRoleAssignmentService, RoleAssignmentService>();
builder.Services.AddScoped<ISecurityAuditService, SecurityAuditService>();
builder.Services.AddScoped<ICurriculumCatalogueService, CurriculumCatalogueService>();
builder.Services.AddScoped<ICurriculumMapGovernanceService, CurriculumMapGovernanceService>();
builder.Services.AddScoped<IAssessmentWorkflowService, AssessmentWorkflowService>();
builder.Services.AddScoped<ILibraryRentalService, LibraryRentalService>();
builder.Services.Configure<PlatformEventDispatcherOptions>(
    builder.Configuration.GetSection("PlatformEvents"));
builder.Services.AddDbContext<LampDbContext>(options =>
{
    options.UseNpgsql(connectionString, npgsqlOptions =>
    {
        npgsqlOptions.EnableRetryOnFailure(3, TimeSpan.FromSeconds(5), null);
        npgsqlOptions.CommandTimeout(30);
    });
});
builder.Services
    .AddIdentityCore<LampUser>(options =>
    {
        options.User.RequireUniqueEmail = true;
        options.Password.RequiredLength = 12;
        options.Password.RequireDigit = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireNonAlphanumeric = true;
        options.Lockout.MaxFailedAccessAttempts = 5;
        options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
        options.SignIn.RequireConfirmedEmail = false;
    })
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<LampDbContext>()
    .AddSignInManager()
    .AddDefaultTokenProviders();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtOptions.Issuer,
            ValidateAudience = true,
            ValidAudience = jwtOptions.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.SigningKey)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromSeconds(30),
            NameClaimType = ClaimTypes.Name,
            RoleClaimType = "role"
        };
    });
builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
    options.AddPolicy("PlatformOwner", policy =>
    {
        policy.RequireRole(PlatformRoleCodes.PlatformOwner);
        policy.RequireAssertion(context =>
            PlatformOwnerMfaAuthorization.IsVerifiedWithinWindow(context.User, DateTimeOffset.UtcNow));
    });
    options.AddPolicy("LibraryBookSubmitter", policy =>
    {
        policy.RequireRole(
            PlatformRoleCodes.Teacher,
            PlatformRoleCodes.SchoolAdministrator,
            PlatformRoleCodes.PlatformOwner);
        policy.RequireAssertion(context =>
            (!context.User.IsInRole(PlatformRoleCodes.SchoolAdministrator) &&
             !context.User.IsInRole(PlatformRoleCodes.PlatformOwner)) ||
            PlatformOwnerMfaAuthorization.IsVerifiedWithinWindow(context.User, DateTimeOffset.UtcNow));
    });
    options.AddPolicy("SchoolGovernance", policy =>
    {
        policy.RequireRole(
            PlatformRoleCodes.PlatformOwner,
            PlatformRoleCodes.Principal,
            PlatformRoleCodes.SchoolAdministrator);
        policy.RequireAssertion(context =>
            PlatformOwnerMfaAuthorization.IsVerifiedWithinWindow(context.User, DateTimeOffset.UtcNow));
    });
});
builder.Services.AddScoped<IAccessTokenService, AccessTokenService>();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.OpenApiInfo
    {
        Title = "Lamp of Wisdom™ Authoritative Backend API",
        Version = "v1",
        Description = "ASP.NET Core 10 Authoritative Backend API with PayFast, LiveKit SFU Media & OpenAI AI Consolidation."
    });
});

// Configure CORS Policy for official custom domains and web workspaces
builder.Services.AddCors(options =>
{
    var allowedOrigins = new List<string>
    {
        "https://www.lampofwisdom.com",
        "https://lampofwisdom.com",
        "https://lamp-wisdom-frontend-staging.up.railway.app"
    };
    if (isDevelopment)
    {
        allowedOrigins.AddRange(new[] { "http://localhost:5173", "http://localhost:8080", "http://127.0.0.1:5173" });
    }

    options.AddPolicy("AllowStagingFrontend", policy =>
    {
        policy.WithOrigins(allowedOrigins.ToArray())
        .SetIsOriginAllowedToAllowWildcardSubdomains()
        .AllowAnyHeader()
        .AllowAnyMethod()
        .AllowCredentials();
    });
});

// Register PayFast Services with Strongly Typed Configuration & Startup Validation
builder.Services.AddPayFastServices(builder.Configuration);

// Register LiveKit Services with Strongly Typed Configuration & Options Validation
builder.Services.AddLiveKitServices(builder.Configuration);

// Register Consolidated AI Services & Cost Governance with Options Validation
builder.Services.AddAiServices(builder.Configuration);

// Register Global Academic Intelligence Service
builder.Services.AddSingleton<IAcademicIntelligenceService, AcademicIntelligenceService>();

// Register Platform Nervous System Communication Broker
builder.Services.AddScoped<IPlatformNervousSystemBroker, PlatformNervousSystemBroker>();
builder.Services.AddSingleton(emailPayloadProtectionOptions);
builder.Services.AddSingleton<IEmailPayloadProtection, EmailPayloadProtection>();
builder.Services.AddSingleton<IEmailTemplateRenderer, EmailTemplateRenderer>();
builder.Services.AddSingleton<IEmailTransport, MailKitEmailTransport>();
builder.Services.AddSingleton<EmailWorkerState>();
builder.Services.AddScoped<IEmailOutbox, EmailOutboxService>();
builder.Services.AddScoped<EmailOutboxDeliveryProcessor>();
builder.Services.AddHostedService<EmailOutboxDispatcher>();
builder.Services.AddHostedService<PlatformEventDispatcher>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    if (builder.Configuration.GetValue<bool>("APPLY_DATABASE_MIGRATIONS"))
    {
        throw new InvalidOperationException(
            "Startup database migrations are not supported. Apply reviewed migrations through the approved deployment process.");
    }

    app.Logger.LogInformation(
        "Startup database migrations are disabled. Apply reviewed migrations through the approved deployment process.");

    var bootstrapEmail = builder.Configuration["BOOTSTRAP_OWNER_EMAIL"];
    var bootstrapPassword = builder.Configuration["BOOTSTRAP_OWNER_PASSWORD"];
    if (!string.IsNullOrWhiteSpace(bootstrapEmail) || !string.IsNullOrWhiteSpace(bootstrapPassword))
    {
        if (string.IsNullOrWhiteSpace(bootstrapEmail) || string.IsNullOrWhiteSpace(bootstrapPassword))
        {
            throw new InvalidOperationException("Set both BOOTSTRAP_OWNER_EMAIL and BOOTSTRAP_OWNER_PASSWORD to provision the initial owner.");
        }

        var users = scope.ServiceProvider.GetRequiredService<UserManager<LampUser>>();
        var owner = await users.FindByEmailAsync(bootstrapEmail);
        if (owner is null)
        {
            owner = new LampUser
            {
                UserName = bootstrapEmail.Trim(),
                Email = bootstrapEmail.Trim(),
                EmailConfirmed = true,
                DisplayName = "Platform Owner",
                PlatformRole = "owner",
                AccountStatus = IdentityStatusCodes.Active
            };
            var result = await users.CreateAsync(owner, bootstrapPassword);
            if (!result.Succeeded)
            {
                throw new InvalidOperationException($"Initial owner provisioning failed: {string.Join("; ", result.Errors.Select(error => error.Description))}");
            }
        }
        if (owner.PlatformRole != "owner")
        {
            owner.PlatformRole = "owner";
            var result = await users.UpdateAsync(owner);
            if (!result.Succeeded)
            {
                throw new InvalidOperationException($"Initial owner role update failed: {string.Join("; ", result.Errors.Select(error => error.Description))}");
            }
        }

        var db = scope.ServiceProvider.GetRequiredService<LampDbContext>();
        var platformOwnerRoleId = IdentityCatalog.RoleIdFor(PlatformRoleCodes.PlatformOwner);
        if (!await db.UserRoleAssignments.AnyAsync(assignment =>
                assignment.UserId == owner.Id &&
                assignment.RoleId == platformOwnerRoleId &&
                assignment.Status == IdentityStatusCodes.Active))
        {
            db.UserRoleAssignments.Add(new UserRoleAssignmentEntity
            {
                UserId = owner.Id,
                RoleId = platformOwnerRoleId,
                Status = IdentityStatusCodes.Active,
                LegacyRoleCode = "owner",
                EffectiveAtUtc = DateTime.UtcNow
            });
            await db.SaveChangesAsync();
        }
    }
}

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
        logger.LogInformation("Lamp of Wisdom™ — ASP.NET Core 10 Authoritative Backend API Initialized.");
        logger.LogInformation("PayFast Environment: {Environment} | Process URL: {ProcessUrl}", pfSummary.Environment, pfSummary.ProcessUrl);
        logger.LogInformation("PayFast Merchant ID: {MerchantId} | Passphrase: {Passphrase}", pfSummary.MerchantIdRedacted, pfSummary.PassphraseRedacted);
        logger.LogInformation("LiveKit SFU Mode: {Mode} | URL: {Url} | Key: {ApiKey}", lkSummary.IsCloud ? "Cloud" : "Local Docker", lkSummary.Url, lkSummary.ApiKeyRedacted);
        logger.LogInformation("OpenAI API Configured: {IsConfigured} | Default Model: {Model} | Key: {ApiKey}", aiSummary.IsConfigured, aiSummary.DefaultModel, aiSummary.ApiKeyRedacted);
        logger.LogInformation("Commercial Launch Gate Safeguard: payment and payout execution blocked until durable processing and approvals are implemented.");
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
app.UseRouting();
app.UseCors("AllowStagingFrontend");
app.UseMiddleware<ApiExceptionHandlingMiddleware>();
app.UseAuthentication();
app.UseRateLimiter();
app.UseMiddleware<ActiveRoleAssignmentMiddleware>();
app.UseAuthorization();
app.MapControllers();

app.MapGet("/", () => Results.Ok(new
{
    status = "online",
    service = "Lamp of Wisdom™ ASP.NET Core 10 Backend API",
    timestamp = DateTime.UtcNow,
    swagger = "/swagger/index.html"
})).AllowAnonymous();

app.MapGet("/health/live", () => Results.Ok(new
{
    status = "alive",
    timestamp = DateTime.UtcNow
})).AllowAnonymous();

app.MapGet("/health/ready", async (
    LampDbContext db,
    ILogger<Program> logger,
    CancellationToken cancellationToken) =>
{
    try
    {
        var canConnect = await db.Database.CanConnectAsync(cancellationToken);
        if (!canConnect)
        {
            return Results.Json(new
            {
                status = "unready",
                database = "unreachable",
                timestamp = DateTime.UtcNow
            }, statusCode: StatusCodes.Status503ServiceUnavailable);
        }

        var pendingMigrationCount =
            (await db.Database.GetPendingMigrationsAsync(cancellationToken)).Count();

        if (pendingMigrationCount > 0)
        {
            logger.LogError(
                "Database readiness failed because {PendingMigrationCount} migrations are pending.",
                pendingMigrationCount);
            return Results.Json(new
            {
                status = "unready",
                database = "reachable",
                pendingMigrationCount,
                errorCode = "DATABASE_MIGRATIONS_PENDING",
                timestamp = DateTime.UtcNow
            }, statusCode: StatusCodes.Status503ServiceUnavailable);
        }

        return Results.Ok(new
        {
            status = "ready",
            database = "reachable",
            pendingMigrationCount,
            timestamp = DateTime.UtcNow
        });
    }
    catch (Exception exception)
    {
        logger.LogWarning(exception, "Database readiness check failed.");
        return Results.Json(new
        {
            status = "unready",
            database = "unreachable",
            timestamp = DateTime.UtcNow
        }, statusCode: StatusCodes.Status503ServiceUnavailable);
    }
}).AllowAnonymous();

app.Run();
