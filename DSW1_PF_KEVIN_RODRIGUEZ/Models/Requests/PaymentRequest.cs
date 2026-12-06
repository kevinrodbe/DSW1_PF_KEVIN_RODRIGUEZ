using System.ComponentModel.DataAnnotations;

namespace DSW1_PF_KEVIN_RODRIGUEZ.Models.Requests;

public class PaymentRequest
{
    [Required, MinLength(1, ErrorMessage = "Seleccione al menos una deuda")]
    public List<int> DebtIds { get; set; } = [];

    [StringLength(200)]
    public string? Notes { get; set; }
}
