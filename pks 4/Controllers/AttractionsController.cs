using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using pks_4.Data;

namespace pks_4.Controllers;

public class AttractionsController(ApplicationDbContext context) : Controller
{
    public async Task<IActionResult> Details(int id)
    {
        var attraction = await context.Attractions
            .AsNoTracking()
            .Include(attraction => attraction.City)
            .FirstOrDefaultAsync(attraction => attraction.Id == id);

        if (attraction is null)
        {
            return NotFound();
        }

        return View(attraction);
    }
}
