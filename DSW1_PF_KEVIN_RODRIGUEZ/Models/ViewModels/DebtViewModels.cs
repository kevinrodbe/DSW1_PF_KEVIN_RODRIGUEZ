using System.ComponentModel.DataAnnotations;
using DSW1_PF_KEVIN_RODRIGUEZ.Models.Requests;

namespace DSW1_PF_KEVIN_RODRIGUEZ.Models.ViewModels;

public class DebtIndexViewModel
{
    public DebtFilter Filter { get; set; } = new();
    public List<Debt> Debts { get; set; } = [];
    public List<Member> Members { get; set; } = [];
    public List<Stall> Stalls { get; set; } = [];
}

public class ConceptSelection
{
    public int ConceptId { get; set; }
    public bool Selected { get; set; }
    public decimal? Amount { get; set; }
}

public class GenerateDebtsViewModel
{
    public List<int> StallIds { get; set; } = [];
    public List<ConceptSelection> Concepts { get; set; } = [];

    [Display(Name = "Vencimiento")]
    [DataType(DataType.Date)]
    public DateTime? DueDate { get; set; }

    [Display(Name = "Descripción"), StringLength(200)]
    public string? Description { get; set; }

    public List<Stall> AvailableStalls { get; set; } = [];
    public List<ChargeConcept> AvailableConcepts { get; set; } = [];
}
