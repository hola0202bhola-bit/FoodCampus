using FoodCampus.Core.Entities;
using System.Threading;
using System.Threading.Tasks;

namespace FoodCampus.Core.UseCases;

/// <summary>
/// Interface for retrieving a single restaurant by its unique identifier.
/// </summary>
public interface IGetRestauranteByIdUseCase
{
    /// <summary>
    /// Executes the search for a specific restaurant.
    /// </summary>
    /// <param name="id">Restaurant ID.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The restaurant if found; null otherwise.</returns>
    Task<Restaurante?> ExecuteAsync(int id, CancellationToken ct = default);
}
