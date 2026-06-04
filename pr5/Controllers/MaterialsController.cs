using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductionSystem.Data;
using ProductionSystem.Models;

namespace ProductionSystem.Controllers;

public class MaterialsController(AppDbContext context) : Controller
{
    public async Task<IActionResult> Index()
    {
        return View(await context.Materials.OrderBy(m => m.Name).ToListAsync());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(string name, decimal quantity, string unit, decimal minimalStock)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            TempData["Error"] = "Укажите название материала.";
            return RedirectToAction(nameof(Index));
        }

        context.Materials.Add(new Material
        {
            Name = name.Trim(),
            Quantity = quantity,
            UnitOfMeasure = unit,
            MinimalStock = minimalStock
        });
        await context.SaveChangesAsync();
        TempData["Success"] = "Материал добавлен.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Replenish(int id, decimal amount)
    {
        var material = await context.Materials.FindAsync(id);
        if (material is null)
        {
            return NotFound();
        }

        material.Quantity += amount;
        await context.SaveChangesAsync();
        TempData["Success"] = $"Склад пополнен на {amount} {material.UnitOfMeasure}.";
        return RedirectToAction(nameof(Index));
    }
}
