using Microsoft.AspNetCore.SignalR;
using DSW1_PF_KEVIN_RODRIGUEZ.Hubs;
using DSW1_PF_KEVIN_RODRIGUEZ.Models;
using DSW1_PF_KEVIN_RODRIGUEZ.Models.Requests;
using DSW1_PF_KEVIN_RODRIGUEZ.Repositories;

namespace DSW1_PF_KEVIN_RODRIGUEZ.Services;

public class DebtService(IDebtRepository debtRepository, IHubContext<NotificationsHub> hubContext) : IDebtService
{
    public Task<List<Debt>> GetAllAsync(DebtFilter filter) => debtRepository.GetAllAsync(filter);

    public Task<Debt?> GetByIdAsync(int id) => debtRepository.GetByIdAsync(id);

    public Task<ServiceResult<int>> GenerateAsync(DebtRequest request) =>
        CreateAsync([request.StallId], request.Items, request.DueDate, request.Description);

    public async Task<ServiceResult<int>> GenerateBulkAsync(BulkDebtRequest request)
    {
        var result = await CreateAsync(request.StallIds.Distinct().ToList(), request.Items, request.DueDate, request.Description);
        if (result.IsSuccess)
        {
            await hubContext.Clients.All.SendAsync("DebtsGenerated", result.Value);
        }
        return result;
    }

    private async Task<ServiceResult<int>> CreateAsync(List<int> stallIds, List<DebtItemRequest> items, DateTime? dueDate, string? description)
    {
        if (items.Select(item => item.ConceptId).Distinct().Count() != items.Count)
        {
            return ServiceResult<int>.Invalid("No repita conceptos en la misma generación");
        }

        var created = await debtRepository.CreateAsync(stallIds, items, dueDate, description);
        return created is null
            ? ServiceResult<int>.Invalid("Algún puesto no existe o algún concepto no existe o está inactivo")
            : ServiceResult<int>.Ok(created.Value);
    }
}
