using Microsoft.Data.SqlClient;
using DSW1_PF_KEVIN_RODRIGUEZ.Models;
using DSW1_PF_KEVIN_RODRIGUEZ.Models.Requests;

namespace DSW1_PF_KEVIN_RODRIGUEZ.Repositories;

public class MemberRepository(IConfiguration configuration) : BaseRepository(configuration), IMemberRepository
{
    private const string Select =
        "SELECT Id, DocumentNumber, FirstName, LastName, Phone, Email, Address, IsActive, RowVersion FROM Members";

    public async Task<List<Member>> GetAllAsync(string? search)
    {
        await using var connection = await OpenConnectionAsync();
        await using var command = new SqlCommand(
            Select + " WHERE @search IS NULL OR DocumentNumber LIKE @search OR CONCAT(FirstName, ' ', LastName) LIKE @search ORDER BY LastName, FirstName",
            connection);
        command.Parameters.AddWithValue("@search", ToDb(string.IsNullOrWhiteSpace(search) ? null : $"%{search.Trim()}%"));
        await using var reader = await command.ExecuteReaderAsync();
        var members = new List<Member>();
        while (await reader.ReadAsync())
        {
            members.Add(Map(reader));
        }
        return members;
    }

    public async Task<Member?> GetByIdAsync(int id)
    {
        await using var connection = await OpenConnectionAsync();
        await using var command = new SqlCommand(Select + " WHERE Id = @id", connection);
        command.Parameters.AddWithValue("@id", id);
        await using var reader = await command.ExecuteReaderAsync();
        return await reader.ReadAsync() ? Map(reader) : null;
    }

    public async Task<int> CreateAsync(MemberRequest request)
    {
        await using var connection = await OpenConnectionAsync();
        await using var command = new SqlCommand(
            "INSERT INTO Members (DocumentNumber, FirstName, LastName, Phone, Email, Address, IsActive) OUTPUT INSERTED.Id VALUES (@documentNumber, @firstName, @lastName, @phone, @email, @address, @isActive)",
            connection);
        AddParameters(command, request);
        return (int)(await command.ExecuteScalarAsync())!;
    }

    public async Task<bool> UpdateAsync(int id, MemberRequest request)
    {
        await using var connection = await OpenConnectionAsync();
        await using var command = new SqlCommand(
            "UPDATE Members SET DocumentNumber = @documentNumber, FirstName = @firstName, LastName = @lastName, Phone = @phone, Email = @email, Address = @address, IsActive = @isActive WHERE Id = @id AND RowVersion = @rowVersion",
            connection);
        AddParameters(command, request);
        command.Parameters.AddWithValue("@id", id);
        command.Parameters.AddWithValue("@rowVersion", request.RowVersion);
        return await command.ExecuteNonQueryAsync() == 1;
    }

    private static void AddParameters(SqlCommand command, MemberRequest request)
    {
        command.Parameters.AddWithValue("@documentNumber", request.DocumentNumber.Trim());
        command.Parameters.AddWithValue("@firstName", request.FirstName.Trim());
        command.Parameters.AddWithValue("@lastName", request.LastName.Trim());
        command.Parameters.AddWithValue("@phone", ToDb(request.Phone));
        command.Parameters.AddWithValue("@email", ToDb(request.Email));
        command.Parameters.AddWithValue("@address", ToDb(request.Address));
        command.Parameters.AddWithValue("@isActive", request.IsActive);
    }

    private static Member Map(SqlDataReader reader) => new()
    {
        Id = reader.GetInt32(0),
        DocumentNumber = reader.GetString(1),
        FirstName = reader.GetString(2),
        LastName = reader.GetString(3),
        Phone = GetNullableString(reader, 4),
        Email = GetNullableString(reader, 5),
        Address = GetNullableString(reader, 6),
        IsActive = reader.GetBoolean(7),
        RowVersion = (byte[])reader[8]
    };
}
