using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProductionSystem.Data;
using ProductionSystem.Models;
using ProductionSystem.Services;

namespace ProductionSystem.Controllers;

public class LinesController(AppDbContext context, ProductionService production) : Controller
{
    public async Task<IActionResult> Index()
    {
        var lines = await context.ProductionLines
            .Include(l => l.CurrentWorkOrder)
            .ThenInclude(w => w!.Product)
            .Include(l => l.WorkOrders)
            .ThenInclude(w => w.Product)
            .OrderBy(l => l.Name)
            .ToListAsync();

        ViewBag.Products = new SelectList(
            await context.Products.OrderBy(p => p.Name).ToListAsync(),
            "Id", "Name");

        return View(lines);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetStatus(int id, string status)
    {
        var line = await context.ProductionLines.FindAsync(id);
        if (line is null)
        {
            return NotFound();
        }

        line.Status = status is "Active" or "Stopped" ? status : line.Status;
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetEfficiency(int id, float efficiencyFactor)
    {
        var line = await context.ProductionLines.FindAsync(id);
        if (line is null)
        {
            return NotFound();
        }

        line.EfficiencyFactor = Math.Clamp(efficiencyFactor, 0.5f, 2.0f);
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> StartLine(int lineId, int productId, int quantity)
    {
        var line = await context.ProductionLines.FindAsync(lineId);
        if (line is null || line.Status != "Active" || line.CurrentWorkOrderId is not null)
        {
            TempData["Error"] = "Линия недоступна.";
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
            ProductionLineId = lineId,
            Quantity = quantity,
            StartDate = start,
            EstimatedEndDate = production.CalculateEstimatedEnd(start, productId, quantity, lineId),
            Status = "InProgress",
            ProgressPercent = 5
        };

        context.WorkOrders.Add(order);
        await context.SaveChangesAsync();
        await production.ReserveMaterialsAsync(productId, quantity);

        line.CurrentWorkOrderId = order.Id;
        await context.SaveChangesAsync();

        TempData["Success"] = $"На линии «{line.Name}» запущен заказ №{order.Id}.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> StopLine(int id)
    {
        var line = await context.ProductionLines.FindAsync(id);
        if (line is null)
        {
            return NotFound();
        }

        line.Status = "Stopped";
        await context.SaveChangesAsync();
        TempData["Success"] = $"Линия «{line.Name}» остановлена.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reschedule(int orderId, DateTime newStartDate)
    {
        var order = await context.WorkOrders.FindAsync(orderId);
        if (order is null)
        {
            return NotFound();
        }

        order.StartDate = newStartDate;
        order.EstimatedEndDate = production.CalculateEstimatedEnd(
            newStartDate, order.ProductId, order.Quantity, order.ProductionLineId);
        await context.SaveChangesAsync();
        TempData["Success"] = $"Срок заказа №{orderId} обновлён.";
        return RedirectToAction(nameof(Index));
    }
}
