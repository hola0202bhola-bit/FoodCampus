using FoodCampus.Core.Entities;
using FoodCampus.Core.Repositories;
using FoodCampus.Core.UseCases;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace FoodCampus.Application;

/// <summary>
/// Implementation for retrieving all orders.
/// </summary>
public class FetchAllPedidosUseCaseImpl(IPedidoRepository repository) : IFetchAllPedidosUseCase
{
    private readonly IPedidoRepository _repository = repository;

    public IAsyncEnumerable<Pedido> ExecuteAsync(CancellationToken ct = default)
    {
        return _repository.GetAllAsync(ct);
    }
}

/// <summary>
/// Implementation for retrieving an order by ID.
/// </summary>
public class FetchPedidoByIdUseCaseImpl(IPedidoRepository repository) : IFetchPedidoByIdUseCase
{
    private readonly IPedidoRepository _repository = repository;

    public async Task<Pedido?> ExecuteAsync(int id, CancellationToken ct = default)
    {
        if (id <= 0) throw new ArgumentException("Invalid Order ID.");
        return await _repository.GetByIdAsync(id, ct);
    }
}

/// <summary>
/// Implementation for finding orders by filter.
/// </summary>
public class FetchPedidosByFilterUseCaseImpl(IPedidoRepository repository) : IFetchPedidosByFilterUseCase
{
    private readonly IPedidoRepository _repository = repository;

    public IAsyncEnumerable<Pedido> ExecuteAsync(PedidoFilter filter, CancellationToken ct = default)
    {
        return _repository.FindAsync(filter, ct);
    }
}

/// <summary>
/// Implementation for orchestrating order creation.
/// </summary>
public class CreatePedidoUseCaseImpl(IPedidoRepository repository) : ICreatePedidoUseCase
{
    private readonly IPedidoRepository _repository = repository;

    public async Task<Pedido> ExecuteAsync(Pedido pedido, CancellationToken ct = default)
    {
        // Business logic: Order must have items
        if (pedido.Detalles is not { Count: > 0 }) 
            throw new InvalidOperationException("An order must contain at least one detail.");

        // Regla de Negocio: Máximo 20 pedidos.
        // Si hay 20 o más, borrar los más viejos para hacer espacio.
        int count = await _repository.GetCountAsync(ct);
        while (count >= 20)
        {
            await _repository.DeleteOldestAsync(ct);
            count--;
        }

        return await _repository.AddAsync(pedido, ct);
    }
}

/// <summary>
/// Implementation for updating order status.
/// </summary>
public class UpdatePedidoStatusUseCaseImpl(IPedidoRepository repository) : IUpdatePedidoStatusUseCase
{
    private readonly IPedidoRepository _repository = repository;

    public async Task<bool> ExecuteAsync(int id, EstadoPedido newStatus, CancellationToken ct = default)
    {
        if (id <= 0) throw new ArgumentException("Invalid Order ID.");
        
        var pedido = await _repository.GetByIdAsync(id, ct);
        if (pedido is null) return false;

        pedido.Estatus = newStatus;
        return await _repository.UpdateAsync(pedido, ct);
    }
}
