using FoodCampus.Core.Entities;
using FoodCampus.Core.Repositories;
using System.Collections.Generic;
using System.Threading;

namespace FoodCampus.Core.UseCases;

/// <summary>
/// Domain Use Case to filter orders based on business criteria.
/// </summary>
public interface IFetchPedidosByFilterUseCase
{
    /// <summary>
    /// Executes the search filtering by User ID or Date range.
    /// </summary>
    /// <param name="filter">Domain search criteria.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>A filtered async stream of matching orders.</returns>
    IAsyncEnumerable<Pedido> ExecuteAsync(PedidoFilter filter, CancellationToken ct = default);
}
