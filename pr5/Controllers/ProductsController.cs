using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductionSystem.Data;
using ProductionSystem.Models;

namespace ProductionSystem.Controllers;

public class ProductsController(AppDbContext context) : Controller
{
    public async Task<IActionResult> Index(string? category, string? search)
    {
        var query = context.Products.AsQueryable();
        if (!string.IsNullOrWhiteSpace(category))
        {
            query = query.Where(p => p.Category == category);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(p => p.Name.Contains(search));
        }

        ViewBag.Categories = await context.Products.Select(p => p.Category).Distinct().OrderBy(c => c).ToListAsync();
        ViewBag.Category = category;
        ViewBag.Search = search;
        ViewBag.Materials = await context.Materials.OrderBy(m => m.Name).ToListAsync();

        return View(await query.OrderBy(p => p.Name).ToListAsync());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        string name,
        string description,
        string category,
        int productionTimePerUnit,
        int minimalStock,
        int? materialId,
        decimal? quantityNeeded)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            TempData["Error"] = "Укажите название продукта.";
            return RedirectToAction(nameof(Index));
        }

        var product = new Product
        {
            Name = name.Trim(),
            Description = description ?? string.Empty,
            Category = category,
            ProductionTimePerUnit = productionTimePerUnit,
            MinimalStock = minimalStock,
            Specifications = "{}"
        };

        context.Products.Add(product);
        await context.SaveChangesAsync();

        if (materialId is not null && quantityNeeded is > 0)
        {
            context.ProductMaterials.Add(new ProductMaterial
            {
                ProductId = product.Id,
                MaterialId = materialId.Value,
                QuantityNeeded = quantityNeeded.Value
            });
            await context.SaveChangesAsync();
        }

        TempData["Success"] = "Продукт создан.";
        return RedirectToAction(nameof(Index));
    }
}
