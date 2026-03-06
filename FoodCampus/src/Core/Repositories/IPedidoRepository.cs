using FoodCampus.Core.Entities;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace FoodCampus.Core.Repositories;

/// <summary>
/// Domain Repository contract for the Order (Pedido) aggregate root.
/// Optimized for .NET 10.0 high-performance streaming and Native AOT.
/// </summary>
public interface IPedidoRepository
{
    /// <summary>
    /// Retrieves all orders using asynchronous streaming to minimize memory footprint.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token for the operation.</param>
    /// <returns>An async enumerable of domain objects.</returns>
    IAsyncEnumerable<Pedido> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves a single order by its unique identifier, including its details.
    /// </summary>
    /// <param name="id">Order identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The order domain object if found; otherwise, null.</returns>
    Task<Pedido?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Finds orders matching the specified filter criteria.
    /// </summary>
    /// <param name="filter">Search criteria (UserId, Date range).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>An async enumerable of matching orders.</returns>
    IAsyncEnumerable<Pedido> FindAsync(PedidoFilter filter, CancellationToken cancellationToken = default);

    /// <summary>
    /// Persists a new order along with its details.
    /// </summary>
    /// <param name="pedido">Order domain aggregate to be persisted.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The persisted order object including its generated identity.</returns>
    Task<Pedido> AddAsync(Pedido pedido, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing order and synchronizes its collection of details.
    /// </summary>
    /// <param name="pedido">Order domain aggregate with updated information.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>True if the update was successful; otherwise, false.</returns>
    Task<bool> UpdateAsync(Pedido pedido, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes an order and its associated details by its identifier.
    /// </summary>
    /// <param name="id">Order identifier to delete.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>True if the deletion occurred.</returns>
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the total count of orders.
    /// </summary>
    Task<int> GetCountAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes the oldest order (based on the smallest PedidoID).
    /// </summary>
    Task<bool> DeleteOldestAsync(CancellationToken cancellationToken = default);
}
