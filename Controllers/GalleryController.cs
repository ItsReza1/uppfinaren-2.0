using Microsoft.AspNetCore.Mvc;
using uppfinnaren.web.Models;

namespace uppfinnaren.web.Controllers;

public class GalleryController : Controller
{
    public IActionResult Index()
    {
        var inventions = new List<Invention>
        {
            new Invention
            {
                Id = 1,
                Title = "Självbalanserande Smörkniv i Björk",
                Category = "Kök & Frukost",
                ShortDescription = "Träkniv med viktad skaftände som aldrig rullar ner i smöret.",
                Material = "Masurbjörk och mässingsvikt",
                PriceSek = 349,
                IsAvailable = true
            },
            new Invention
            {
                Id = 2,
                Title = "Kugghjuls-Bokstöd 'Snurr'",
                Category = "Bokhylla",
                ShortDescription = "Två samverkande träkugghjul som flyttar båda bokstöden jämnt.",
                Material = "Ek och bok",
                PriceSek = 690,
                IsAvailable = true
            },
            new Invention
            {
                Id = 3,
                Title = "Hemlig Låda med Träpinne-Lås",
                Category = "Kuriosa",
                ShortDescription = "Skåp utan synligt handtag som öppnas med en magnetisk trästav.",
                Material = "Valnöt och björk",
                PriceSek = 850,
                IsAvailable = true
            }
        };

        return View(inventions);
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