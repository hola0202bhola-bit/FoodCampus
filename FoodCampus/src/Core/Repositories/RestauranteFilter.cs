namespace FoodCampus.Core.Repositories;

/// <summary>
/// Criterios de filtrado para búsquedas de restaurantes.
/// Estructura ligera e inmutable para evitar asignaciones innecesarias en el heap.
/// </summary>
public record RestauranteFilter(
    string? Nombre = null,
    string? Especialidad = null,
    DateTime? AbiertoDespuesDe = null,
    DateTime? CerradoAntesDe = null
);
