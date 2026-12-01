using Microsoft.Data.SqlClient;
using DSW1_PF_KEVIN_RODRIGUEZ.Models;
using DSW1_PF_KEVIN_RODRIGUEZ.Models.Requests;

namespace DSW1_PF_KEVIN_RODRIGUEZ.Repositories;

public abstract class BaseRepository
{
    private readonly string _connectionString;

    protected BaseRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("BD")
            ?? throw new InvalidOperationException("Falta la cadena de conexión 'BD'");
    }

    protected async Task<SqlConnection> OpenConnectionAsync()
    {
        var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();
        return connection;
    }

    protected static object ToDb(object? value) => value ?? DBNull.Value;

    protected static string? GetNullableString(SqlDataReader reader, int index) =>
        reader.IsDBNull(index) ? null : reader.GetString(index);
}
