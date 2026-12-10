namespace DSW1_PF_KEVIN_RODRIGUEZ.Models;

public class MemberReport
{
    public int MemberId { get; set; }
    public string DocumentNumber { get; set; } = "";
    public string FullName { get; set; } = "";
    public decimal TotalPending { get; set; }
    public decimal TotalPaid { get; set; }
    public List<MemberReportStall> Stalls { get; set; } = [];
    public List<MemberReportDebt> PendingDebts { get; set; } = [];
    public List<MemberReportDebt> PaidDebts { get; set; } = [];
}

public class MemberReportStall
{
    public int Id { get; set; }
    public string Code { get; set; } = "";
    public string Description { get; set; } = "";
}

public class MemberReportDebt
{
    public int Id { get; set; }
    public string StallCode { get; set; } = "";
    public string ConceptName { get; set; } = "";
    public decimal Amount { get; set; }
    public DateTime IssuedAt { get; set; }
    public DateTime? PaidAt { get; set; }
}
