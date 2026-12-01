namespace DSW1_PF_KEVIN_RODRIGUEZ.Models;

public class ChargeConcept
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string? Description { get; set; }
    public decimal DefaultAmount { get; set; }
    public bool IsActive { get; set; }
    public byte[] RowVersion { get; set; } = [];
}
