using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using UTM_Market.Core.Repositories;
using UTM_Market.Infrastructure.Persistence;
using UTM_Market.Infrastructure.Repositories;

namespace UTM_Market.Infrastructure.DependencyInjection;

/// <summary>
/// Configuración de servicios de infraestructura utilizando extensiones de C# 14.
/// </summary>
public static class InfrastructureServiceExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // Registro de la factoría de conexiones como Singleton
        var connectionString = configuration.GetConnectionString("DefaultConnection") 
            ?? throw new InvalidOperationException("No se encontró la cadena de conexión 'DefaultConnection'.");

        services.AddSingleton<IDbConnectionFactory>(_ => new SqlConnectionFactory(connectionString));

        // Registro de Repositorios (AOT Compatible)
        services.AddScoped<IProductRepository, ProductRepositoryImpl>();
        services.AddScoped<ISaleRepository, SaleRepositoryImpl>();
        services.AddScoped<ICustomerRepository, CustomerRepositoryImpl>();

        return services;
    }
}
