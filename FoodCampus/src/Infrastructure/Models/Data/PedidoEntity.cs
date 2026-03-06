using System;

namespace FoodCampus.Infrastructure.Models.Data;

/// <summary>
/// Modelo de datos de infraestructura para la tabla [dbo].[Pedido].
/// Mapeo 1:1 con el esquema SQL Server 2022.
/// </summary>
/// <param name="PedidoID">Clave Primaria IDENTITY.</param>
/// <param name="UsuarioID">Clave Foránea BIGINT.</param>
public partial class PedidoEntity(int PedidoID, long UsuarioID, int RestauranteID)
{
    public int PedidoID { get; init; } = PedidoID;
    public long UsuarioID { get; init; } = UsuarioID;
    public int RestauranteID { get; init; } = RestauranteID;

    public DateTime FechaHora { get; set; } = DateTime.Now;

    // Validación de la restricción CHECK de SQL (CostoEnvio >= 0) usando C# 14 'field'.
    public decimal CostoEnvio { 
        get => field; 
        set => field = value >= 0 ? value : throw new ArgumentException("CostoEnvio no puede ser negativo."); 
    } = 0;
}
