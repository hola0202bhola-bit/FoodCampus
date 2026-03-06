using System.Threading;
using System.Threading.Tasks;

namespace FoodCampus.Core.UseCases;

/// <summary>
/// Interface for a specialized use case to update a restaurant's specialty.
/// This fulfills the requirement for an atomic partial update.
/// </summary>
public interface IUpdateRestauranteSpecialtyUseCase
{
    /// <summary>
    /// Updates only the specialty field for a given restaurant.
    /// </summary>
    /// <param name="id">Restaurant ID.</param>
    /// <param name="newSpecialty">New specialty value.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>True if the partial update succeeded.</returns>
    Task<bool> ExecuteAsync(int id, string newSpecialty, CancellationToken ct = default);
}
