using FoodCampus.Core.Entities;
using FoodCampus.Infrastructure.Models.Data;

namespace FoodCampus.Infrastructure.Mappers;

/// <summary>
/// Mapeador estático ultra-eficiente para la entidad Restaurante.
/// Optimizado para Native AOT (C# 14) mediante la eliminación de reflexión.
/// </summary>
public static class RestauranteMapper
{
    /// <summary>
    /// Convierte una entidad de persistencia al objeto de dominio puro.
    /// </summary>
    /// <param name="entity">Entidad de base de datos.</param>
    /// <returns>Objeto de dominio Restaurante.</returns>
    public static Restaurante? ToDomain(this RestauranteEntity? entity)
    {
        if (entity is null) return null;

        var domain = new Restaurante(entity.RestauranteID, entity.NombreRestaurante)
        {
            Especialidad = entity.Especialidad,
            HorarioApertura = entity.HorarioApertura,
            HorarioCierre = entity.HorarioCierre
        };

        return domain;
    }

    /// <summary>
    /// Convierte un objeto de dominio a la entidad de persistencia.
    /// </summary>
    /// <param name="domain">Objeto de dominio puro.</param>
    /// <returns>Entidad de base de datos RestauranteEntity.</returns>
    public static RestauranteEntity? ToEntity(this Restaurante? domain)
    {
        if (domain is null) return null;

        var entity = new RestauranteEntity(domain.RestauranteID, domain.NombreRestaurante)
        {
            Especialidad = domain.Especialidad,
            HorarioApertura = domain.HorarioApertura,
            HorarioCierre = domain.HorarioCierre
        };

        return entity;
    }
}
