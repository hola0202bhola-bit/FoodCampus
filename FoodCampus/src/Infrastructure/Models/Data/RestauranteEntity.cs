using System;

namespace FoodCampus.Infrastructure.Models.Data;

/// <summary>
/// Modelo de datos de infraestructura para la tabla [dbo].[Restaurante].
/// Optimizado para Native AOT y sin reflexión.
/// </summary>
/// <param name="RestauranteID">Identificador único (PK IDENTITY).</param>
/// <param name="NombreRestaurante">Nombre del local (NVARCHAR(15)).</param>
public partial class RestauranteEntity(int RestauranteID, string NombreRestaurante)
{
    public int RestauranteID { get; init; } = RestauranteID;

    // Validación de longitud en el setter usando C# 14 'field'.
    public string NombreRestaurante { 
        get => field; 
        set => field = value.Length <= 15 ? value : throw new ArgumentException("NombreRestaurante excede el límite de 15 caracteres del esquema SQL."); 
    } = NombreRestaurante;

    public string? Especialidad { get; set; }
    public DateTime? HorarioApertura { get; set; }
    public DateTime? HorarioCierre { get; set; }
}
