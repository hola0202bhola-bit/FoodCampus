using FoodCampus.Core.Entities;
using FoodCampus.Infrastructure.Models.Data;
using System.Linq;

namespace FoodCampus.Infrastructure.Mappers;

/// <summary>
/// Mapeador profundo ultra-eficiente para la cabecera de Pedido y sus Detalles.
/// Optimizado para .NET 10 y Native AOT sin uso de reflexión.
/// </summary>
public static class PedidoMapper
{
    #region Mapping to Domain

    /// <summary>
    /// Transforma una entidad de persistencia y sus detalles al objeto de dominio puro.
    /// </summary>
    /// <param name="entity">Entidad de cabecera de pedido.</param>
    /// <param name="details">Colección opcional de detalles de la base de datos.</param>
    /// <returns>Objeto de dominio Pedido con su grafo de objetos completo.</returns>
    public static Pedido? ToDomain(this PedidoEntity? entity, IEnumerable<DetallePedidoEntity>? details = null)
    {
        if (entity is null) return null;

        var domain = new Pedido(entity.PedidoID, entity.UsuarioID, entity.RestauranteID)
        {
            FechaHora = entity.FechaHora,
            CostoEnvio = entity.CostoEnvio
        };

        // Mapeo profundo de detalles
        if (details is not null)
        {
            foreach (var detailEntity in details)
            {
                var detailDomain = detailEntity.ToDomain();
                if (detailDomain is not null)
                {
                    domain.Detalles.Add(detailDomain);
                }
            }
        }

        return domain;
    }

    /// <summary>
    /// Transforma un detalle de persistencia al objeto de dominio.
    /// </summary>
    private static DetallePedido? ToDomain(this DetallePedidoEntity? entity)
    {
        if (entity is null) return null;

        // Nota: En la entidad de infraestructura guardamos TotalDetalle, 
        // pero en dominio calculamos el UnitPrice histórico para inicializarlo.
        decimal unitPrice = entity.Cantidad > 0 ? entity.TotalDetalle / entity.Cantidad : 0;

        return new DetallePedido(entity.DetalleID, entity.PedidoID, entity.PlatilloID, unitPrice)
        {
            Cantidad = entity.Cantidad
        };
    }

    #endregion

    #region Mapping to Infrastructure (Persistence)

    /// <summary>
    /// Transforma el objeto de dominio Pedido a su representación de persistencia.
    /// </summary>
    /// <param name="domain">Objeto de negocio.</param>
    /// <returns>Tupla conteniendo la entidad de cabecera y sus entidades de detalle.</returns>
    public static (PedidoEntity Entity, List<DetallePedidoEntity> Details) ToEntity(this Pedido? domain)
    {
        if (domain is null) throw new ArgumentNullException(nameof(domain));

        var entity = new PedidoEntity(domain.PedidoID, domain.UsuarioID, domain.RestauranteID)
        {
            FechaHora = domain.FechaHora,
            CostoEnvio = domain.CostoEnvio
        };

        var details = domain.Detalles
            .Select(d => d.ToEntity())
            .ToList();

        return (entity, details);
    }

    /// <summary>
    /// Transforma un detalle de dominio a su entidad de persistencia.
    /// </summary>
    private static DetallePedidoEntity ToEntity(this DetallePedido domain)
    {
        return new DetallePedidoEntity(domain.DetalleID, domain.PedidoID, domain.PlatilloID)
        {
            Cantidad = domain.Cantidad,
            TotalDetalle = domain.TotalDetalle // Valor persistido directamente
        };
    }

    #endregion
}
