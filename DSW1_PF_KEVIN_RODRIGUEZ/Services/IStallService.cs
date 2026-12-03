using DSW1_PF_KEVIN_RODRIGUEZ.Models;
using DSW1_PF_KEVIN_RODRIGUEZ.Models.Requests;

namespace DSW1_PF_KEVIN_RODRIGUEZ.Services;

public interface IStallService
{
    Task<List<Stall>> GetAllAsync(int? memberId);
    Task<Stall?> GetByIdAsync(int id);
    Task<ServiceResult<Stall>> CreateAsync(StallRequest request);
    Task<ServiceResult<Stall>> UpdateAsync(int id, StallRequest request);
}
