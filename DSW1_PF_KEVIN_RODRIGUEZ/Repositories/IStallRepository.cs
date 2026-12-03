using DSW1_PF_KEVIN_RODRIGUEZ.Models;
using DSW1_PF_KEVIN_RODRIGUEZ.Models.Requests;

namespace DSW1_PF_KEVIN_RODRIGUEZ.Repositories;

public interface IStallRepository
{
    Task<List<Stall>> GetAllAsync(int? memberId);
    Task<Stall?> GetByIdAsync(int id);
    Task<int> CreateAsync(StallRequest request);
    Task<bool> UpdateAsync(int id, StallRequest request);
}
