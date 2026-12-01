using DSW1_PF_KEVIN_RODRIGUEZ.Models;
using DSW1_PF_KEVIN_RODRIGUEZ.Models.Requests;

namespace DSW1_PF_KEVIN_RODRIGUEZ.Repositories;

public interface IMemberRepository
{
    Task<List<Member>> GetAllAsync(string? search);
    Task<Member?> GetByIdAsync(int id);
    Task<int> CreateAsync(MemberRequest request);
    Task<bool> UpdateAsync(int id, MemberRequest request);
}
