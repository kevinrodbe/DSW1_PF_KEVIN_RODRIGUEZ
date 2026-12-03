using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using DSW1_PF_KEVIN_RODRIGUEZ.Models;
using DSW1_PF_KEVIN_RODRIGUEZ.Models.Requests;
using DSW1_PF_KEVIN_RODRIGUEZ.Models.ViewModels;
using DSW1_PF_KEVIN_RODRIGUEZ.Services;

namespace DSW1_PF_KEVIN_RODRIGUEZ.Controllers;

[AutoValidateAntiforgeryToken]
public class StallsController(IStallService stallService, IMemberService memberService) : Controller
{
    public async Task<IActionResult> Index()
    {
        return View(await stallService.GetAllAsync(null));
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await LoadOptionsAsync();
        return View("Form", new FormViewModel<StallRequest> { Input = new() });
    }

    [HttpPost]
    public async Task<IActionResult> Create(FormViewModel<StallRequest> model)
    {
        if (ModelState.IsValid)
        {
            var result = await stallService.CreateAsync(model.Input);
            if (result.IsSuccess)
            {
                TempData["Success"] = "Puesto registrado";
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError("", result.Error!);
        }

        await LoadOptionsAsync();
        return View("Form", model);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var item = await stallService.GetByIdAsync(id);
        if (item is null)
        {
            return NotFound();
        }

        await LoadOptionsAsync();
        return View("Form", new FormViewModel<StallRequest>
        {
            Id = id,
            Input = new StallRequest
            {
                Code = item.Code,
                Description = item.Description,
                OwnerType = item.OwnerType,
                MemberId = item.MemberId,
                RowVersion = item.RowVersion
            }
        });
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, FormViewModel<StallRequest> model)
    {
        model.Id = id;
        if (ModelState.IsValid)
        {
            var result = await stallService.UpdateAsync(id, model.Input);
            if (result.IsSuccess)
            {
                TempData["Success"] = "Puesto actualizado";
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError("", result.Error!);
        }

        await LoadOptionsAsync();
        return View("Form", model);
    }

    private async Task LoadOptionsAsync()
    {
        var members = await memberService.GetAllAsync(null);
        ViewBag.Members = new SelectList(members.Where(member => member.IsActive), nameof(Member.Id), nameof(Member.FullName));
    }
}
