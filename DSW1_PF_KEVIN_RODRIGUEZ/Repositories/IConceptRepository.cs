using DSW1_PF_KEVIN_RODRIGUEZ.Models;
using DSW1_PF_KEVIN_RODRIGUEZ.Models.Requests;

namespace DSW1_PF_KEVIN_RODRIGUEZ.Repositories;

public interface IConceptRepository
{
    Task<List<ChargeConcept>> GetAllAsync(bool onlyActive);
    Task<ChargeConcept?> GetByIdAsync(int id);
    Task<int> CreateAsync(ConceptRequest request);
    Task<bool> UpdateAsync(int id, ConceptRequest request);
}
