namespace DSW1_PF_KEVIN_RODRIGUEZ.Models.Requests;

public class DebtFilter
{
    public int? MemberId { get; set; }
    public int? StallId { get; set; }
    public int? ConceptId { get; set; }
    public DebtStatus? Status { get; set; }
}
