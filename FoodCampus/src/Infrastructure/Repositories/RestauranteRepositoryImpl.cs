using System.Data;
using System.Runtime.CompilerServices;
using Microsoft.Data.SqlClient;
using FoodCampus.Core.Entities;
using FoodCampus.Core.Repositories;
using FoodCampus.Infrastructure.Data;
using FoodCampus.Infrastructure.Models.Data;
using FoodCampus.Infrastructure.Mappers;

namespace FoodCampus.Infrastructure.Repositories;

/// <summary>
/// Implementación concreta de IRestauranteRepository optimizada para Native AOT (.NET 10).
/// Utiliza SqlDataReader y mapeo manual para evitar la reflexión.
/// </summary>
/// <param name="dbConnectionFactory">Factoría inyectada para gestionar el ciclo de vida de las conexiones.</param>
public class RestauranteRepositoryImpl(IDbConnectionFactory dbConnectionFactory) : IRestauranteRepository
{
    private readonly IDbConnectionFactory _dbConnectionFactory = dbConnectionFactory;

    /// <summary>
    /// Recupera todos los restaurantes utilizando streaming asíncrono y mapeo manual.
    /// </summary>
    public async IAsyncEnumerable<Restaurante> GetAllAsync([EnumeratorCancellation] CancellationToken ct = default)
    {
        using var connection = (SqlConnection)_dbConnectionFactory.CreateConnection();
        await connection.OpenAsync(ct);

        const string sql = "SELECT RestauranteID, NombreRestaurante, Especialidad, HorarioApertura, HorarioCierre FROM Restaurante";
        using var command = new SqlCommand(sql, connection);
        using var reader = await command.ExecuteReaderAsync(ct);

        while (await reader.ReadAsync(ct))
        {
            var entity = MapReaderToEntity(reader);
            yield return entity.ToDomain()!;
        }
    }

    /// <summary>
    /// Obtiene un restaurante por ID mediante consulta directa parametrizada.
    /// </summary>
    public async Task<Restaurante?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        using var connection = (SqlConnection)_dbConnectionFactory.CreateConnection();
        await connection.OpenAsync(ct);

        const string sql = "SELECT RestauranteID, NombreRestaurante, Especialidad, HorarioApertura, HorarioCierre FROM Restaurante WHERE RestauranteID = @id";
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", id);

        using var reader = await command.ExecuteReaderAsync(ct);
        if (await reader.ReadAsync(ct))
        {
            return MapReaderToEntity(reader).ToDomain();
        }

