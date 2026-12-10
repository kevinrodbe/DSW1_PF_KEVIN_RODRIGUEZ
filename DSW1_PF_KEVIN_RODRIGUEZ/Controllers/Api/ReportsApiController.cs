using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using DSW1_PF_KEVIN_RODRIGUEZ.Models;
using DSW1_PF_KEVIN_RODRIGUEZ.Services;

namespace DSW1_PF_KEVIN_RODRIGUEZ.Controllers.Api;

[Route("api/reports")]
public class ReportsApiController(IReportService reportService) : ApiControllerBase
{
    [HttpGet("cash")]
    public async Task<ActionResult<CashReport>> GetCashReport([Required] DateTime? from, [Required] DateTime? to)
    {
        var result = await reportService.GetCashReportAsync(from!.Value, to!.Value);
        return result.IsSuccess ? result.Value! : Failure(result);
    }

    [HttpGet("members/{memberId:int}")]
    public async Task<ActionResult<MemberReport>> GetMemberReport(int memberId)
    {
        var result = await reportService.GetMemberReportAsync(memberId);
        return result.IsSuccess ? result.Value! : Failure(result);
    }
}
