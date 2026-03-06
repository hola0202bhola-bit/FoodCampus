using System.Collections.Generic;

namespace FoodCampus.Core.Entities;

/// <summary>
/// Representa una cabecera de pedido en la capa de Dominio.
/// </summary>
/// <param name="PedidoID">Identificador correlativo del pedido.</param>
/// <param name="UsuarioID">Identificador del cliente.</param>
public class Pedido(int PedidoID, long UsuarioID, int RestauranteID)
{
    public int PedidoID { get; init; } = PedidoID;
    public long UsuarioID { get; init; } = UsuarioID;
    public int RestauranteID { get; init; } = RestauranteID;

    // Inicialización automática de fecha/hora.
    public DateTime FechaHora { get; init; } = DateTime.Now;

    // Validación de costo no negativo usando C# 14 'field'.
    public decimal CostoEnvio { 
        get => field; 
        set => field = value >= 0 ? value : throw new ArgumentException("El costo de envío no puede ser negativo."); 
    } = 0;

    public EstadoPedido Estatus { get; set; } = EstadoPedido.Pendiente;

    // Colección de detalles asociada (Relación 1:N).
    public List<DetallePedido> Detalles { get; init; } = [];

    // Lógica calculada agregada (Total de la orden).
    public decimal TotalOrden => CostoEnvio + (decimal)Detalles.Sum(d => (double)d.TotalDetalle);
}
