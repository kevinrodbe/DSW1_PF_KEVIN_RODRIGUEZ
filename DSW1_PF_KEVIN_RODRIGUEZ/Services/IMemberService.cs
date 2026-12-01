using DSW1_PF_KEVIN_RODRIGUEZ.Models;
using DSW1_PF_KEVIN_RODRIGUEZ.Models.Requests;

namespace DSW1_PF_KEVIN_RODRIGUEZ.Services;

public interface IMemberService
{
    Task<List<Member>> GetAllAsync(string? search);
    Task<Member?> GetByIdAsync(int id);
    Task<ServiceResult<Member>> CreateAsync(MemberRequest request);
    Task<ServiceResult<Member>> UpdateAsync(int id, MemberRequest request);
}
