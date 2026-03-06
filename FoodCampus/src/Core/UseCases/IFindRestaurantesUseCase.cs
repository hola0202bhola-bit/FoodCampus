using FoodCampus.Core.Entities;
using FoodCampus.Core.Repositories;
using System.Collections.Generic;
using System.Threading;

namespace FoodCampus.Core.UseCases;

/// <summary>
/// Interface for finding restaurants based on dynamic criteria.
/// </summary>
public interface IFindRestaurantesUseCase
{
    /// <summary>
    /// Executes the search filtering by name, specialty, or schedule.
    /// </summary>
    /// <param name="filter">Filter criteria object.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>A stream of matching restaurants.</returns>
    IAsyncEnumerable<Restaurante> ExecuteAsync(RestauranteFilter filter, CancellationToken ct = default);
}
