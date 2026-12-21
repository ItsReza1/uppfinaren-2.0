using Microsoft.EntityFrameworkCore;
using uppfinnaren.web.Models;

namespace uppfinnaren.web.Data;

public class InventionCatalogService
{
    private readonly AppDbContext _context;

    public InventionCatalogService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Invention>> GetAllAsync() =>
        await _context.Inventions.OrderBy(i => i.Id).ToListAsync();

    public async Task<List<Invention>> GetByCategoryAsync(string category) =>
        await _context.Inventions
            .Where(i => i.Category.ToLower() == category.ToLower())
            .OrderBy(i => i.Id)
            .ToListAsync();

    public async Task<List<string>> GetCategoriesAsync() =>
        await _context.Inventions
            .Select(i => i.Category)
            .Distinct()
            .OrderBy(c => c)
            .ToListAsync();
}