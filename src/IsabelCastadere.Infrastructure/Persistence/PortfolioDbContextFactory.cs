using System.Text.Json;
using IsabelCastadere.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Npgsql;

namespace IsabelCastadere.Infrastructure.Persistence;

public sealed class PortfolioDbContextFactory : IDesignTimeDbContextFactory<PortfolioDbContext>
{
    public PortfolioDbContext CreateDbContext(string[] args)
    {
        var currentDirectory = Directory.GetCurrentDirectory();
        var webPath = Path.GetFullPath(Path.Combine(currentDirectory, "src", "IsabelCastadere.Web"));
        if (!Directory.Exists(webPath)) webPath = currentDirectory;

        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection");
        connectionString ??= ReadConnectionString(Path.Combine(webPath, "appsettings.Development.json"));
        connectionString ??= ReadConnectionString(Path.Combine(webPath, "appsettings.json"));

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            var databaseUrl = Environment.GetEnvironmentVariable("DATABASE_URL");
            if (!string.IsNullOrWhiteSpace(databaseUrl))
            {
                var uri = new Uri(databaseUrl);
                var credentials = uri.UserInfo.Split(':', 2);
                connectionString = new NpgsqlConnectionStringBuilder
                {
                    Host = uri.Host,
                    Port = uri.IsDefaultPort ? 5432 : uri.Port,
                    Database = Uri.UnescapeDataString(uri.AbsolutePath.TrimStart('/')),
                    Username = Uri.UnescapeDataString(credentials[0]),
                    Password = credentials.Length > 1 ? Uri.UnescapeDataString(credentials[1]) : string.Empty,
                    SslMode = SslMode.Require
                }.ConnectionString;
            }
        }

        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException("Configure ConnectionStrings:DefaultConnection or DATABASE_URL before running EF Core tools.");

        var options = new DbContextOptionsBuilder<PortfolioDbContext>()
            .UseNpgsql(connectionString)
            .Options;

        return new PortfolioDbContext(options);
    }

    private static string? ReadConnectionString(string path)
    {
        if (!File.Exists(path)) return null;
        using var document = JsonDocument.Parse(File.ReadAllText(path));
        if (!document.RootElement.TryGetProperty("ConnectionStrings", out var connectionStrings))
            return null;
        return connectionStrings.TryGetProperty("DefaultConnection", out var value)
            ? value.GetString()
            : null;
    }
}