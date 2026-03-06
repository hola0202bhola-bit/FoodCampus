namespace FoodCampus.Core.Entities;

/// <summary>
/// Entidad de Dominio Pura que representa un Restaurante.
/// </summary>
/// <param name="RestauranteID">Identificador único del restaurante.</param>
/// <param name="NombreRestaurante">Nombre del local.</param>
public class Restaurante(int RestauranteID, string NombreRestaurante)
{
    public int RestauranteID { get; init; } = RestauranteID;

    // Uso de C# 14 'field' para validación en el setter.
    public string NombreRestaurante { 
        get => field; 
        set => field = value.Length <= 15 ? value : throw new ArgumentException("El nombre del restaurante no puede exceder los 15 caracteres."); 
    } = NombreRestaurante;

    public string? Especialidad { get; set; }
    public DateTime? HorarioApertura { get; set; }
    public DateTime? HorarioCierre { get; set; }
}
