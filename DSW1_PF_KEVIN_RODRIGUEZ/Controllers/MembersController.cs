using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using DSW1_PF_KEVIN_RODRIGUEZ.Models;
using DSW1_PF_KEVIN_RODRIGUEZ.Models.Requests;
using DSW1_PF_KEVIN_RODRIGUEZ.Models.ViewModels;
using DSW1_PF_KEVIN_RODRIGUEZ.Services;

namespace DSW1_PF_KEVIN_RODRIGUEZ.Controllers;

[AutoValidateAntiforgeryToken]
public class MembersController(IMemberService memberService) : Controller
{
    public async Task<IActionResult> Index(string? search)
    {
        ViewBag.Search = search;
        return View(await memberService.GetAllAsync(search));
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View("Form", new FormViewModel<MemberRequest> { Input = new() });
    }

    [HttpPost]
    public async Task<IActionResult> Create(FormViewModel<MemberRequest> model)
    {
        if (ModelState.IsValid)
        {
            var result = await memberService.CreateAsync(model.Input);
            if (result.IsSuccess)
            {
                TempData["Success"] = "Socio registrado";
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError("", result.Error!);
        }

        return View("Form", model);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var item = await memberService.GetByIdAsync(id);
        if (item is null)
        {
            return NotFound();
        }

        return View("Form", new FormViewModel<MemberRequest>
        {
            Id = id,
            Input = new MemberRequest
            {
                DocumentNumber = item.DocumentNumber,
                FirstName = item.FirstName,
                LastName = item.LastName,
                Phone = item.Phone,
                Email = item.Email,
                Address = item.Address,
                IsActive = item.IsActive,
                RowVersion = item.RowVersion
            }
        });
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, FormViewModel<MemberRequest> model)
    {
        model.Id = id;
        if (ModelState.IsValid)
        {
            var result = await memberService.UpdateAsync(id, model.Input);
            if (result.IsSuccess)
            {
                TempData["Success"] = "Socio actualizado";
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError("", result.Error!);
        }

        return View("Form", model);
    }
}
