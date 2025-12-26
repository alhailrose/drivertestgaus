using DotNetEnv;
using Microsoft.EntityFrameworkCore;
using PocDriverNet.Infrastructure.Data;
using Serilog;

// Load environment variables
Env.Load();

var builder = WebApplication.CreateBuilder(args);

// Configure Serilog
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File("logs/api-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { 
        Title = "PocDriverNet API - Sprint 1", 
        Version = "v1",
        Description = "REST API demonstrating GaussDB driver capabilities (Groups A-N tested)"
    });
});

// Database connection string available via GetConnectionString() method
// Controllers will use Dapper for direct database access

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();

Log.Information("PocDriverNet API Sprint 1 starting...");
Log.Information("Database: {Database}", Env.GetString("DB_NAME"));
Log.Information("Driver: Gaussgsql v9.0.5");

app.Run();

static string GetConnectionString()
{
    var host = Env.GetString("DB_HOST");
    var port = Env.GetString("DB_PORT", "5432");
    var database = Env.GetString("DB_NAME");
    var username = Env.GetString("DB_USERNAME");
    var password = Env.GetString("DB_PASSWORD");
    var sslMode = Env.GetString("DB_SSL_MODE", "Require");
    var trustServerCert = Env.GetString("DB_TRUST_SERVER_CERTIFICATE", "true");

    return $"host={host};port={port};database={database};username={username};password={password};sslmode={sslMode};Trust Server Certificate={trustServerCert}";
}
