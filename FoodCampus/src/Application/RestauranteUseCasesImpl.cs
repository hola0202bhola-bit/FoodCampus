using FoodCampus.Core.Entities;
using FoodCampus.Core.Repositories;
using FoodCampus.Core.UseCases;
using System.Collections.Generic;
using System.Threading;

namespace FoodCampus.Application;

/// <summary>
/// Implementation for retrieving all restaurants.
/// </summary>
public class GetAllRestaurantesUseCaseImpl(IRestauranteRepository repository) : IGetAllRestaurantesUseCase
{
    private readonly IRestauranteRepository _repository = repository;

    public IAsyncEnumerable<Restaurante> ExecuteAsync(CancellationToken ct = default)
    {
        return _repository.GetAllAsync(ct);
    }
}

/// <summary>
/// Implementation for retrieving a restaurant by ID.
/// </summary>
public class GetRestauranteByIdUseCaseImpl(IRestauranteRepository repository) : IGetRestauranteByIdUseCase
{
    private readonly IRestauranteRepository _repository = repository;

    public async Task<Restaurante?> ExecuteAsync(int id, CancellationToken ct = default)
    {
        if (id <= 0) throw new ArgumentException("Invalid Restaurant ID.");
        return await _repository.GetByIdAsync(id, ct);
    }
}

/// <summary>
/// Implementation for finding restaurants with filters.
/// </summary>
public class FindRestaurantesUseCaseImpl(IRestauranteRepository repository) : IFindRestaurantesUseCase
{
    private readonly IRestauranteRepository _repository = repository;

    public IAsyncEnumerable<Restaurante> ExecuteAsync(RestauranteFilter filter, CancellationToken ct = default)
    {
        return _repository.FindAsync(filter, ct);
    }
}

/// <summary>
/// Implementation for creating a new restaurant.
/// </summary>
public class CreateRestauranteUseCaseImpl(IRestauranteRepository repository) : ICreateRestauranteUseCase
{
    private readonly IRestauranteRepository _repository = repository;

    public async Task<int> ExecuteAsync(Restaurante restaurante, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(restaurante.NombreRestaurante)) 
            throw new ArgumentException("Restaurant name is required.");

        // Regla de Negocio: Máximo 15 restaurantes.
        // Si hay 15 o más, borrar los más viejos para hacer espacio.
        int count = await _repository.GetCountAsync(ct);
        while (count >= 15)
        {
            await _repository.DeleteOldestAsync(ct);
            count--;
        }

        return await _repository.AddAsync(restaurante, ct);
    }
}

/// <summary>
/// Implementation for updating a restaurant.
/// </summary>
public class UpdateRestauranteUseCaseImpl(IRestauranteRepository repository) : IUpdateRestauranteUseCase
{
    private readonly IRestauranteRepository _repository = repository;

    public async Task<bool> ExecuteAsync(Restaurante restaurante, CancellationToken ct = default)
    {
        if (restaurante.RestauranteID <= 0) throw new ArgumentException("Invalid Restaurant ID.");
        return await _repository.UpdateAsync(restaurante, ct);
    }
}

/// <summary>
/// Implementation for partial updates of restaurant specialty.
/// </summary>
public class UpdateRestauranteSpecialtyUseCaseImpl(IRestauranteRepository repository) : IUpdateRestauranteSpecialtyUseCase
{
    private readonly IRestauranteRepository _repository = repository;

    public async Task<bool> ExecuteAsync(int id, string newSpecialty, CancellationToken ct = default)
    {
        if (id <= 0) throw new ArgumentException("Invalid Restaurant ID.");
        if (string.IsNullOrWhiteSpace(newSpecialty)) throw new ArgumentException("Specialty cannot be empty.");

        return await _repository.UpdateSpecialtyAsync(id, newSpecialty, ct);
    }
}
