using FoodCampus.Core.Entities;
using System.Threading;
using System.Threading.Tasks;

namespace FoodCampus.Core.UseCases;

/// <summary>
/// Interface for updating a restaurant's core information.
/// </summary>
public interface IUpdateRestauranteUseCase
{
    /// <summary>
    /// Updates the existing restaurant record.
    /// </summary>
    /// <param name="restaurante">Restaurant domain object with updated data.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>True if the update was successful.</returns>
    Task<bool> ExecuteAsync(Restaurante restaurante, CancellationToken ct = default);
}
