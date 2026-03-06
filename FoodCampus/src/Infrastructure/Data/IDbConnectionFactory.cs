using System.Data;

namespace FoodCampus.Infrastructure.Data;

/// <summary>
/// Define el contrato para la creación de conexiones a la base de datos.
/// </summary>
public interface IDbConnectionFactory
{
    /// <summary>
    /// Crea y devuelve una nueva instancia de IDbConnection.
    /// </summary>
    IDbConnection CreateConnection();
}
