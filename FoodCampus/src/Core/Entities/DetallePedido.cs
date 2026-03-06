namespace FoodCampus.Core.Entities;

/// <summary>
/// Representa el detalle individual de un platillo dentro de un pedido.
/// </summary>
/// <param name="DetalleID">Identificador del detalle.</param>
/// <param name="PedidoID">Identificador del pedido padre.</param>
/// <param name="PlatilloID">Identificador EAN-13 del platillo.</param>
/// <param name="UnitPrice">Precio histórico al momento de la venta.</param>
public class DetallePedido(int DetalleID, int PedidoID, string PlatilloID, decimal UnitPrice)
{
    public int DetalleID { get; init; } = DetalleID;
    public int PedidoID { get; init; } = PedidoID;
    public string PlatilloID { get; init; } = PlatilloID;

    // El precio se mantiene estático tras la venta para fines de auditoría histórica.
    public decimal UnitPrice { get; init; } = UnitPrice;

    // Validación de cantidad positiva usando C# 14 'field'.
    public int Cantidad { 
        get => field; 
        set => field = value > 0 ? value : throw new ArgumentException("La cantidad debe ser mayor a 0."); 
    } = 1;

    // Propiedad calculada con expresión corporal (Expression-bodied member).
    public decimal TotalDetalle => UnitPrice * Cantidad;
}
