using Microsoft.AspNetCore.Mvc;
using DSW1_PF_KEVIN_RODRIGUEZ.Models;
using DSW1_PF_KEVIN_RODRIGUEZ.Models.Requests;
using DSW1_PF_KEVIN_RODRIGUEZ.Services;

namespace DSW1_PF_KEVIN_RODRIGUEZ.Controllers.Api;

[Route("api/concepts")]
public class ConceptsApiController(IConceptService conceptService) : ApiControllerBase
{
    [HttpGet]
    public async Task<List<ChargeConcept>> GetAll([FromQuery] bool onlyActive) => await conceptService.GetAllAsync(onlyActive);

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ChargeConcept>> GetById(int id)
    {
        var item = await conceptService.GetByIdAsync(id);
        return item is null ? NotFound() : item;
    }

    [HttpPost]
    public async Task<ActionResult<ChargeConcept>> Create(ConceptRequest request)
    {
        var result = await conceptService.CreateAsync(request);
        return result.IsSuccess
            ? CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value)
            : Failure(result);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ChargeConcept>> Update(int id, ConceptRequest request)
    {
        var result = await conceptService.UpdateAsync(id, request);
        return result.IsSuccess ? result.Value! : Failure(result);
    }
}
