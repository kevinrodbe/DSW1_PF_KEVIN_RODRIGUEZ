using System.ComponentModel.DataAnnotations;

namespace DSW1_PF_KEVIN_RODRIGUEZ.Models.Requests;

public class ConceptRequest
{
    [Display(Name = "Nombre")]
    [Required(ErrorMessage = "El nombre es obligatorio"), StringLength(80)]
    public string Name { get; set; } = "";

    [Display(Name = "Descripción"), StringLength(200)]
    public string? Description { get; set; }

    [Display(Name = "Importe sugerido")]
    [Required(ErrorMessage = "El importe es obligatorio")]
    [Range(typeof(decimal), "0.01", "99999999.99", ParseLimitsInInvariantCulture = true, ErrorMessage = "El importe debe ser mayor a 0")]
    public decimal? DefaultAmount { get; set; }

    [Display(Name = "Activo")]
    public bool IsActive { get; set; } = true;

    public byte[]? RowVersion { get; set; }
}
