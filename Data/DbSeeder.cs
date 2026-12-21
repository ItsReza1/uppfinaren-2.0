using uppfinnaren.web.Models;

namespace uppfinnaren.web.Data;

public static class DbSeeder
{
    public static void Seed(AppDbContext context)
    {
        if (context.Inventions.Any())
        {
            return;
        }

        var categories = new[]
        {
            ("Tavlor", "Träsnitt", "Ek och björk", 750m),
            ("Skulpturer", "Figur", "Lindträ", 1200m),
            ("Smycken", "Brosch", "Masurbjörk", 420m),
            ("Kök", "Redskap", "Bok", 390m)
        };

        var items = new List<Invention>();
        var id = 1;

        foreach (var (category, prefix, material, basePrice) in categories)
        {
            for (var i = 1; i <= 4; i++)
            {
                items.Add(new Invention
                {
                    Id = id,
                    Title = $"{prefix} #{i} ({category})",
                    Category = category,
                    ShortDescription = $"Handgjort alster i kategorin {category.ToLower()} – del {i}.",
                    Material = material,
                    PriceSek = basePrice + (i * 50),
                    IsAvailable = true
                });
                id++;
            }
        }

        context.Inventions.AddRange(items);
        context.SaveChanges();
    }
}