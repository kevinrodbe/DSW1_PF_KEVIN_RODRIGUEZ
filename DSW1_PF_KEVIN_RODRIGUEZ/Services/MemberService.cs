using Microsoft.Data.SqlClient;
using DSW1_PF_KEVIN_RODRIGUEZ.Models;
using DSW1_PF_KEVIN_RODRIGUEZ.Models.Requests;
using DSW1_PF_KEVIN_RODRIGUEZ.Repositories;

namespace DSW1_PF_KEVIN_RODRIGUEZ.Services;

public class MemberService(IMemberRepository memberRepository) : IMemberService
{
    public Task<List<Member>> GetAllAsync(string? search) => memberRepository.GetAllAsync(search);

    public Task<Member?> GetByIdAsync(int id) => memberRepository.GetByIdAsync(id);

    public async Task<ServiceResult<Member>> CreateAsync(MemberRequest request)
    {
        try
        {
            var id = await memberRepository.CreateAsync(request);
            return ServiceResult<Member>.Ok((await memberRepository.GetByIdAsync(id))!);
        }
        catch (SqlException exception) when (exception.IsDuplicate())
        {
            return ServiceResult<Member>.Conflict("Ya existe un socio con ese documento");
        }
    }

    public async Task<ServiceResult<Member>> UpdateAsync(int id, MemberRequest request)
    {
        if (request.RowVersion is not { Length: 8 })
        {
            return ServiceResult<Member>.Invalid("Falta la versión del registro (rowVersion)");
        }

        try
        {
            if (await memberRepository.UpdateAsync(id, request))
            {
                return ServiceResult<Member>.Ok((await memberRepository.GetByIdAsync(id))!);
            }
        }
        catch (SqlException exception) when (exception.IsDuplicate())
        {
            return ServiceResult<Member>.Conflict("Ya existe un socio con ese documento");
        }

        return await memberRepository.GetByIdAsync(id) is null
            ? ServiceResult<Member>.NotFound("Socio no encontrado")
            : ServiceResult<Member>.Conflict(SqlErrors.StaleRecord);
    }
}
