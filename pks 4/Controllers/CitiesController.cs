using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using pks_4.Data;
using pks_4.Models;

namespace pks_4.Controllers;

public class CitiesController(ApplicationDbContext context) : Controller
{
    public async Task<IActionResult> Index(string? search)
    {
        ViewData["Search"] = search;

        var cities = await context.Cities
            .AsNoTracking()
            .OrderBy(city => city.Name)
            .ToListAsync();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var normalizedSearch = Normalize(search);

            cities = cities
                .Where(city => IsCityMatch(city, normalizedSearch))
                .ToList();
        }

        return View(cities);
    }

    public async Task<IActionResult> Details(int id)
    {
        var city = await context.Cities
            .AsNoTracking()
            .Include(city => city.Attractions)
            .FirstOrDefaultAsync(city => city.Id == id);

        if (city is null)
        {
            return NotFound();
        }

        return View(city);
    }

    private static bool IsCityMatch(City city, string normalizedSearch)
    {
        return GetSearchTerms(city.Name)
            .Any(term => term.Contains(normalizedSearch) || normalizedSearch.Contains(term));
    }

    private static IEnumerable<string> GetSearchTerms(string cityName)
    {
        yield return Normalize(cityName);

        foreach (var alias in CityAliases.GetValueOrDefault(cityName) ?? [])
        {
            yield return Normalize(alias);
        }
    }

    private static string Normalize(string value)
    {
        return value
            .Trim()
            .ToLower()
            .Replace("ё", "е")
            .Replace(" ", "")
            .Replace("-", "");
    }

    private static readonly Dictionary<string, string[]> CityAliases = new()
    {
        ["Москва"] = ["мск", "москва", "столица"],
        ["Санкт-Петербург"] = ["спб", "питер", "петербург", "санктпетербург", "санктпетеребург", "ленинград"],
        ["Казань"] = ["кзн", "казан"],
        ["Сочи"] = ["соч"],
        ["Нижний Новгород"] = ["нн", "нижний", "нижнийновгород", "нино"],
        ["Екатеринбург"] = ["екб", "екат", "екатеринбург", "свердловск"],
        ["Владивосток"] = ["владик", "владивосток", "влд"],
        ["Калининград"] = ["кениг", "калик", "калининград", "кнг"],
        ["Ярославль"] = ["ярик", "яр", "ярославль"],
        ["Иркутск"] = ["ирк", "иркутск"]
    };
    
}
