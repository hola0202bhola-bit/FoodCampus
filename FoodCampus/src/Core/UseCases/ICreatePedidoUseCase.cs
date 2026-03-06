using FoodCampus.Core.Entities;
using System.Threading;
using System.Threading.Tasks;

namespace FoodCampus.Core.UseCases;

/// <summary>
/// Domain Use Case to create a new order in the system.
/// Orchestrates validation and persistence logic.
/// </summary>
public interface ICreatePedidoUseCase
{
    /// <summary>
    /// Executes the creation of the order aggregate root.
    /// </summary>
    /// <param name="pedido">Order domain aggregate to be created.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The persisted order object including its generated identity.</returns>
    Task<Pedido> ExecuteAsync(Pedido pedido, CancellationToken ct = default);
}
