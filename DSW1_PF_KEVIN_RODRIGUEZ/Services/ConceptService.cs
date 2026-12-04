using Microsoft.Data.SqlClient;
using DSW1_PF_KEVIN_RODRIGUEZ.Models;
using DSW1_PF_KEVIN_RODRIGUEZ.Models.Requests;
using DSW1_PF_KEVIN_RODRIGUEZ.Repositories;

namespace DSW1_PF_KEVIN_RODRIGUEZ.Services;

public class ConceptService(IConceptRepository conceptRepository) : IConceptService
{
    public Task<List<ChargeConcept>> GetAllAsync(bool onlyActive) => conceptRepository.GetAllAsync(onlyActive);

    public Task<ChargeConcept?> GetByIdAsync(int id) => conceptRepository.GetByIdAsync(id);

    public async Task<ServiceResult<ChargeConcept>> CreateAsync(ConceptRequest request)
    {
        try
        {
            var id = await conceptRepository.CreateAsync(request);
            return ServiceResult<ChargeConcept>.Ok((await conceptRepository.GetByIdAsync(id))!);
        }
        catch (SqlException exception) when (exception.IsDuplicate())
        {
            return ServiceResult<ChargeConcept>.Conflict("Ya existe un concepto con ese nombre");
        }
    }

    public async Task<ServiceResult<ChargeConcept>> UpdateAsync(int id, ConceptRequest request)
    {
        if (request.RowVersion is not { Length: 8 })
        {
            return ServiceResult<ChargeConcept>.Invalid("Falta la versión del registro (rowVersion)");
        }

        try
        {
            if (await conceptRepository.UpdateAsync(id, request))
            {
                return ServiceResult<ChargeConcept>.Ok((await conceptRepository.GetByIdAsync(id))!);
            }
        }
        catch (SqlException exception) when (exception.IsDuplicate())
        {
            return ServiceResult<ChargeConcept>.Conflict("Ya existe un concepto con ese nombre");
        }

        return await conceptRepository.GetByIdAsync(id) is null
            ? ServiceResult<ChargeConcept>.NotFound("Concepto no encontrado")
            : ServiceResult<ChargeConcept>.Conflict(SqlErrors.StaleRecord);
    }
}
