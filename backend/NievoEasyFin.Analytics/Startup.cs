using System.Reflection;
using System.Text;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using NievoEasyFin.Application.Configuration;
using NievoEasyFin.Application.Data.Context.Database;
using NievoEasyFin.Application.Extensions;
using NievoEasyFin.Application.Interfaces.Services;
using NievoEasyFin.Application.Models;
using NievoEasyFin.Application.Services.Base;
using NievoEasyFin.Application.Services.Security;

namespace NievoEasyFin.Analytics;

/// <summary>
/// Configures dependency injection, authentication, Swagger documentation, and the HTTP request pipeline
/// for the NievoEasyFin Analytics Web API.
/// </summary>
public class Startup
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Startup"/> class.
    /// </summary>
    /// <param name="configuration">Application configuration root.</param>
    public Startup(IConfiguration configuration)
        : this(configuration, configureGlobalValidatorOptions: true)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Startup"/> class with optional global FluentValidation configuration.
    /// </summary>
    /// <param name="configuration">Application configuration root.</param>
    /// <param name="configureGlobalValidatorOptions">When true, applies global FluentValidation cascade configuration.</param>
    internal Startup(IConfiguration configuration, bool configureGlobalValidatorOptions)
    {
        Configuration = configuration;
        if (configureGlobalValidatorOptions)
        {
            ValidatorOptions.Global.DefaultRuleLevelCascadeMode = CascadeMode.Stop;
        }
        Console.WriteLine("Configurated Startup App");
    }

    /// <summary>
    /// Application configuration properties.
    /// </summary>
    public IConfiguration Configuration { get; }

    /// <summary>
    /// Registers controllers, Swagger, JWT Bearer authentication, CORS policies, and Analytics services.
    /// </summary>
    /// <param name="services">Dependency injection service collection.</param>
    public void ConfigureServices(IServiceCollection services)
    {
        Console.WriteLine("Define the Cors rules as 0.0.0.0");
        services.AddCors(options =>
        {
            options.AddDefaultPolicy(policy =>
            {
                policy.AllowAnyOrigin()
                    .AllowAnyHeader()
                    .AllowAnyMethod();
            });
        });

        Console.WriteLine("Add controllers and endpoints");
        services.AddControllers()
            .ConfigureApiBehaviorOptions(options =>
            {
                options.InvalidModelStateResponseFactory = ApiResponsePipelineExtensions.BuildInvalidModelStateResult;
            });
        services.AddEndpointsApiExplorer();

        ConfigureSwagger(services);

        Console.WriteLine("Configuring JWT authentication");
        var jwtSecret = JsonWebTokenConfiguration.PrivateKey;
        var jwtKey = Encoding.ASCII.GetBytes(jwtSecret);
        var jwtIssuer = JsonWebTokenConfiguration.Issuer;
        var jwtAudience = JsonWebTokenConfiguration.Audience;

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer(options =>
        {
            options.SaveToken = true;
            options.RequireHttpsMetadata = false;
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(jwtKey),
                ValidateLifetime = true,
                ValidIssuer = jwtIssuer,
                ValidAudience = jwtAudience,
                ClockSkew = TimeSpan.FromMinutes(5)
            };
            options.Events = ApiResponsePipelineExtensions.CreateStandardizedJwtBearerEvents();
        });

        services.AddAuthorization();

        Console.WriteLine("Creating Database services (read-replica only)");
        services.AddDbContext<AuthReplica>();
        services.AddDbContext<CoreReplica>();

        Console.WriteLine("Creating Transient services");
        services.AddSingleton<JsonWebTokenConfiguration>();

        Console.WriteLine("Creating context services");

        // Others
        services.AddScoped<JsonWebTokenService>();

        // Models (read-replica only)
        services.AddScoped<AnalyticsUserModel>();
        services.AddScoped<AnalyticsTransactionModel>();

        // Service
        services.AddScoped<IAnalyticsHealthCheckService, AnalyticsHealthCheckService>();
        services.AddScoped<IAnalyticsPaymentService, AnalyticsPaymentService>();
    }

    /// <summary>
    /// Configures the HTTP request pipeline with global exception handling, CORS, authentication,
    /// authorization, and controller routing.
    /// </summary>
    /// <param name="app">Configured ASP.NET Core web application.</param>
    /// <param name="env">Hosting environment information.</param>
    public void Configure(WebApplication app, IWebHostEnvironment env)
    {
        Console.WriteLine("Configuring the app to use GlobalExceptionMiddleware, Cors, Authentication, Authorization and MapControllers");
        app.UseGlobalExceptionMiddleware();
        app.UseCors();
        app.UseAuthentication();
        app.UseAuthorization();
        app.MapControllers();
        app.Run();
    }

    /// <summary>
    /// Configures OpenAPI/Swagger v1 documentation with XML comments and JWT Bearer security definitions.
    /// </summary>
    /// <param name="services">Dependency injection service collection.</param>
    public void ConfigureSwagger(IServiceCollection services)
    {
        services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "NievoEasyFin Analytics API",
                Version = "v1"
            });

            var xmlFileAnalytics = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
            var xmlPathAnalytics = Path.Combine(AppContext.BaseDirectory, xmlFileAnalytics);
            if (File.Exists(xmlPathAnalytics))
            {
                c.IncludeXmlComments(xmlPathAnalytics);
            }

            var bearerScheme = new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                In = ParameterLocation.Header,
                Description = "Informe o token JWT no formato: Bearer {token}"
            };

            c.AddSecurityDefinition("Bearer", bearerScheme);
            c.AddSecurityRequirement(document => new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference("Bearer", document)] = []
            });
        });
        Console.WriteLine("Configured Swagger with xml paths and endpoints");
    }
}
