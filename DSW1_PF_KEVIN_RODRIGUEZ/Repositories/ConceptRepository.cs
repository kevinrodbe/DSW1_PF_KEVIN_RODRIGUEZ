using Microsoft.Data.SqlClient;
using DSW1_PF_KEVIN_RODRIGUEZ.Models;
using DSW1_PF_KEVIN_RODRIGUEZ.Models.Requests;

namespace DSW1_PF_KEVIN_RODRIGUEZ.Repositories;

public class ConceptRepository(IConfiguration configuration) : BaseRepository(configuration), IConceptRepository
{
    private const string Select =
        "SELECT Id, Name, Description, DefaultAmount, IsActive, RowVersion FROM ChargeConcepts";

    public async Task<List<ChargeConcept>> GetAllAsync(bool onlyActive)
    {
        await using var connection = await OpenConnectionAsync();
        await using var command = new SqlCommand(
            Select + " WHERE @onlyActive = 0 OR IsActive = 1 ORDER BY Name", connection);
        command.Parameters.AddWithValue("@onlyActive", onlyActive);
        await using var reader = await command.ExecuteReaderAsync();
        var concepts = new List<ChargeConcept>();
        while (await reader.ReadAsync())
        {
            concepts.Add(Map(reader));
        }
        return concepts;
    }

    public async Task<ChargeConcept?> GetByIdAsync(int id)
    {
        await using var connection = await OpenConnectionAsync();
        await using var command = new SqlCommand(Select + " WHERE Id = @id", connection);
        command.Parameters.AddWithValue("@id", id);
        await using var reader = await command.ExecuteReaderAsync();
        return await reader.ReadAsync() ? Map(reader) : null;
    }

    public async Task<int> CreateAsync(ConceptRequest request)
    {
        await using var connection = await OpenConnectionAsync();
        await using var command = new SqlCommand(
            "INSERT INTO ChargeConcepts (Name, Description, DefaultAmount, IsActive) OUTPUT INSERTED.Id VALUES (@name, @description, @defaultAmount, @isActive)",
            connection);
        AddParameters(command, request);
        return (int)(await command.ExecuteScalarAsync())!;
    }

    public async Task<bool> UpdateAsync(int id, ConceptRequest request)
    {
        await using var connection = await OpenConnectionAsync();
        await using var command = new SqlCommand(
            "UPDATE ChargeConcepts SET Name = @name, Description = @description, DefaultAmount = @defaultAmount, IsActive = @isActive WHERE Id = @id AND RowVersion = @rowVersion",
            connection);
        AddParameters(command, request);
        command.Parameters.AddWithValue("@id", id);
        command.Parameters.AddWithValue("@rowVersion", request.RowVersion);
        return await command.ExecuteNonQueryAsync() == 1;
    }

    private static void AddParameters(SqlCommand command, ConceptRequest request)
    {
        command.Parameters.AddWithValue("@name", request.Name.Trim());
        command.Parameters.AddWithValue("@description", ToDb(request.Description));
        command.Parameters.AddWithValue("@defaultAmount", request.DefaultAmount);
        command.Parameters.AddWithValue("@isActive", request.IsActive);
    }

    private static ChargeConcept Map(SqlDataReader reader) => new()
    {
        Id = reader.GetInt32(0),
        Name = reader.GetString(1),
        Description = GetNullableString(reader, 2),
        DefaultAmount = reader.GetDecimal(3),
        IsActive = reader.GetBoolean(4),
        RowVersion = (byte[])reader[5]
    };
}
