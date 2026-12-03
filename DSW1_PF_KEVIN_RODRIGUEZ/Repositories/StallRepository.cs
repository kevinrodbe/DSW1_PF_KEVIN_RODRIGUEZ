using Microsoft.Data.SqlClient;
using DSW1_PF_KEVIN_RODRIGUEZ.Models;
using DSW1_PF_KEVIN_RODRIGUEZ.Models.Requests;

namespace DSW1_PF_KEVIN_RODRIGUEZ.Repositories;

public class StallRepository(IConfiguration configuration) : BaseRepository(configuration), IStallRepository
{
    private const string Select = """
        SELECT s.Id, s.Code, s.Description, s.OwnerType, s.MemberId,
               CASE WHEN s.MemberId IS NULL THEN N'Asociación' ELSE CONCAT(m.FirstName, ' ', m.LastName) END,
               s.RowVersion
        FROM Stalls s
        LEFT JOIN Members m ON m.Id = s.MemberId
        """;

    public async Task<List<Stall>> GetAllAsync(int? memberId)
    {
        await using var connection = await OpenConnectionAsync();
        await using var command = new SqlCommand(
            Select + " WHERE @memberId IS NULL OR s.MemberId = @memberId ORDER BY s.Code", connection);
        command.Parameters.AddWithValue("@memberId", ToDb(memberId));
        await using var reader = await command.ExecuteReaderAsync();
        var stalls = new List<Stall>();
        while (await reader.ReadAsync())
        {
            stalls.Add(Map(reader));
        }
        return stalls;
    }

    public async Task<Stall?> GetByIdAsync(int id)
    {
        await using var connection = await OpenConnectionAsync();
        await using var command = new SqlCommand(Select + " WHERE s.Id = @id", connection);
        command.Parameters.AddWithValue("@id", id);
        await using var reader = await command.ExecuteReaderAsync();
        return await reader.ReadAsync() ? Map(reader) : null;
    }

    public async Task<int> CreateAsync(StallRequest request)
    {
        await using var connection = await OpenConnectionAsync();
        await using var command = new SqlCommand(
            "INSERT INTO Stalls (Code, Description, OwnerType, MemberId) OUTPUT INSERTED.Id VALUES (@code, @description, @ownerType, @memberId)",
            connection);
        AddParameters(command, request);
        return (int)(await command.ExecuteScalarAsync())!;
    }

    public async Task<bool> UpdateAsync(int id, StallRequest request)
    {
        await using var connection = await OpenConnectionAsync();
        await using var command = new SqlCommand(
            "UPDATE Stalls SET Code = @code, Description = @description, OwnerType = @ownerType, MemberId = @memberId WHERE Id = @id AND RowVersion = @rowVersion",
            connection);
        AddParameters(command, request);
        command.Parameters.AddWithValue("@id", id);
        command.Parameters.AddWithValue("@rowVersion", request.RowVersion);
        return await command.ExecuteNonQueryAsync() == 1;
    }

    private static void AddParameters(SqlCommand command, StallRequest request)
    {
        command.Parameters.AddWithValue("@code", request.Code.Trim().ToUpperInvariant());
        command.Parameters.AddWithValue("@description", ToDb(request.Description));
        command.Parameters.AddWithValue("@ownerType", request.OwnerType.ToString());
        command.Parameters.AddWithValue("@memberId", ToDb(request.MemberId));
    }

    private static Stall Map(SqlDataReader reader) => new()
    {
        Id = reader.GetInt32(0),
        Code = reader.GetString(1),
        Description = GetNullableString(reader, 2),
        OwnerType = Enum.Parse<OwnerType>(reader.GetString(3)),
        MemberId = reader.IsDBNull(4) ? null : reader.GetInt32(4),
        OwnerName = reader.GetString(5),
        RowVersion = (byte[])reader[6]
    };
}
