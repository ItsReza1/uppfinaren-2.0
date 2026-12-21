using Microsoft.AspNetCore.Mvc;
using uppfinnaren.web.Data;
using uppfinnaren.web.Models;

namespace uppfinnaren.web.Controllers;

public class GalleryController : Controller
{
    private readonly InventionCatalogService _catalog;

    public GalleryController(InventionCatalogService catalog)
    {
        _catalog = catalog;
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.Categories = await _catalog.GetCategoriesAsync();
        ViewBag.ActiveCategory = "Alla";
        var inventions = await _catalog.GetAllAsync();
        return View(inventions);
    }

    public async Task<IActionResult> Category(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return RedirectToAction(nameof(Index));
        }

        ViewBag.Categories = await _catalog.GetCategoriesAsync();
        ViewBag.ActiveCategory = name;
        var inventions = await _catalog.GetByCategoryAsync(name);
        return View("Index", inventions);
    }

    public IActionResult Contact()
    {
        var contact = new InventorContact
        {
            InventorName = "Bertil 'Hyvel' Lindström",
            WorkshopName = "Hyvels Trä & Tokigheter",
            Email = "bertil@hyvelslojd.se",
            Phone = "070-123 45 67",
            StreetAddress = "Slöjdgränd 4",
            PostalCodeAndCity = "791 31 Falun",
            OpeningHoursNote = "Verkstaden är öppen för bokade besök torsdagar 15:00–18:00."
        };

        return View(contact);
    }
}