namespace DSW1_PF_KEVIN_RODRIGUEZ.Models;

public class Payment
{
    public int Id { get; set; }
    public DateTime PaidAt { get; set; }
    public decimal TotalAmount { get; set; }
    public string? Notes { get; set; }
    public List<PaymentItem> Items { get; set; } = [];
}

public record PaymentItem(int DebtId, decimal Amount);