        return null;
    }

    /// <summary>
    /// Realiza una búsqueda parametrizada basada en RestauranteFilter sin expresiones dinámicas.
    /// </summary>
    public async IAsyncEnumerable<Restaurante> FindAsync(RestauranteFilter filter, [EnumeratorCancellation] CancellationToken ct = default)
    {
        using var connection = (SqlConnection)_dbConnectionFactory.CreateConnection();
        await connection.OpenAsync(ct);

        var sql = "SELECT RestauranteID, NombreRestaurante, Especialidad, HorarioApertura, HorarioCierre FROM Restaurante WHERE 1=1";
        using var command = new SqlCommand();
        command.Connection = connection;

        if (!string.IsNullOrWhiteSpace(filter.Nombre))
        {
            sql += " AND NombreRestaurante LIKE @nombre";
            command.Parameters.AddWithValue("@nombre", $"%{filter.Nombre}%");
        }

        if (!string.IsNullOrWhiteSpace(filter.Especialidad))
        {
            sql += " AND Especialidad = @especialidad";
            command.Parameters.AddWithValue("@especialidad", filter.Especialidad);
        }

        command.CommandText = sql;
        using var reader = await command.ExecuteReaderAsync(ct);

        while (await reader.ReadAsync(ct))
        {
            var entity = MapReaderToEntity(reader);
            yield return entity.ToDomain()!;
        }
    }

    /// <summary>
    /// Inserta un nuevo restaurante y recupera el ID generado.
    /// </summary>
    public async Task<int> AddAsync(Restaurante restaurante, CancellationToken ct = default)
    {
        using var connection = (SqlConnection)_dbConnectionFactory.CreateConnection();
        await connection.OpenAsync(ct);

        const string sql = @"
            INSERT INTO Restaurante (NombreRestaurante, Especialidad, HorarioApertura, HorarioCierre)
            VALUES (@nombre, @especialidad, @apertura, @cierre);
            SELECT SCOPE_IDENTITY();";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@nombre", restaurante.NombreRestaurante);
        command.Parameters.AddWithValue("@especialidad", (object?)restaurante.Especialidad ?? DBNull.Value);
        command.Parameters.AddWithValue("@apertura", (object?)restaurante.HorarioApertura ?? DBNull.Value);
        command.Parameters.AddWithValue("@cierre", (object?)restaurante.HorarioCierre ?? DBNull.Value);

        return Convert.ToInt32(await command.ExecuteScalarAsync(ct));
    }

    /// <summary>
    /// Actualiza un restaurante existente en la base de datos.
    /// </summary>
    public async Task<bool> UpdateAsync(Restaurante restaurante, CancellationToken ct = default)
    {
        using var connection = (SqlConnection)_dbConnectionFactory.CreateConnection();
        await connection.OpenAsync(ct);

        const string sql = @"
            UPDATE Restaurante 
            SET NombreRestaurante = @nombre, 
                Especialidad = @especialidad, 
                HorarioApertura = @apertura, 
                HorarioCierre = @cierre
            WHERE RestauranteID = @id";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", restaurante.RestauranteID);
        command.Parameters.AddWithValue("@nombre", restaurante.NombreRestaurante);
        command.Parameters.AddWithValue("@especialidad", (object?)restaurante.Especialidad ?? DBNull.Value);
        command.Parameters.AddWithValue("@apertura", (object?)restaurante.HorarioApertura ?? DBNull.Value);
        command.Parameters.AddWithValue("@cierre", (object?)restaurante.HorarioCierre ?? DBNull.Value);

        return await command.ExecuteNonQueryAsync(ct) > 0;
    }

    /// <summary>
    /// Realiza una actualización atómica de la especialidad.
    /// </summary>
    public async Task<bool> UpdateSpecialtyAsync(int id, string nuevaEspecialidad, CancellationToken ct = default)
    {
        using var connection = (SqlConnection)_dbConnectionFactory.CreateConnection();
        await connection.OpenAsync(ct);

        const string sql = "UPDATE Restaurante SET Especialidad = @especialidad WHERE RestauranteID = @id";
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", id);
        command.Parameters.AddWithValue("@especialidad", nuevaEspecialidad);

        return await command.ExecuteNonQueryAsync(ct) > 0;
    }

    /// <summary>
    /// Obtiene la cantidad total de restaurantes registrados.
    /// </summary>
    public async Task<int> GetCountAsync(CancellationToken ct = default)
    {
        using var connection = (SqlConnection)_dbConnectionFactory.CreateConnection();
        await connection.OpenAsync(ct);

        const string sql = "SELECT COUNT(*) FROM Restaurante";
        using var command = new SqlCommand(sql, connection);

        return (int)await command.ExecuteScalarAsync(ct);
    }

    /// <summary>
    /// Elimina el restaurante más antiguo (basado en el ID más pequeño) y sus pedidos asociados.
    /// </summary>
    public async Task<bool> DeleteOldestAsync(CancellationToken ct = default)
    {
        using var connection = (SqlConnection)_dbConnectionFactory.CreateConnection();
        await connection.OpenAsync(ct);

        // Primero obtenemos el ID más viejo
        const string sqlGetOldest = "SELECT MIN(RestauranteID) FROM Restaurante";
        using var cmdGet = new SqlCommand(sqlGetOldest, connection);
        object result = await cmdGet.ExecuteScalarAsync(ct);

        if (result == null || result == DBNull.Value) return false;

        int oldestId = (int)result;

        // Borramos en orden de dependencia para evitar conflictos de integridad referencial
        // 1. Detalles de pedidos de ese restaurante
        // 2. Pedidos de ese restaurante
        // 3. El restaurante
        const string sqlDelete = @"
            DELETE FROM DetallePedido WHERE PedidoID IN (SELECT PedidoID FROM Pedido WHERE RestauranteID = @id);
            DELETE FROM Pedido WHERE RestauranteID = @id;
            DELETE FROM Restaurante WHERE RestauranteID = @id;";

        using var command = new SqlCommand(sqlDelete, connection);
        command.Parameters.AddWithValue("@id", oldestId);

        return await command.ExecuteNonQueryAsync(ct) > 0;
    }

    /// <summary>
    /// Mapeo manual ultra-rápido de SqlDataReader a RestauranteEntity.
    /// Sin reflexión, totalmente compatible con Native AOT.
    /// </summary>
    private static RestauranteEntity MapReaderToEntity(SqlDataReader reader)
    {
        var id = reader.GetInt32(0);
        var nombre = reader.GetString(1);
        
        var entity = new RestauranteEntity(id, nombre)
        {
            Especialidad = reader.IsDBNull(2) ? null : reader.GetString(2),
            HorarioApertura = MapSqlTime(reader, 3),
            HorarioCierre = MapSqlTime(reader, 4)
        };

        return entity;
    }

    /// <summary>
    /// Método auxiliar para manejar tipos TIME (TimeSpan) o DATETIME en SQL Server.
    /// </summary>
    private static DateTime? MapSqlTime(SqlDataReader reader, int index)
    {
        if (reader.IsDBNull(index)) return null;

        object val = reader.GetValue(index);

        if (val is TimeSpan ts)
        {
            // Convertir TimeSpan a DateTime (usando la fecha base 0001-01-01)
            return DateTime.MinValue.Add(ts);
        }

        return (DateTime)val;
    }
}
