namespace DSW1_PF_KEVIN_RODRIGUEZ.Models;

public class Stall
{
    public int Id { get; set; }
    public string Code { get; set; } = "";
    public string? Description { get; set; }
    public OwnerType OwnerType { get; set; }
    public int? MemberId { get; set; }
    public string OwnerName { get; set; } = "";
    public byte[] RowVersion { get; set; } = [];
}
