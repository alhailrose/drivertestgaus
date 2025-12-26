using DotNetEnv;

namespace PocDriverNet.Tests;

public static class TestConfiguration
{
    static TestConfiguration()
    {
        // Try multiple paths to find .env file
        var possiblePaths = new[]
        {
            Path.Combine(Directory.GetCurrentDirectory(), ".env"), // bin/Debug/net8.0/.env
            Path.Combine(Directory.GetCurrentDirectory(), "..", "..", "..", ".env"), // tests/PocDriverNet.Tests/.env
            Path.Combine(Directory.GetCurrentDirectory(), "..", "..", "..", "..", ".env"), // project root/.env
            Path.Combine(AppContext.BaseDirectory, ".env"), // bin directory
            Path.Combine(AppContext.BaseDirectory, "..", "..", "..", ".env"), // tests folder
            Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", ".env") // project root
        };

        bool loaded = false;
        foreach (var path in possiblePaths)
        {
            var fullPath = Path.GetFullPath(path);
            if (File.Exists(fullPath))
            {
                Env.Load(fullPath);
                loaded = true;
                Console.WriteLine($"[TestConfiguration] Loaded .env from: {fullPath}");
                break;
            }
        }

        if (!loaded)
        {
            Console.WriteLine("[TestConfiguration] WARNING: .env file not found in any expected location!");
            Console.WriteLine($"[TestConfiguration] Current Directory: {Directory.GetCurrentDirectory()}");
            Console.WriteLine($"[TestConfiguration] AppContext.BaseDirectory: {AppContext.BaseDirectory}");
        }
    }

    public static string GetProductionConnectionString()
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

    public static string GetLocalConnectionString()
    {
        var host = Env.GetString("LOCAL_DB_HOST", "localhost");
        var port = Env.GetString("LOCAL_DB_PORT", "5432");
        var database = Env.GetString("LOCAL_DB_NAME", "pocdriver");
        var username = Env.GetString("LOCAL_DB_USERNAME", "postgres");
        var password = Env.GetString("LOCAL_DB_PASSWORD", "postgres");

        return $"host={host};port={port};database={database};username={username};password={password};Pooling=true;Minimum Pool Size=5;Maximum Pool Size=100;SSL Mode=Prefer;Timeout=30;Command Timeout=30";
    }

    public static string GetSslConnectionString()
    {
        var host = Env.GetString("DB_HOST");
        var port = Env.GetString("DB_PORT", "5432");
        var database = Env.GetString("DB_NAME");
        var username = Env.GetString("DB_USERNAME");
        var password = Env.GetString("DB_PASSWORD");
        var sslCertPath = Env.GetString("SSL_CERT_PATH", "ssl-key/ca.pem");
        
        var fullCertPath = Path.Combine(Directory.GetCurrentDirectory(), "..", "..", "..", "..", sslCertPath);

        return $"host={host};port={port};database={database};username={username};password={password};sslmode=Prefer;Root Certificate={fullCertPath};Trust Server Certificate=false";
    }

    public static string GetInvalidConnectionString()
    {
        return "host=localhost;port=5433;database=pocdriver;username=invalid_user;password=wrong_password;timeout=5";
    }

    public static string GetGaussDbLocalConnectionString()
    {
        // For tests that use GaussDB local instance (port 5433)
        var host = Env.GetString("GAUSSDB_LOCAL_HOST", "localhost");
        var port = Env.GetString("GAUSSDB_LOCAL_PORT", "5433");
        var database = Env.GetString("GAUSSDB_LOCAL_NAME", "pocdriver");
        var username = Env.GetString("GAUSSDB_LOCAL_USERNAME", "gaussdb");
        var password = Env.GetString("GAUSSDB_LOCAL_PASSWORD", "Gauss@123");

        return $"host={host};port={port};database={database};username={username};password={password}";
    }
}
