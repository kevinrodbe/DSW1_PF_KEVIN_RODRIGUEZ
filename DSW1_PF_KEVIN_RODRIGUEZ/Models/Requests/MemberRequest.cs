using System.ComponentModel.DataAnnotations;

namespace DSW1_PF_KEVIN_RODRIGUEZ.Models.Requests;

public class MemberRequest
{
    [Display(Name = "DNI / RUC")]
    [Required(ErrorMessage = "El documento es obligatorio")]
    [RegularExpression(@"^\d{8,11}$", ErrorMessage = "El documento debe tener entre 8 y 11 dígitos")]
    public string DocumentNumber { get; set; } = "";

    [Display(Name = "Nombres")]
    [Required(ErrorMessage = "Los nombres son obligatorios"), StringLength(80)]
    public string FirstName { get; set; } = "";

    [Display(Name = "Apellidos")]
    [Required(ErrorMessage = "Los apellidos son obligatorios"), StringLength(80)]
    public string LastName { get; set; } = "";

    [Display(Name = "Teléfono"), StringLength(20)]
    public string? Phone { get; set; }

    [Display(Name = "Correo"), StringLength(120)]
    [EmailAddress(ErrorMessage = "El correo no es válido")]
    public string? Email { get; set; }

    [Display(Name = "Dirección"), StringLength(200)]
    public string? Address { get; set; }

    [Display(Name = "Activo")]
    public bool IsActive { get; set; } = true;

    public byte[]? RowVersion { get; set; }
}
