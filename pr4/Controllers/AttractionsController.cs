using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TouristGuide.Data;

namespace TouristGuide.Controllers;

public class AttractionsController(AppDbContext context) : Controller
{
    public async Task<IActionResult> Details(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var attraction = await context.Attractions
            .Include(a => a.City)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (attraction is null)
        {
            return NotFound();
        }

        return View(attraction);
    }
}
