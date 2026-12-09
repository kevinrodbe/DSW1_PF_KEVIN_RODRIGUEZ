using System.Globalization;
using Microsoft.Data.SqlClient;
using DSW1_PF_KEVIN_RODRIGUEZ.Protos;

namespace DSW1_PF_KEVIN_RODRIGUEZ.Grpc.Repositories;

public class ReportRepository : IReportRepository
{
    private readonly string _connectionString;

    public ReportRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("BD")
            ?? throw new InvalidOperationException("Falta la cadena de conexión 'BD'");
    }

    public async Task<CashReportReply> GetCashReportAsync(DateTime from, DateTime to)
    {
        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();
        await using var command = new SqlCommand("""
            SELECT p.Id, p.PaidAt, d.Id, s.Code,
                   CASE WHEN d.MemberId IS NULL THEN N'Asociación' ELSE CONCAT(m.FirstName, ' ', m.LastName) END,
                   c.Name, pd.Amount
            FROM Payments p
            INNER JOIN PaymentDetails pd ON pd.PaymentId = p.Id
            INNER JOIN Debts d ON d.Id = pd.DebtId
            INNER JOIN Stalls s ON s.Id = d.StallId
            INNER JOIN ChargeConcepts c ON c.Id = d.ConceptId
            LEFT JOIN Members m ON m.Id = d.MemberId
            WHERE p.PaidAt >= @from AND p.PaidAt < @to
            ORDER BY p.PaidAt, p.Id, d.Id
            """, connection);
        command.Parameters.AddWithValue("@from", from.Date);
        command.Parameters.AddWithValue("@to", to.Date.AddDays(1));
        await using var reader = await command.ExecuteReaderAsync();
        var reply = new CashReportReply();
        while (await reader.ReadAsync())
        {
            reply.Items.Add(new CashReportItemReply
            {
                PaymentId = reader.GetInt32(0),
                PaidAt = FormatDate(reader.GetDateTime(1)),
                DebtId = reader.GetInt32(2),
                StallCode = reader.GetString(3),
                OwnerName = reader.GetString(4),
                ConceptName = reader.GetString(5),
                Amount = reader.GetDecimal(6).ToString(CultureInfo.InvariantCulture)
            });
        }
        return reply;
    }

    public async Task<MemberReportReply?> GetMemberReportAsync(int memberId)
    {
        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();
        await using var command = new SqlCommand("""
            SELECT Id, DocumentNumber, CONCAT(FirstName, ' ', LastName) FROM Members WHERE Id = @memberId;

            SELECT Id, Code, ISNULL(Description, '') FROM Stalls WHERE MemberId = @memberId ORDER BY Code;

            SELECT d.Id, s.Code, c.Name, d.Amount, d.IssuedAt, p.PaidAt
            FROM Debts d
            INNER JOIN Stalls s ON s.Id = d.StallId
            INNER JOIN ChargeConcepts c ON c.Id = d.ConceptId
            LEFT JOIN PaymentDetails pd ON pd.DebtId = d.Id
            LEFT JOIN Payments p ON p.Id = pd.PaymentId
            WHERE d.MemberId = @memberId
            ORDER BY s.Code, d.IssuedAt, d.Id;
            """, connection);
        command.Parameters.AddWithValue("@memberId", memberId);
        await using var reader = await command.ExecuteReaderAsync();
        if (!await reader.ReadAsync())
        {
            return null;
        }

        var reply = new MemberReportReply
        {
            MemberId = reader.GetInt32(0),
            DocumentNumber = reader.GetString(1),
            FullName = reader.GetString(2)
        };

        await reader.NextResultAsync();
        while (await reader.ReadAsync())
        {
            reply.Stalls.Add(new StallReply
            {
                Id = reader.GetInt32(0),
                Code = reader.GetString(1),
                Description = reader.GetString(2)
            });
        }

        await reader.NextResultAsync();
        while (await reader.ReadAsync())
        {
            reply.Debts.Add(new DebtReply
            {
                Id = reader.GetInt32(0),
                StallCode = reader.GetString(1),
                ConceptName = reader.GetString(2),
                Amount = reader.GetDecimal(3).ToString(CultureInfo.InvariantCulture),
                IssuedAt = FormatDate(reader.GetDateTime(4)),
                PaidAt = reader.IsDBNull(5) ? "" : FormatDate(reader.GetDateTime(5))
            });
        }
        return reply;
    }

    private static string FormatDate(DateTime value) => value.ToString("s", CultureInfo.InvariantCulture);
}
