using Microsoft.AspNetCore.Mvc;
using DSW1_PF_KEVIN_RODRIGUEZ.Models;
using DSW1_PF_KEVIN_RODRIGUEZ.Models.Requests;
using DSW1_PF_KEVIN_RODRIGUEZ.Services;

namespace DSW1_PF_KEVIN_RODRIGUEZ.Controllers.Api;

[Route("api/members")]
public class MembersApiController(IMemberService memberService) : ApiControllerBase
{
    [HttpGet]
    public async Task<List<Member>> GetAll([FromQuery] string? search) => await memberService.GetAllAsync(search);

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Member>> GetById(int id)
    {
        var item = await memberService.GetByIdAsync(id);
        return item is null ? NotFound() : item;
    }

    [HttpPost]
    public async Task<ActionResult<Member>> Create(MemberRequest request)
    {
        var result = await memberService.CreateAsync(request);
        return result.IsSuccess
            ? CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value)
            : Failure(result);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<Member>> Update(int id, MemberRequest request)
    {
        var result = await memberService.UpdateAsync(id, request);
        return result.IsSuccess ? result.Value! : Failure(result);
    }
}
