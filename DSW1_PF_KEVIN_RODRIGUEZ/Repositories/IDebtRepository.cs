using DSW1_PF_KEVIN_RODRIGUEZ.Models;
using DSW1_PF_KEVIN_RODRIGUEZ.Models.Requests;

namespace DSW1_PF_KEVIN_RODRIGUEZ.Repositories;

public interface IDebtRepository
{
    Task<List<Debt>> GetAllAsync(DebtFilter filter);
    Task<Debt?> GetByIdAsync(int id);
    Task<int?> CreateAsync(IReadOnlyCollection<int> stallIds, IReadOnlyCollection<DebtItemRequest> items, DateTime? dueDate, string? description);
}
