using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using DSW1_PF_KEVIN_RODRIGUEZ.Models;
using DSW1_PF_KEVIN_RODRIGUEZ.Models.Requests;
using DSW1_PF_KEVIN_RODRIGUEZ.Models.ViewModels;
using DSW1_PF_KEVIN_RODRIGUEZ.Services;

namespace DSW1_PF_KEVIN_RODRIGUEZ.Controllers;

public class ReportsController(IReportService reportService, IMemberService memberService) : Controller
{
    public async Task<IActionResult> Cash(DateTime? from, DateTime? to)
    {
        var start = from ?? DateTime.Today;
        var end = to ?? DateTime.Today;
        ViewBag.From = start.ToString("yyyy-MM-dd");
        ViewBag.To = end.ToString("yyyy-MM-dd");

        var result = await reportService.GetCashReportAsync(start, end);
        ViewBag.Error = result.Error;
        return View(result.Value);
    }

    public async Task<IActionResult> Member(int? memberId)
    {
        ViewBag.Members = new SelectList(await memberService.GetAllAsync(null), nameof(Models.Member.Id), nameof(Models.Member.FullName), memberId);
        if (memberId is null)
        {
            return View();
        }

        var result = await reportService.GetMemberReportAsync(memberId.Value);
        ViewBag.Error = result.Error;
        return View(result.Value);
    }
}
