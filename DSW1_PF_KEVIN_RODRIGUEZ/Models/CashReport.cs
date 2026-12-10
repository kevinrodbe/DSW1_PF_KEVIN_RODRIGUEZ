namespace DSW1_PF_KEVIN_RODRIGUEZ.Models;

public class CashReport
{
    public DateTime From { get; set; }
    public DateTime To { get; set; }
    public decimal TotalAmount { get; set; }
    public int PaymentCount { get; set; }
    public List<CashReportItem> Items { get; set; } = [];
}

public class CashReportItem
{
    public int PaymentId { get; set; }
    public DateTime PaidAt { get; set; }
    public int DebtId { get; set; }
    public string StallCode { get; set; } = "";
    public string OwnerName { get; set; } = "";
    public string ConceptName { get; set; } = "";
    public decimal Amount { get; set; }
}
