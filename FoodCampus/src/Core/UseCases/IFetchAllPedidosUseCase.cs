using FoodCampus.Core.Entities;
using System.Collections.Generic;
using System.Threading;

namespace FoodCampus.Core.UseCases;

/// <summary>
/// Domain Use Case to retrieve all orders (Pedidos).
/// Optimized for high-performance streaming using IAsyncEnumerable.
/// </summary>
public interface IFetchAllPedidosUseCase
{
    /// <summary>
    /// Executes the retrieval using asynchronous streaming to avoid high memory pressure.
    /// </summary>
    /// <param name="ct">Cancellation token for the operation.</param>
    /// <returns>An async stream of domain orders.</returns>
    IAsyncEnumerable<Pedido> ExecuteAsync(CancellationToken ct = default);
}
