using System.ComponentModel.DataAnnotations;

namespace DSW1_PF_KEVIN_RODRIGUEZ.Models.Requests;

public class StallRequest
{
    [Display(Name = "Código")]
    [Required(ErrorMessage = "El código es obligatorio"), StringLength(20)]
    public string Code { get; set; } = "";

    [Display(Name = "Descripción"), StringLength(200)]
    public string? Description { get; set; }

    [Display(Name = "Tipo de propietario")]
    [Required(ErrorMessage = "El propietario es obligatorio")]
    [EnumDataType(typeof(OwnerType), ErrorMessage = "El tipo de propietario no es válido")]
    public OwnerType? OwnerType { get; set; }

    [Display(Name = "Socio")]
    public int? MemberId { get; set; }

    public byte[]? RowVersion { get; set; }
}
