using System.ComponentModel.DataAnnotations;

namespace DSW1_PF_KEVIN_RODRIGUEZ.Models.Requests;

public class DebtItemRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "El concepto es obligatorio")]
    public int ConceptId { get; set; }

    [Range(typeof(decimal), "0.01", "99999999.99", ParseLimitsInInvariantCulture = true, ErrorMessage = "El importe debe ser mayor a 0")]
    public decimal? Amount { get; set; }
}

public class DebtRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "El puesto es obligatorio")]
    public int StallId { get; set; }

    [Required, MinLength(1, ErrorMessage = "Seleccione al menos un concepto")]
    public List<DebtItemRequest> Items { get; set; } = [];

    public DateTime? DueDate { get; set; }

    [StringLength(200)]
    public string? Description { get; set; }
}

public class BulkDebtRequest
{
    [Required, MinLength(1, ErrorMessage = "Seleccione al menos un puesto")]
    public List<int> StallIds { get; set; } = [];

    [Required, MinLength(1, ErrorMessage = "Seleccione al menos un concepto")]
    public List<DebtItemRequest> Items { get; set; } = [];

    public DateTime? DueDate { get; set; }

    [StringLength(200)]
    public string? Description { get; set; }
}
