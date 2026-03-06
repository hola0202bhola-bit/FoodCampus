using Microsoft.Data.SqlClient;
using System.Data;

namespace FoodCampus.Infrastructure.Data;

/// <summary>
/// Factoría de conexiones para SQL Server utilizando el driver oficial de .NET 10.
/// </summary>
/// <param name="connectionString">Cadena de conexión inyectada.</param>
public class SqlConnectionFactory(string connectionString) : IDbConnectionFactory
{
    // Validación moderna de C# 14 en el constructor/propiedad
    public string ConnectionString 
    { 
        get => field; 
        init => field = !string.IsNullOrWhiteSpace(value) 
            ? value 
            : throw new ArgumentException("La cadena de conexión no puede estar vacía."); 
    } = connectionString;

    /// <summary>
    /// Crea una nueva conexión a SQL Server optimizada para el entorno.
    /// </summary>
    public IDbConnection CreateConnection()
    {
        return new SqlConnection(ConnectionString);
    }
}
