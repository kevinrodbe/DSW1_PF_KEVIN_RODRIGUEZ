using Microsoft.Data.SqlClient;
using DSW1_PF_KEVIN_RODRIGUEZ.Models;
using DSW1_PF_KEVIN_RODRIGUEZ.Models.Requests;

namespace DSW1_PF_KEVIN_RODRIGUEZ.Repositories;

public class DebtRepository(IConfiguration configuration) : BaseRepository(configuration), IDebtRepository
{
    private const string Select = """
        SELECT d.Id, d.StallId, s.Code, d.MemberId,
               CASE WHEN d.MemberId IS NULL THEN N'Asociación' ELSE CONCAT(m.FirstName, ' ', m.LastName) END,
               d.ConceptId, c.Name, d.Amount, d.Description, d.IssuedAt, d.DueDate, d.Status,
               p.Id, p.PaidAt
        FROM Debts d
        INNER JOIN Stalls s ON s.Id = d.StallId
        INNER JOIN ChargeConcepts c ON c.Id = d.ConceptId
        LEFT JOIN Members m ON m.Id = d.MemberId
        LEFT JOIN PaymentDetails pd ON pd.DebtId = d.Id
        LEFT JOIN Payments p ON p.Id = pd.PaymentId
        """;

    public async Task<List<Debt>> GetAllAsync(DebtFilter filter)
    {
        await using var connection = await OpenConnectionAsync();
        await using var command = new SqlCommand(Select + """

            WHERE (@memberId IS NULL OR d.MemberId = @memberId)
              AND (@stallId IS NULL OR d.StallId = @stallId)
              AND (@conceptId IS NULL OR d.ConceptId = @conceptId)
              AND (@status IS NULL OR d.Status = @status)
            ORDER BY d.IssuedAt DESC, d.Id DESC
            """, connection);
        command.Parameters.AddWithValue("@memberId", ToDb(filter.MemberId));
        command.Parameters.AddWithValue("@stallId", ToDb(filter.StallId));
        command.Parameters.AddWithValue("@conceptId", ToDb(filter.ConceptId));
        command.Parameters.AddWithValue("@status", ToDb(filter.Status?.ToString()));
        await using var reader = await command.ExecuteReaderAsync();
        var debts = new List<Debt>();
        while (await reader.ReadAsync())
        {
            debts.Add(Map(reader));
        }
        return debts;
    }

    public async Task<Debt?> GetByIdAsync(int id)
    {
        await using var connection = await OpenConnectionAsync();
        await using var command = new SqlCommand(Select + " WHERE d.Id = @id", connection);
        command.Parameters.AddWithValue("@id", id);
        await using var reader = await command.ExecuteReaderAsync();
        return await reader.ReadAsync() ? Map(reader) : null;
    }

    public async Task<int?> CreateAsync(IReadOnlyCollection<int> stallIds, IReadOnlyCollection<DebtItemRequest> items, DateTime? dueDate, string? description)
    {
        await using var connection = await OpenConnectionAsync();
        await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync();
        var issuedAt = DateTime.Now;
        var created = 0;

        foreach (var item in items)
        {
            await using var command = new SqlCommand("""
                INSERT INTO Debts (StallId, MemberId, ConceptId, Amount, Description, IssuedAt, DueDate)
                SELECT s.Id, s.MemberId, c.Id, COALESCE(@amount, c.DefaultAmount), @description, @issuedAt, @dueDate
                FROM Stalls s
                INNER JOIN ChargeConcepts c ON c.Id = @conceptId AND c.IsActive = 1
                WHERE s.Id IN (SELECT CAST(value AS INT) FROM STRING_SPLIT(@stallIds, ','))
                """, connection, transaction);
            command.Parameters.AddWithValue("@amount", ToDb(item.Amount));
            command.Parameters.AddWithValue("@description", ToDb(description));
            command.Parameters.AddWithValue("@issuedAt", issuedAt);
            command.Parameters.AddWithValue("@dueDate", ToDb(dueDate?.Date));
            command.Parameters.AddWithValue("@conceptId", item.ConceptId);
            command.Parameters.AddWithValue("@stallIds", string.Join(',', stallIds));

            var affected = await command.ExecuteNonQueryAsync();
            if (affected != stallIds.Count)
            {
                await transaction.RollbackAsync();
                return null;
            }
            created += affected;
        }

        await transaction.CommitAsync();
        return created;
    }

    private static Debt Map(SqlDataReader reader) => new()
    {
        Id = reader.GetInt32(0),
        StallId = reader.GetInt32(1),
        StallCode = reader.GetString(2),
        MemberId = reader.IsDBNull(3) ? null : reader.GetInt32(3),
        OwnerName = reader.GetString(4),
        ConceptId = reader.GetInt32(5),
        ConceptName = reader.GetString(6),
        Amount = reader.GetDecimal(7),
        Description = GetNullableString(reader, 8),
        IssuedAt = reader.GetDateTime(9),
        DueDate = reader.IsDBNull(10) ? null : reader.GetDateTime(10),
        Status = Enum.Parse<DebtStatus>(reader.GetString(11)),
        PaymentId = reader.IsDBNull(12) ? null : reader.GetInt32(12),
        PaidAt = reader.IsDBNull(13) ? null : reader.GetDateTime(13)
    };
}
