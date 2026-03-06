using System;

namespace FoodCampus.Infrastructure.Models.Data;

/// <summary>
/// Modelo de datos de infraestructura para la tabla [dbo].[DetallePedido].
/// Optimizado para el motor SQL Server 2022.
/// </summary>
/// <param name="DetalleID">PK IDENTITY.</param>
/// <param name="PedidoID">FK Pedido.</param>
/// <param name="PlatilloID">Identificador EAN-13 del platillo (BIGINT).</param>
public partial class DetallePedidoEntity(int DetalleID, int PedidoID, string PlatilloID)
{
    public int DetalleID { get; init; } = DetalleID;
    public int PedidoID { get; init; } = PedidoID;
    public string PlatilloID { get; init; } = PlatilloID;

    // Validación de cantidad positiva usando C# 14 'field'.
    public int Cantidad { 
        get => field; 
        set => field = value > 0 ? value : throw new ArgumentException("La cantidad debe ser mayor a 0."); 
    } = 1;

    // Mapeo 1:1 con DECIMAL(19,4) de SQL.
    public decimal TotalDetalle { get; set; }
}
