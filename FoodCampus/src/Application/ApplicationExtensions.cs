using Microsoft.Extensions.DependencyInjection;
using FoodCampus.Core.UseCases;
using FoodCampus.Application;

namespace FoodCampus.Application.DependencyInjection;

/// <summary>
/// Dependency Injection extensions for the Application layer.
/// </summary>
public static class ApplicationExtensions
{
    /// <summary>
    /// Registers all Domain Use Case implementations.
    /// </summary>
    public static IServiceCollection AddApplicationUseCases(this IServiceCollection services)
    {
        // Restaurant Use Cases
        services.AddScoped<IGetAllRestaurantesUseCase, GetAllRestaurantesUseCaseImpl>();
        services.AddScoped<IGetRestauranteByIdUseCase, GetRestauranteByIdUseCaseImpl>();
        services.AddScoped<IFindRestaurantesUseCase, FindRestaurantesUseCaseImpl>();
        services.AddScoped<ICreateRestauranteUseCase, CreateRestauranteUseCaseImpl>();
        services.AddScoped<IUpdateRestauranteUseCase, UpdateRestauranteUseCaseImpl>();
        services.AddScoped<IUpdateRestauranteSpecialtyUseCase, UpdateRestauranteSpecialtyUseCaseImpl>();

        // Order Use Cases
        services.AddScoped<IFetchAllPedidosUseCase, FetchAllPedidosUseCaseImpl>();
        services.AddScoped<IFetchPedidoByIdUseCase, FetchPedidoByIdUseCaseImpl>();
        services.AddScoped<IFetchPedidosByFilterUseCase, FetchPedidosByFilterUseCaseImpl>();
        services.AddScoped<ICreatePedidoUseCase, CreatePedidoUseCaseImpl>();
        services.AddScoped<IUpdatePedidoStatusUseCase, UpdatePedidoStatusUseCaseImpl>();

        return services;
    }
}
