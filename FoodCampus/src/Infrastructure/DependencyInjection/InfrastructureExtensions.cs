using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using FoodCampus.Infrastructure.Data;
using FoodCampus.Core.Repositories;
using FoodCampus.Infrastructure.Repositories;

namespace FoodCampus.Infrastructure.DependencyInjection;

/// <summary>
/// Extensiones para la configuración de la infraestructura de datos.
/// </summary>
public static class InfrastructureExtensions
{
    /// <summary>
    /// Registra la factoría de conexiones y configura la persistencia de datos.
    /// </summary>
    public static IServiceCollection AddDataInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // Obtener la cadena de conexión desde UserSecrets o Configuración
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        // Registrar la factoría de conexiones como Singleton
        services.AddSingleton<IDbConnectionFactory>(_ => 
            new SqlConnectionFactory(connectionString!));

        // Registrar Repositorios (Native AOT Compatible)
        services.AddScoped<IRestauranteRepository, RestauranteRepositoryImpl>();
        services.AddScoped<IPedidoRepository, PedidoRepositoryImpl>();

        return services;
    }
}
