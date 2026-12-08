using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using DSW1_PF_KEVIN_RODRIGUEZ.Models;
using DSW1_PF_KEVIN_RODRIGUEZ.Models.Requests;
using DSW1_PF_KEVIN_RODRIGUEZ.Models.ViewModels;
using DSW1_PF_KEVIN_RODRIGUEZ.Services;

namespace DSW1_PF_KEVIN_RODRIGUEZ.Controllers;

[AutoValidateAntiforgeryToken]
public class DebtsController(
    IDebtService debtService,
    IPaymentService paymentService,
    IMemberService memberService,
    IStallService stallService,
    IConceptService conceptService) : Controller
{
    public async Task<IActionResult> Index(DebtFilter filter) => View(new DebtIndexViewModel
    {
        Filter = filter,
        Debts = await debtService.GetAllAsync(filter),
        Members = await memberService.GetAllAsync(null),
        Stalls = await stallService.GetAllAsync(null)
    });

    [HttpPost]
    public async Task<IActionResult> Pay(PaymentRequest request)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Seleccione al menos una deuda pendiente";
            return RedirectToAction(nameof(Index));
        }

        var result = await paymentService.RegisterAsync(request);
        if (result.IsSuccess)
        {
            TempData["Success"] = $"Pago N° {result.Value!.Id} registrado por S/ {result.Value.TotalAmount:N2}";
        }
        else
        {
            TempData["Error"] = result.Error;
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Generate()
    {
        var model = new GenerateDebtsViewModel();
        await LoadOptionsAsync(model);
        model.Concepts = model.AvailableConcepts
            .Select(concept => new ConceptSelection { ConceptId = concept.Id, Amount = concept.DefaultAmount })
            .ToList();
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Generate(GenerateDebtsViewModel model)
    {
        var items = model.Concepts
            .Where(concept => concept.Selected)
            .Select(concept => new DebtItemRequest { ConceptId = concept.ConceptId, Amount = concept.Amount })
            .ToList();

        if (model.StallIds.Count == 0 || items.Count == 0)
        {
            ModelState.AddModelError("", "Seleccione al menos un puesto y un concepto");
        }
        if (items.Any(item => item.Amount <= 0))
        {
            ModelState.AddModelError("", "Los importes deben ser mayores a 0");
        }

        if (ModelState.IsValid)
        {
            var result = model.StallIds.Count == 1
                ? await debtService.GenerateAsync(new DebtRequest
                {
                    StallId = model.StallIds[0],
                    Items = items,
                    DueDate = model.DueDate,
                    Description = model.Description
                })
                : await debtService.GenerateBulkAsync(new BulkDebtRequest
                {
                    StallIds = model.StallIds,
                    Items = items,
                    DueDate = model.DueDate,
                    Description = model.Description
                });

            if (result.IsSuccess)
            {
                TempData["Success"] = $"Se generaron {result.Value} deudas";
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError("", result.Error!);
        }

        await LoadOptionsAsync(model);
        return View(model);
    }

    private async Task LoadOptionsAsync(GenerateDebtsViewModel model)
    {
        model.AvailableStalls = await stallService.GetAllAsync(null);
        model.AvailableConcepts = await conceptService.GetAllAsync(true);
    }
}
