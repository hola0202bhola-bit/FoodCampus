using FoodCampus.Core.Entities;
using System.Threading;
using System.Threading.Tasks;

namespace FoodCampus.Core.UseCases;

/// <summary>
/// Interface for the Use Case to create a new restaurant in the system.
/// </summary>
public interface ICreateRestauranteUseCase
{
    /// <summary>
    /// Executes the creation logic and returns the newly generated ID.
    /// </summary>
    /// <param name="restaurante">Restaurant domain object.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The generated identifier from the database.</returns>
    Task<int> ExecuteAsync(Restaurante restaurante, CancellationToken ct = default);
}
