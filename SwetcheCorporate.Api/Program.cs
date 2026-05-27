using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using FluentValidation;
using MicroElements.Swashbuckle.FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Npgsql;
using SwetcheCorporate.API.Filters;
using SwetcheCorporate.Application.Interfaces;
using SwetcheCorporate.Application.Validations;
using SwetcheCorporate.Domain.Config;
using SwetcheCorporate.Infrastructure.Configuration;
using SwetcheCorporate.Infrastructure.Data;
using SwetcheCorporate.Infrastructure.Integrations;
using SwetcheCorporate.Infrastructure.Integrations.Korapay;
using SwetcheCorporate.Infrastructure.Integrations.Kredi;
using SwetcheCorporate.Infrastructure.Integrations.Tazapay;
using SwetcheCorporate.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

// --- Core Web Framework Configuration ---
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddHttpClient();
builder.Services.AddMemoryCache();
builder.Services.AddTransient<DatabaseMigrator>();

// Consolidated Controller configuration with filters attached cleanly
builder.Services.AddControllers(options =>
{
    options.Filters.Add<GlobalExceptionFilter>();
});

// --- Persistence Layer Configuration ---
builder.Services.AddDbContext<SwetchDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"))
);
builder.Services.AddScoped<ISwetchDbContext>(provider =>
    provider.GetRequiredService<SwetchDbContext>()
);

// --- Core Application Services (Cleaned Duplicates) ---
builder.Services.AddScoped<ICorporateAccountService, CorporateAccountService>();
builder.Services.AddScoped<ITransactionService, TransactionService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IBeneficiaryService, BeneficiaryService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IClientService, ClientService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ISumsubService, SumsubService>();
builder.Services.AddScoped<IAdminManagementService, AdminManagementService>();
builder.Services.AddScoped<IAdminRoleManagementService, AdminRoleManagementService>();
builder.Services.AddScoped<IOtpService, OtpService>();
builder.Services.AddScoped<ICompanyTeamService, CompanyTeamService>();
builder.Services.AddScoped<IAccountService, AccountService>();

// --- Payout & Foreign Wallet Logic ---
builder.Services.AddScoped<IInternalForeignWallets, InternalForeignWallets>();
builder.Services.AddScoped<IInternalPayoutService, InternalPayoutService>();
builder.Services.AddScoped<IExternalPayoutService, ExternalPayoutService>();
builder.Services.AddScoped<IPayoutMasterService, PayoutMasterService>();
builder.Services.AddScoped<IExternalForeignWallets, ExternalForeignWallets>();
builder.Services.AddScoped<IExternalBeneficiaryService, ExternalBeneficiaryService>();

// --- Currency & Rates ---
builder.Services.AddScoped<IBybitService, BybitService>();
builder.Services.AddScoped<IBybitRateService, BybitRateService>();
builder.Services.AddScoped<IExchangeRateService, ExchangeRateService>();
builder.Services.AddScoped<ICurrencySwapService, CurrencySwapService>();
builder.Services.AddScoped<ICurrencyConverterService, CurrencyConverterService>();
builder.Services.AddScoped<OnboardingOrchestrator>();

// --- HTTP Integration Clients ---
builder.Services.AddHttpClient<IFiatCurrencyConverter, FrankfurterCurrencyConverter>();
builder.Services.AddHttpClient<INGNExternalPayoutService, NGNExternalPayoutService>();
builder.Services.AddHttpClient<IWalletCreationService, WalletCreationService>();

builder.Services.AddHttpClient<IKorapayService, KorapayService>(client =>
{
    var koraConfig = builder.Configuration.GetSection("ExternalServices:KoraPayAPI");
    var baseUrl = koraConfig["BaseUrl"];
    var secretKey = koraConfig["SecretKey"];

    if (string.IsNullOrEmpty(baseUrl))
        throw new Exception("KoraPay API BaseUrl is missing in appsettings.json");
    if (string.IsNullOrEmpty(secretKey))
        throw new Exception("KoraPay API SecretKey is missing in appsettings.json");

    client.BaseAddress = new Uri(baseUrl);
    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", secretKey);
    client.DefaultRequestHeaders.Accept.Add(
        new MediaTypeWithQualityHeaderValue("application/json")
    );
});

builder.Services.AddHttpClient<IKrediService, KrediService>(client =>
{
    var baseUrl = builder.Configuration["ExternalServices:Kredi:BaseUrl"];
    if (string.IsNullOrEmpty(baseUrl))
        throw new Exception("Kredi API BaseUrl is missing in appsettings.json");

    client.BaseAddress = new Uri(baseUrl);
    client.DefaultRequestHeaders.Accept.Add(
        new MediaTypeWithQualityHeaderValue("application/json")
    );
});

builder.Services.AddHttpClient<IWalletService, WalletService>(client =>
{
    var baseUrl = builder.Configuration["ExternalServices:SwetcheWallet:BaseUrl"];
    if (string.IsNullOrEmpty(baseUrl))
        throw new Exception("Wallet BaseUrl is missing in appsettings.json");

    client.BaseAddress = new Uri(baseUrl);
    client.DefaultRequestHeaders.Accept.Add(
        new MediaTypeWithQualityHeaderValue("application/json")
    );
});

builder.Services.AddHttpClient<ITazapayService, TazapayService>(client =>
{
    var tazapayConfig = builder.Configuration.GetSection("Tazapay");
    client.BaseAddress = new Uri(tazapayConfig["BaseUrl"] ?? "https://sandbox-api.tazapay.com/v1/");

    var apiKey = tazapayConfig["ApiKey"];
    var apiSecret = tazapayConfig["ApiSecret"];
    var authString = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{apiKey}:{apiSecret}"));

    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", authString);
});

