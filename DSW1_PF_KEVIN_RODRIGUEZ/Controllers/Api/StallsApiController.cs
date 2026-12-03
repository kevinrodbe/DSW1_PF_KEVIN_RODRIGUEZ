using Microsoft.AspNetCore.Mvc;
using DSW1_PF_KEVIN_RODRIGUEZ.Models;
using DSW1_PF_KEVIN_RODRIGUEZ.Models.Requests;
using DSW1_PF_KEVIN_RODRIGUEZ.Services;

namespace DSW1_PF_KEVIN_RODRIGUEZ.Controllers.Api;

[Route("api/stalls")]
public class StallsApiController(IStallService stallService) : ApiControllerBase
{
    [HttpGet]
    public async Task<List<Stall>> GetAll([FromQuery] int? memberId) => await stallService.GetAllAsync(memberId);

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Stall>> GetById(int id)
    {
        var item = await stallService.GetByIdAsync(id);
        return item is null ? NotFound() : item;
    }

    [HttpPost]
    public async Task<ActionResult<Stall>> Create(StallRequest request)
    {
        var result = await stallService.CreateAsync(request);
        return result.IsSuccess
            ? CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value)
            : Failure(result);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<Stall>> Update(int id, StallRequest request)
    {
        var result = await stallService.UpdateAsync(id, request);
        return result.IsSuccess ? result.Value! : Failure(result);
    }
}
