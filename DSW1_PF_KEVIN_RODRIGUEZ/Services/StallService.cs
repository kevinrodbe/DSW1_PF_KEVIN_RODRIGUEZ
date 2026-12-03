using Microsoft.Data.SqlClient;
using DSW1_PF_KEVIN_RODRIGUEZ.Models;
using DSW1_PF_KEVIN_RODRIGUEZ.Models.Requests;
using DSW1_PF_KEVIN_RODRIGUEZ.Repositories;

namespace DSW1_PF_KEVIN_RODRIGUEZ.Services;

public class StallService(IStallRepository stallRepository, IMemberRepository memberRepository) : IStallService
{
    public Task<List<Stall>> GetAllAsync(int? memberId) => stallRepository.GetAllAsync(memberId);

    public Task<Stall?> GetByIdAsync(int id) => stallRepository.GetByIdAsync(id);

    public async Task<ServiceResult<Stall>> CreateAsync(StallRequest request)
    {
        var error = await ValidateAsync(request);
        if (error is not null)
        {
            return ServiceResult<Stall>.Invalid(error);
        }

        try
        {
            var id = await stallRepository.CreateAsync(request);
            return ServiceResult<Stall>.Ok((await stallRepository.GetByIdAsync(id))!);
        }
        catch (SqlException exception) when (exception.IsDuplicate())
        {
            return ServiceResult<Stall>.Conflict("Ya existe un puesto con ese código");
        }
    }

    public async Task<ServiceResult<Stall>> UpdateAsync(int id, StallRequest request)
    {
        if (request.RowVersion is not { Length: 8 })
        {
            return ServiceResult<Stall>.Invalid("Falta la versión del registro (rowVersion)");
        }

        var error = await ValidateAsync(request);
        if (error is not null)
        {
            return ServiceResult<Stall>.Invalid(error);
        }

        try
        {
            if (await stallRepository.UpdateAsync(id, request))
            {
                return ServiceResult<Stall>.Ok((await stallRepository.GetByIdAsync(id))!);
            }
        }
        catch (SqlException exception) when (exception.IsDuplicate())
        {
            return ServiceResult<Stall>.Conflict("Ya existe un puesto con ese código");
        }

        return await stallRepository.GetByIdAsync(id) is null
            ? ServiceResult<Stall>.NotFound("Puesto no encontrado")
            : ServiceResult<Stall>.Conflict(SqlErrors.StaleRecord);
    }

    private async Task<string?> ValidateAsync(StallRequest request)
    {
        if (request.OwnerType == OwnerType.Association)
        {
            request.MemberId = null;
            return null;
        }

        if (request.MemberId is null)
        {
            return "Seleccione el socio propietario";
        }

        var member = await memberRepository.GetByIdAsync(request.MemberId.Value);
        return member is { IsActive: true } ? null : "El socio propietario no existe o está inactivo";
    }
}
