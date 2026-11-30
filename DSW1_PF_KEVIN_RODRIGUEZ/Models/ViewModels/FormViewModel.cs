namespace DSW1_PF_KEVIN_RODRIGUEZ.Models.ViewModels;

public class FormViewModel<T>
{
    public int? Id { get; set; }
    public T Input { get; set; } = default!;
}
