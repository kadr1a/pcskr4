using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProductionSystem.Data;
using ProductionSystem.Models;
using ProductionSystem.Services;

namespace ProductionSystem.Controllers;

public class OrdersController(AppDbContext context, ProductionService production) : Controller
{
    public async Task<IActionResult> Index()
    {
        await LoadFormDataAsync();
        var orders = await context.WorkOrders
            .Include(w => w.Product)
            .Include(w => w.ProductionLine)
            .OrderByDescending(w => w.Id)
            .ToListAsync();
        return View(orders);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(int productId, int quantity, int? lineId)
    {
        var product = await context.Products.FindAsync(productId);
        if (product is null)
        {
            TempData["Error"] = "Продукт не найден.";
            return RedirectToAction(nameof(Index));
        }

        var (ok, message) = await production.ValidateMaterialsAsync(productId, quantity);
        if (!ok)
        {
            TempData["Error"] = message;
            return RedirectToAction(nameof(Index));
        }

        var start = DateTime.Now;
        var order = new WorkOrder
        {
            ProductId = productId,
            Quantity = quantity,
            ProductionLineId = lineId,
            StartDate = start,
            EstimatedEndDate = production.CalculateEstimatedEnd(start, productId, quantity, lineId),
            Status = "Pending"
        };

        context.WorkOrders.Add(order);
        await context.SaveChangesAsync();
        await production.ReserveMaterialsAsync(productId, quantity);

        if (lineId is not null)
        {
            var line = await context.ProductionLines.FindAsync(lineId);
            if (line is not null)
            {
                line.CurrentWorkOrderId = order.Id;
                await context.SaveChangesAsync();
            }
        }

        TempData["Success"] = $"Заказ №{order.Id} создан.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Start(int id)
    {
        var order = await context.WorkOrders.FindAsync(id);
        if (order is null)
        {
            return NotFound();
        }

        order.Status = "InProgress";
        if (order.ProgressPercent == 0)
        {
            order.ProgressPercent = 1;
        }

        await context.SaveChangesAsync();
        TempData["Success"] = $"Заказ №{id} запущен в производство.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id)
    {
        var order = await context.WorkOrders
            .Include(w => w.ProductionLine)
            .FirstOrDefaultAsync(w => w.Id == id);

        if (order is null)
        {
            return NotFound();
        }

        order.Status = "Cancelled";
        if (order.ProductionLine is not null && order.ProductionLine.CurrentWorkOrderId == order.Id)
        {
            order.ProductionLine.CurrentWorkOrderId = null;
        }

        await context.SaveChangesAsync();
        TempData["Success"] = $"Заказ №{id} отменён.";
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadFormDataAsync()
    {
        ViewBag.Products = new SelectList(
            await context.Products.OrderBy(p => p.Name).ToListAsync(),
            "Id", "Name");

        ViewBag.Lines = new SelectList(
            await context.ProductionLines
                .Where(l => l.Status == "Active")
                .OrderBy(l => l.Name)
                .ToListAsync(),
            "Id", "Name");
    }
}
