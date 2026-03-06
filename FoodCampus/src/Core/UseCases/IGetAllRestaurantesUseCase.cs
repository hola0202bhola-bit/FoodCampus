using FoodCampus.Core.Entities;
using System.Collections.Generic;
using System.Threading;

namespace FoodCampus.Core.UseCases;

/// <summary>
/// Interface for the Use Case to retrieve all restaurants in the system.
/// </summary>
public interface IGetAllRestaurantesUseCase
{
    /// <summary>
    /// Executes the retrieval using asynchronous streaming for high performance.
    /// </summary>
    IAsyncEnumerable<Restaurante> ExecuteAsync(CancellationToken ct = default);
}
