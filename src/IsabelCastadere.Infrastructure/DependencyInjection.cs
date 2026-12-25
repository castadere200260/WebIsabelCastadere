using IsabelCastadere.Application.Abstractions;
using IsabelCastadere.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
namespace IsabelCastadere.Infrastructure;
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        if (string.IsNullOrWhiteSpace(connectionString)) throw new InvalidOperationException("Configure ConnectionStrings:DefaultConnection or DATABASE_URL.");
        services.AddDbContext<PortfolioDbContext>(options => options.UseNpgsql(connectionString));
        services.AddScoped<IPortfolioRepository, PortfolioRepository>();
        return services;
    }
}