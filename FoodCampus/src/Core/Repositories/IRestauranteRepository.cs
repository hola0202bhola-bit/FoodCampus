using FoodCampus.Core.Entities;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace FoodCampus.Core.Repositories;

/// <summary>
/// Contrato de repositorio para la gestión de restaurantes.
/// Abstracción de persistencia diseñada para alto rendimiento en .NET 10.
/// </summary>
public interface IRestauranteRepository
{
    /// <summary>
    /// Obtiene todos los restaurantes registrados mediante streaming asíncrono.
    /// Ideal para procesar grandes volúmenes de datos con bajo consumo de memoria.
    /// </summary>
    /// <param name="ct">Token para la cancelación de la operación.</param>
    /// <returns>Flujo asíncrono de objetos de dominio Restaurante.</returns>
    IAsyncEnumerable<Restaurante> GetAllAsync(CancellationToken ct = default);

    /// <summary>
    /// Busca un restaurante por su identificador único de base de datos.
    /// </summary>
    /// <param name="id">ID correlativo del restaurante.</param>
    /// <param name="ct">Token de cancelación.</param>
    /// <returns>El objeto Restaurante si existe; de lo contrario, null.</returns>
    Task<Restaurante?> GetByIdAsync(int id, CancellationToken ct = default);

    /// <summary>
    /// Busca restaurantes que cumplan con los criterios especificados en el filtro.
    /// </summary>
    /// <param name="filter">Criterios de búsqueda (Nombre, Especialidad, Horario).</param>
    /// <param name="ct">Token de cancelación.</param>
    /// <returns>Flujo asíncrono de restaurantes que coinciden con el filtro.</returns>
    IAsyncEnumerable<Restaurante> FindAsync(RestauranteFilter filter, CancellationToken ct = default);

    /// <summary>
    /// Persiste un nuevo restaurante en la capa de datos.
    /// </summary>
    /// <param name="restaurante">Objeto de dominio a insertar.</param>
    /// <param name="ct">Token de cancelación.</param>
    /// <returns>El ID generado para el nuevo registro.</returns>
    Task<int> AddAsync(Restaurante restaurante, CancellationToken ct = default);

    /// <summary>
    /// Actualiza la información completa de un restaurante existente.
    /// </summary>
    /// <param name="restaurante">Objeto de dominio con los cambios.</param>
    /// <param name="ct">Token de cancelación.</param>
    /// <returns>Verdadero si la actualización fue exitosa.</returns>
    Task<bool> UpdateAsync(Restaurante restaurante, CancellationToken ct = default);

    /// <summary>
    /// Realiza una actualización atómica de la especialidad del restaurante.
    /// </summary>
    /// <param name="id">ID del restaurante.</param>
    /// <param name="nuevaEspecialidad">Cadena con el nuevo valor de especialidad.</param>
    /// <param name="ct">Token de cancelación.</param>
    /// <returns>Verdadero si se realizó el cambio.</returns>
    Task<bool> UpdateSpecialtyAsync(int id, string nuevaEspecialidad, CancellationToken ct = default);

    /// <summary>
    /// Obtiene la cantidad total de restaurantes registrados.
    /// </summary>
    Task<int> GetCountAsync(CancellationToken ct = default);

    /// <summary>
    /// Elimina el restaurante más antiguo (basado en RestauranteID).
    /// </summary>
    Task<bool> DeleteOldestAsync(CancellationToken ct = default);
}
