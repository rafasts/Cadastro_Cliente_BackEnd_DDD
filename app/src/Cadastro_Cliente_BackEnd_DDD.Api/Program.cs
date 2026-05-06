using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Serilog;
using Serilog.Events;
using System.Text;
using Cadastro_Cliente_BackEnd_DDD.Api.Middleware;
using Cadastro_Cliente_BackEnd_DDD.Application.Extensions;
using Cadastro_Cliente_BackEnd_DDD.Infrastructure.Extensions;

var builder = WebApplication.CreateBuilder(args);

// ================== CONFIGURAÇÃO ==================

// Serilog - Logging Estruturado
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Debug()
    .WriteTo.Console(
        outputTemplate: "[{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz}] [{Level:u3}] {Message:lj}{NewLine}{Exception}")
    .WriteTo.File(
        path: "logs/app-.txt",
        rollingInterval: RollingInterval.Day,
        outputTemplate: "[{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz}] [{Level:u3}] {Message:lj}{NewLine}{Exception}")
    .Enrich.FromLogContext()
    .CreateLogger();

try
{
    Log.Information("=== MsGestao Backend iniciando ===");
    
    // Controllers
    builder.Services.AddControllers();
    
    // Swagger/OpenAPI
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(options =>
    {
        options.SwaggerDoc("v1", new OpenApiInfo
        {
            Title = "MsGestao API - Backend",
            Version = "v1",
            Description = "API Enterprise com DDD, CQRS, Clean Architecture",
            Contact = new OpenApiContact
            {
                Name = "MsGestao Team",
                Email = "contato@msgestal.com"
            }
        });
        
        // Incluir arquivo XML de comentários (se gerado)
        // var xmlFile = $"{typeof(Program).Assembly.GetName().Name}.xml";
        // var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
        // if (File.Exists(xmlPath))
        //     options.IncludeXmlComments(xmlPath);
        
        // JWT authentication no Swagger
        var securityScheme = new OpenApiSecurityScheme
        {
            Name = "JWT Authentication",
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            In = ParameterLocation.Header,
            Description = "JWT Authorization header usando Bearer scheme"
        };
        
        options.AddSecurityDefinition("Bearer", securityScheme);
        
        var securityRequirement = new OpenApiSecurityRequirement
        {
            { new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference
                    {
                        Type = ReferenceType.SecurityScheme,
                        Id = "Bearer"
                    }
                },
                new string[] { }
            }
        };
        
        options.AddSecurityRequirement(securityRequirement);
    });
    
    // JWT Authentication
    var jwtSecretKey = builder.Configuration["Jwt:SecretKey"]
        ?? throw new InvalidOperationException("Jwt:SecretKey não foi configurado");
    
    var issuer = builder.Configuration["Jwt:Issuer"] ?? "MsGestao";
    var audience = builder.Configuration["Jwt:Audience"] ?? "MsGestaoApp";
    
    builder.Services
        .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecretKey)),
                ValidateIssuer = true,
                ValidIssuer = issuer,
                ValidateAudience = true,
                ValidAudience = audience,
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero
            };
        });
    
    builder.Services.AddAuthorization();
    
    // CORS
    builder.Services.AddCors(options =>
    {
        options.AddPolicy("AllowAll", policy =>
        {
            policy
                .AllowAnyOrigin()
                .AllowAnyMethod()
                .AllowAnyHeader();
        });
    });
    
    // Application Layer
    builder.Services.AddApplication();
    
    // Infrastructure Layer
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("Connection string 'DefaultConnection' não foi configurada");
    
    builder.Services.AddInfrastructure(connectionString, jwtSecretKey);
    
    // Logging com Serilog
    builder.Host.UseSerilog();
    
    // Build
    var app = builder.Build();
    
    // ================== PIPELINE ==================
    
    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI(c =>
        {
            c.SwaggerEndpoint("/swagger/v1/swagger.json", "MsGestao API v1");
        });
    }
    
    // Middleware: Global Exception Handler
    app.UseMiddleware<GlobalExceptionHandlerMiddleware>();
    
    app.UseHttpsRedirection();
    
    app.UseCors("AllowAll");
    
    // Authentication + Authorization
    app.UseAuthentication();
    app.UseAuthorization();
    
    app.MapControllers();
    
    // Health check endpoint
    app.MapGet("/health", () => new { status = "Ok", timestamp = DateTime.UtcNow })
        .WithName("Health")
        .WithOpenApi();
    
    Log.Information("=== MsGestao Backend iniciado com sucesso ===");
    
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Erro fatal na aplicação");
}
finally
{
    Log.CloseAndFlush();
}

