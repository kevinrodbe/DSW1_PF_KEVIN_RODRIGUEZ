using Microsoft.Data.SqlClient;
using DSW1_PF_KEVIN_RODRIGUEZ.Models;
using DSW1_PF_KEVIN_RODRIGUEZ.Models.Requests;

namespace DSW1_PF_KEVIN_RODRIGUEZ.Repositories;

public class PaymentRepository(IConfiguration configuration) : BaseRepository(configuration), IPaymentRepository
{
    public async Task<Payment?> CreateAsync(IReadOnlyCollection<int> debtIds, string? notes)
    {
        await using var connection = await OpenConnectionAsync();
        await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync();

        var items = new List<PaymentItem>();
        await using (var command = new SqlCommand("""
            UPDATE Debts SET Status = 'Paid'
            OUTPUT INSERTED.Id, INSERTED.Amount
            WHERE Status = 'Pending' AND Id IN (SELECT CAST(value AS INT) FROM STRING_SPLIT(@debtIds, ','))
            """, connection, transaction))
        {
            command.Parameters.AddWithValue("@debtIds", string.Join(',', debtIds));
            await using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                items.Add(new PaymentItem(reader.GetInt32(0), reader.GetDecimal(1)));
            }
        }

        if (items.Count != debtIds.Count)
        {
            await transaction.RollbackAsync();
            return null;
        }

        var payment = new Payment
        {
            PaidAt = DateTime.Now,
            TotalAmount = items.Sum(item => item.Amount),
            Notes = notes,
            Items = items
        };

        await using (var command = new SqlCommand(
            "INSERT INTO Payments (PaidAt, TotalAmount, Notes) OUTPUT INSERTED.Id VALUES (@paidAt, @totalAmount, @notes)",
            connection, transaction))
        {
            command.Parameters.AddWithValue("@paidAt", payment.PaidAt);
            command.Parameters.AddWithValue("@totalAmount", payment.TotalAmount);
            command.Parameters.AddWithValue("@notes", ToDb(notes));
            payment.Id = (int)(await command.ExecuteScalarAsync())!;
        }

        foreach (var item in items)
        {
            await using var command = new SqlCommand(
                "INSERT INTO PaymentDetails (PaymentId, DebtId, Amount) VALUES (@paymentId, @debtId, @amount)",
                connection, transaction);
            command.Parameters.AddWithValue("@paymentId", payment.Id);
            command.Parameters.AddWithValue("@debtId", item.DebtId);
            command.Parameters.AddWithValue("@amount", item.Amount);
            await command.ExecuteNonQueryAsync();
        }

        await transaction.CommitAsync();
        return payment;
    }
}
