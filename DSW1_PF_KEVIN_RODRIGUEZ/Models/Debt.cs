namespace DSW1_PF_KEVIN_RODRIGUEZ.Models;

public class Debt
{
    public int Id { get; set; }
    public int StallId { get; set; }
    public string StallCode { get; set; } = "";
    public int? MemberId { get; set; }
    public string OwnerName { get; set; } = "";
    public int ConceptId { get; set; }
    public string ConceptName { get; set; } = "";
    public decimal Amount { get; set; }
    public string? Description { get; set; }
    public DateTime IssuedAt { get; set; }
    public DateTime? DueDate { get; set; }
    public DebtStatus Status { get; set; }
    public int? PaymentId { get; set; }
    public DateTime? PaidAt { get; set; }
}
