using fourfit.Domain.Entities.Account;
using fourfit.Core.LegacyCompatibility;
using fourfit.infra.DependencyInjection;
using fourfit.Infra.Data.Contexto;
using fourfit.Middleware;
using fourfit.WebApi.Academia.Identity;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Security.Claims;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

var envName = builder.Environment.EnvironmentName;
var configuredServerUrls = builder.Configuration["urls"];

builder.Configuration.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
    .AddJsonFile($"appsettings.{envName}.json", optional: true, reloadOnChange: true)
    .AddEnvironmentVariables()
    .AddCommandLine(args);

builder.Logging.ClearProviders();
builder.Logging.AddConfiguration(builder.Configuration.GetSection("Logging"));
builder.Logging.AddConsole();
builder.Logging.AddDebug();

string connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
var defaultAllowedOrigins = new[]
{
    "http://localhost:3000",
    "http://localhost:3001",
    "http://localhost:3005",
    "http://localhost:8080",
    "http://localhost:8081",
    "http://127.0.0.1:3000",
    "http://127.0.0.1:3001",
    "http://127.0.0.1:3005",
    "http://127.0.0.1:8080",
    "http://127.0.0.1:8081",
    "http://192.168.0.1:3000"
};
var configuredAllowedOrigins = builder.Configuration
    .GetSection("Cors:AllowedOrigins")
    .Get<string[]>() ?? Array.Empty<string>();
var allowedOrigins = defaultAllowedOrigins
    .Concat(configuredAllowedOrigins)
    .Where(origin => !string.IsNullOrWhiteSpace(origin))
    .Select(origin => origin.Trim().TrimEnd('/'))
    .Distinct(StringComparer.OrdinalIgnoreCase)
    .ToArray();
var configuredValidAudiences = builder.Configuration
    .GetSection("Jwt:ValidAudiences")
    .Get<string[]>() ?? Array.Empty<string>();
var validAudiences = configuredValidAudiences
    .Append(builder.Configuration["Jwt:Audience"] ?? string.Empty)
    .Where(audience => !string.IsNullOrWhiteSpace(audience))
    .Select(audience => audience.Trim())
    .Distinct(StringComparer.OrdinalIgnoreCase)
    .ToArray();
var jwtClockSkewMinutes = builder.Configuration.GetValue<int?>("Jwt:ClockSkewMinutes") ?? 2;
var jwtClockSkew = TimeSpan.FromMinutes(Math.Clamp(jwtClockSkewMinutes, 0, 10));

