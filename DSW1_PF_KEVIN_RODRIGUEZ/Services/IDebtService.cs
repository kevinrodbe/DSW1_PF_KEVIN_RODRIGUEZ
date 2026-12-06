using DSW1_PF_KEVIN_RODRIGUEZ.Models;
using DSW1_PF_KEVIN_RODRIGUEZ.Models.Requests;

namespace DSW1_PF_KEVIN_RODRIGUEZ.Services;

public interface IDebtService
{
    Task<List<Debt>> GetAllAsync(DebtFilter filter);
    Task<Debt?> GetByIdAsync(int id);
    Task<ServiceResult<int>> GenerateAsync(DebtRequest request);
    Task<ServiceResult<int>> GenerateBulkAsync(BulkDebtRequest request);
}
