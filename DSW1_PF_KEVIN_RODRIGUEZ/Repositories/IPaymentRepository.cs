using DSW1_PF_KEVIN_RODRIGUEZ.Models;

namespace DSW1_PF_KEVIN_RODRIGUEZ.Repositories;

public interface IPaymentRepository
{
    Task<Payment?> CreateAsync(IReadOnlyCollection<int> debtIds, string? notes);
}
