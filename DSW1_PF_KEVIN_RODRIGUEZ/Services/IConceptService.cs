using DSW1_PF_KEVIN_RODRIGUEZ.Models;
using DSW1_PF_KEVIN_RODRIGUEZ.Models.Requests;

namespace DSW1_PF_KEVIN_RODRIGUEZ.Services;

public interface IConceptService
{
    Task<List<ChargeConcept>> GetAllAsync(bool onlyActive);
    Task<ChargeConcept?> GetByIdAsync(int id);
    Task<ServiceResult<ChargeConcept>> CreateAsync(ConceptRequest request);
    Task<ServiceResult<ChargeConcept>> UpdateAsync(int id, ConceptRequest request);
}
