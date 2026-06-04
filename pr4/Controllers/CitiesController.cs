using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TouristGuide.Data;

namespace TouristGuide.Controllers;

public class CitiesController(AppDbContext context) : Controller
{
    public async Task<IActionResult> Index(string? search)
    {
        var query = context.Cities.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(c => c.Name.Contains(search));
        }

        ViewBag.Search = search;
        var cities = await query.OrderBy(c => c.Name).ToListAsync();
        return View(cities);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var city = await context.Cities
            .Include(c => c.Attractions)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (city is null)
        {
            return NotFound();
        }

        return View(city);
    }
}
