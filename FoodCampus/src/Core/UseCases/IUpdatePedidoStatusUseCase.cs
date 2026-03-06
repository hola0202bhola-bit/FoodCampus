using FoodCampus.Core.Entities;
using System.Threading;
using System.Threading.Tasks;

namespace FoodCampus.Core.UseCases;

/// <summary>
/// Specialized Domain Use Case to update only an order status.
/// This fulfills the SRP principle for partial status transitions.
/// </summary>
public interface IUpdatePedidoStatusUseCase
{
    /// <summary>
    /// Executes the update for a specific order status.
    /// </summary>
    /// <param name="id">Order ID.</param>
    /// <param name="newStatus">Target status enum.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>True if the status update was successful.</returns>
    Task<bool> ExecuteAsync(int id, EstadoPedido newStatus, CancellationToken ct = default);
}
