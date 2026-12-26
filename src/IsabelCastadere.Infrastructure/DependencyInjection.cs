using IsabelCastadere.Application.Abstractions;
using IsabelCastadere.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace IsabelCastadere.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var configuredConnectionString = configuration.GetConnectionString("DefaultConnection");
        if (string.IsNullOrWhiteSpace(configuredConnectionString))
            throw new InvalidOperationException("Configure ConnectionStrings:DefaultConnection or DATABASE_URL.");

        var connectionString = NormalizePostgreSqlConnectionString(configuredConnectionString);
        services.AddDbContext<PortfolioDbContext>(options => options.UseNpgsql(connectionString));
        services.AddScoped<IPortfolioRepository, PortfolioRepository>();
        return services;
    }

    private static string NormalizePostgreSqlConnectionString(string value)
    {
        var trimmed = value.Trim();

        // Supports Blitz/cloud PostgreSQL URIs stored directly in ConnectionStrings:DefaultConnection.
        if (!trimmed.StartsWith("postgres://", StringComparison.OrdinalIgnoreCase) &&
            !trimmed.StartsWith("postgresql://", StringComparison.OrdinalIgnoreCase))
        {
            // Standard Npgsql format remains supported for local Docker development.
            return trimmed;
        }

        if (!Uri.TryCreate(trimmed, UriKind.Absolute, out var uri) ||
            (uri.Scheme != "postgres" && uri.Scheme != "postgresql"))
        {
            throw new InvalidOperationException(
                "ConnectionStrings:DefaultConnection must be a valid PostgreSQL URI or an Npgsql connection string.");
        }

        var credentials = uri.UserInfo.Split(':', 2);
        var databaseName = Uri.UnescapeDataString(uri.AbsolutePath.Trim('/'));
        if (credentials.Length != 2 ||
            string.IsNullOrWhiteSpace(credentials[0]) ||
            string.IsNullOrWhiteSpace(credentials[1]) ||
            string.IsNullOrWhiteSpace(databaseName))
        {
            throw new InvalidOperationException(
                "The PostgreSQL URI must contain a username, password and database name.");
        }

        var builder = new NpgsqlConnectionStringBuilder
        {
            Host = uri.Host,
            Port = uri.IsDefaultPort ? 5432 : uri.Port,
            Database = databaseName,
            Username = Uri.UnescapeDataString(credentials[0]),
            Password = Uri.UnescapeDataString(credentials[1]),
            // Internal Blitz traffic can be unencrypted; negotiate TLS if the database enables it.
            SslMode = SslMode.Prefer
        };

        return builder.ConnectionString;
    }
}