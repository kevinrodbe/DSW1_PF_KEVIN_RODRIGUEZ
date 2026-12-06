using Microsoft.AspNetCore.Mvc;
using DSW1_PF_KEVIN_RODRIGUEZ.Models;
using DSW1_PF_KEVIN_RODRIGUEZ.Models.Requests;
using DSW1_PF_KEVIN_RODRIGUEZ.Services;

namespace DSW1_PF_KEVIN_RODRIGUEZ.Controllers.Api;

[Route("api/debts")]
public class DebtsApiController(IDebtService debtService) : ApiControllerBase
{
    [HttpGet]
    public async Task<List<Debt>> GetAll([FromQuery] DebtFilter filter) => await debtService.GetAllAsync(filter);

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Debt>> GetById(int id)
    {
        var debt = await debtService.GetByIdAsync(id);
        return debt is null ? NotFound() : debt;
    }

    [HttpPost]
    public async Task<ActionResult> Generate(DebtRequest request)
    {
        var result = await debtService.GenerateAsync(request);
        return result.IsSuccess
            ? StatusCode(StatusCodes.Status201Created, new { created = result.Value })
            : Failure(result);
    }

    [HttpPost("bulk")]
    public async Task<ActionResult> GenerateBulk(BulkDebtRequest request)
    {
        var result = await debtService.GenerateBulkAsync(request);
        return result.IsSuccess
            ? StatusCode(StatusCodes.Status201Created, new { created = result.Value })
            : Failure(result);
    }
}
