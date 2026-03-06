using FoodCampus.Core.Entities;
using System.Threading;
using System.Threading.Tasks;

namespace FoodCampus.Core.UseCases;

/// <summary>
/// Domain Use Case to find a specific order by its unique identifier.
/// </summary>
public interface IFetchPedidoByIdUseCase
{
    /// <summary>
    /// Executes the search for an order and its associated details.
    /// </summary>
    /// <param name="id">Order ID.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The order domain object if found; null otherwise.</returns>
    Task<Pedido?> ExecuteAsync(int id, CancellationToken ct = default);
}
