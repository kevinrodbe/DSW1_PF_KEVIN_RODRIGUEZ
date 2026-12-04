using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using DSW1_PF_KEVIN_RODRIGUEZ.Models;
using DSW1_PF_KEVIN_RODRIGUEZ.Models.Requests;
using DSW1_PF_KEVIN_RODRIGUEZ.Models.ViewModels;
using DSW1_PF_KEVIN_RODRIGUEZ.Services;

namespace DSW1_PF_KEVIN_RODRIGUEZ.Controllers;

[AutoValidateAntiforgeryToken]
public class ConceptsController(IConceptService conceptService) : Controller
{
    public async Task<IActionResult> Index()
    {
        return View(await conceptService.GetAllAsync(false));
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View("Form", new FormViewModel<ConceptRequest> { Input = new() });
    }

    [HttpPost]
    public async Task<IActionResult> Create(FormViewModel<ConceptRequest> model)
    {
        if (ModelState.IsValid)
        {
            var result = await conceptService.CreateAsync(model.Input);
            if (result.IsSuccess)
            {
                TempData["Success"] = "Concepto registrado";
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError("", result.Error!);
        }

        return View("Form", model);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var item = await conceptService.GetByIdAsync(id);
        if (item is null)
        {
            return NotFound();
        }

        return View("Form", new FormViewModel<ConceptRequest>
        {
            Id = id,
            Input = new ConceptRequest
            {
                Name = item.Name,
                Description = item.Description,
                DefaultAmount = item.DefaultAmount,
                IsActive = item.IsActive,
                RowVersion = item.RowVersion
            }
        });
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, FormViewModel<ConceptRequest> model)
    {
        model.Id = id;
        if (ModelState.IsValid)
        {
            var result = await conceptService.UpdateAsync(id, model.Input);
            if (result.IsSuccess)
            {
                TempData["Success"] = "Concepto actualizado";
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError("", result.Error!);
        }

        return View("Form", model);
    }
}