builder.Services.AddCors(options =>
{
    options.AddPolicy("DevelopmentCorsPolicy", policy =>
    {
        policy.WithOrigins(allowedOrigins)
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

if (string.IsNullOrEmpty(connectionString))
{
    throw new InvalidOperationException("A string de conexao 'DefaultConnection' nao foi encontrada.");
}

builder.Services.AddDbContext<DataContexto>(options =>
{
    options.UseSqlServer(connectionString, sqlOptions =>
    {
        sqlOptions.MigrationsAssembly(typeof(DataContexto).Assembly.FullName);
        sqlOptions.EnableRetryOnFailure();
    });
});

builder.Services.AddIdentity<Usuarios, IdentityRole>(options =>
{
    options.SignIn.RequireConfirmedAccount = true;
    options.Lockout.AllowedForNewUsers = true;
    options.Password.RequireDigit = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 6;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    options.Lockout.MaxFailedAccessAttempts = 3;
    options.Lockout.AllowedForNewUsers = true;
})
.AddEntityFrameworkStores<DataContexto>()
.AddUserManager<UserManager<Usuarios>>()
.AddRoleManager<RoleManager<IdentityRole>>()
.AddDefaultTokenProviders();

builder.Services.AddAuthentication(x =>
{
    x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    x.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(x =>
{
    x.RequireHttpsMetadata = false;
    x.SaveToken = true;
    x.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = validAudiences.FirstOrDefault(),
        ValidAudiences = validAudiences,
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"])),
        NameClaimType = ClaimTypes.NameIdentifier,
        RoleClaimType = ClaimTypes.Role,
        ClockSkew = jwtClockSkew
    };

    x.Events = new JwtBearerEvents
    {
        OnMessageReceived = context =>
        {
            var authHeader = context.Request.Headers["Authorization"].FirstOrDefault();
            if (!string.IsNullOrEmpty(authHeader) && authHeader.StartsWith("Bearer "))
            {
                context.Token = authHeader.Substring("Bearer ".Length).Trim();
                return Task.CompletedTask;
            }

            if (context.Request.Cookies.ContainsKey("authToken"))
            {
                context.Token = context.Request.Cookies["authToken"];
            }

            return Task.CompletedTask;
        },
        OnAuthenticationFailed = context =>
        {
            Console.WriteLine("JWT INVALIDO: " + context.Exception.Message);
            return Task.CompletedTask;
        },
        OnChallenge = context =>
        {
            Console.WriteLine("JWT CHALLENGE");
            return Task.CompletedTask;
        },
        OnForbidden = context =>
        {
            Console.WriteLine("JWT FORBIDDEN");
            return Task.CompletedTask;
        }
    };
});

builder.Services.AddSwaggerGen(c =>
{
    try
    {
        c.SwaggerDoc("v1", new OpenApiInfo
        {
            Title = "Four fit gestao de academia",
            Description = "Api responsavel por gerenciamento de autenticacao e regras de negocio",
            Contact = new OpenApiContact
            {
                Name = "Four fit Sistema de Gestao",
                Email = "felipemercadopago@gmail.com"
            },
            Version = "v1"
        });

        var securityScheme = new OpenApiSecurityScheme
        {
            Name = "Authorization",
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            In = ParameterLocation.Header,
            Description = "Insira o token JWT no campo de texto: Bearer {token}"
        };

        var securityRequirement = new OpenApiSecurityRequirement
        {
            { securityScheme, new[] { "Bearer" } }
        };

        c.AddSecurityDefinition("Bearer", securityScheme);
        c.AddSecurityRequirement(securityRequirement);
    }
    catch (Exception ex)
    {
        Console.WriteLine("Erro ao configurar Swagger: " + ex.Message);
    }
});

builder.Services.ConfigureApplicationCookie(opt =>
{
    opt.Events.OnRedirectToLogin = context =>
    {
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        return Task.CompletedTask;
    };
    opt.Events.OnRedirectToAccessDenied = context =>
    {
        context.Response.StatusCode = StatusCodes.Status403Forbidden;
        return Task.CompletedTask;
    };
});

builder.Services.AddProjectDependencies();
builder.Services.Configure<LegacyCompatibilityOptions>(
    builder.Configuration.GetSection(LegacyCompatibilityOptions.SectionName));
builder.Services.AddAutoMapper(typeof(Program));
builder.Services.AddHttpContextAccessor();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddExceptionHandler<GlobalExceptionMiddleware>();
builder.Services.AddProblemDetails();

var app = builder.Build();

if (app.Environment.IsDevelopment() && string.IsNullOrWhiteSpace(configuredServerUrls))
{
    app.Urls.Clear();
    app.Urls.Add("http://0.0.0.0:5000");
}

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<DataContexto>();
    await EnsureMigrationBaselineAsync(dbContext);
}

await RolesSeed.SeedAsync(app.Services);

if (app.Environment.IsDevelopment() || app.Environment.IsProduction())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("swagger/v1/swagger.json", "For Fit API V1");
        c.RoutePrefix = string.Empty;
    });
}

if (app.Environment.IsProduction())
{
    app.UseDeveloperExceptionPage();
}

app.UseExceptionHandler();
app.UseCors("DevelopmentCorsPolicy");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();

static async Task EnsureMigrationBaselineAsync(DataContexto dbContext)
{
    const string initialMigrationId = "20260509173247_firstcommit";
    const string initialMigrationProductVersion = "8.0.8";

    await dbContext.Database.ExecuteSqlRawAsync($"""
        IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
        BEGIN
            CREATE TABLE [__EFMigrationsHistory] (
                [MigrationId] nvarchar(150) NOT NULL,
                [ProductVersion] nvarchar(32) NOT NULL,
                CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
            );
        END;

        IF OBJECT_ID(N'[AspNetRoles]') IS NOT NULL
            AND OBJECT_ID(N'[AspNetUsers]') IS NOT NULL
            AND NOT EXISTS (
                SELECT 1
                FROM [__EFMigrationsHistory]
                WHERE [MigrationId] = N'{initialMigrationId}')
        BEGIN
            INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
            VALUES (N'{initialMigrationId}', N'{initialMigrationProductVersion}');
        END;
        """);

    await dbContext.Database.MigrateAsync();
}