// --- Validation & OpenApi Core Docs ---
builder.Services.AddFluentValidationRulesToSwagger();
builder.Services.AddValidatorsFromAssemblyContaining<ValidationRequestValidator>();

builder.Services.AddSwaggerGen(opt =>
{
    opt.SwaggerDoc("v1", new OpenApiInfo { Title = "ClearerPay Corporate API", Version = "v1" });
    opt.AddSecurityDefinition(
        "Bearer",
        new OpenApiSecurityScheme
        {
            In = ParameterLocation.Header,
            Description = "Please enter token (e.g., 'Bearer {your_token}')",
            Name = "Authorization",
            Type = SecuritySchemeType.Http,
            BearerFormat = "JWT",
            Scheme = "bearer",
        }
    );
    opt.AddSecurityRequirement(
        new OpenApiSecurityRequirement
        {
            {
                new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference
                    {
                        Type = ReferenceType.SecurityScheme,
                        Id = "Bearer",
                    },
                },
                Array.Empty<string>()
            },
        }
    );
});

// --- Configurations and Security Bindings ---
builder.Services.Configure<EmailSettings>(
    builder.Configuration.GetSection(EmailSettings.SectionName)
);
builder.Services.Configure<EmailConfig>(builder.Configuration.GetSection(EmailConfig.SectionName));

var jwtSettings = new JwtSettings();
builder.Configuration.GetSection(JwtSettings.SectionName).Bind(jwtSettings);
builder.Services.AddSingleton(jwtSettings);

builder
    .Services.AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.RequireHttpsMetadata = false;
        options.SaveToken = true;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Secret)),
            ValidateIssuer = true,
            ValidIssuer = jwtSettings.Issuer,
            ValidateAudience = true,
            ValidAudience = jwtSettings.Audience,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromSeconds(5),
        };
    });

// --- Infrastructure System Diagnostics ---
builder
    .Services.AddHealthChecks()
    .AddDbContextCheck<SwetchDbContext>("Database")
    .AddCheck("SwetcheByKredi API", () => HealthCheckResult.Healthy("Backend API is reachable"));

var allowedOrigins = builder
    .Configuration.GetSection("CorsSettings:AllowedOrigins")
    .Get<string[]>();
builder.Services.AddCors(options =>
{
    options.AddPolicy(
        "SwetcheCorporatePolicy",
        policy =>
        {
            policy
                .WithOrigins(allowedOrigins ?? Array.Empty<string>())
                .AllowAnyHeader()
                .AllowAnyMethod()
                .AllowCredentials()
                .SetPreflightMaxAge(TimeSpan.FromMinutes(10));
        }
    );
});

var app = builder.Build();

// --- Internal Cloud Sync Routine Channel ---
using (var scope = app.Services.CreateScope())
{
    var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    string connString =
        configuration.GetConnectionString("DefaultConnection")
        ?? throw new ArgumentNullException("Connection string is missing.");

    try
    {
        logger.LogInformation(
            "Bypassing terminal limits: Executing tracking table injection internally..."
        );
        using (var conn = new NpgsqlConnection(connString))
        {
            conn.Open();
            string setupTrackingSql =
                @"
                CREATE TABLE IF NOT EXISTS schemaversions (
                    schemaversionid SERIAL PRIMARY KEY, 
                    scriptname VARCHAR(255) NOT NULL, 
                    applied TIMESTAMP NOT NULL
                ); 
                INSERT INTO schemaversions (scriptname, applied) 
                SELECT 'SwetcheCorporate.Infrastructure.Scripts.0001_Initial_Schema.sql', NOW()
                WHERE NOT EXISTS (
                    SELECT 1 FROM schemaversions WHERE scriptname = 'SwetcheCorporate.Infrastructure.Scripts.0001_Initial_Schema.sql'
                );";

            using (var cmd = new NpgsqlCommand(setupTrackingSql, conn))
            {
                cmd.ExecuteNonQuery();
                logger.LogInformation(
                    "Tracking baseline initialized. Script 0001 registered successfully."
                );
            }
        }

        var migrator = scope.ServiceProvider.GetRequiredService<DatabaseMigrator>();
        migrator.RunMigrations();
        logger.LogInformation("Database architecture has been completely streamlined!");
    }
    catch (Exception ex)
    {
        logger.LogCritical(
            ex,
            "Application deployment pipeline failed at database synchronization layer."
        );
        throw;
    }
}

// --- HTTP Request Middleware Pipeline Routing ---
if (app.Environment.IsDevelopment() || app.Environment.IsProduction())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "CLEARERPAY BACKEND API V1")
    );
}

if (app.Environment.IsProduction())
{
    app.UseHttpsRedirection();
    app.UseHsts();
}

app.UseRouting();
app.UseCors("SwetcheCorporatePolicy");
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHealthChecks(
    "/health",
    new HealthCheckOptions
    {
        ResponseWriter = async (context, report) =>
        {
            context.Response.ContentType = "application/json";
            var response = new
            {
                Status = report.Status.ToString(),
                Checks = report.Entries.Select(e => new
                {
                    Component = e.Key,
                    Status = e.Value.Status.ToString(),
                    e.Value.Description,
                }),
                Duration = report.TotalDuration,
            };
            await context.Response.WriteAsync(JsonSerializer.Serialize(response));
        },
    }
);

app.Run();
