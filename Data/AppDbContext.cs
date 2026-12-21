using Microsoft.EntityFrameworkCore;
using uppfinnaren.web.Models;

namespace uppfinnaren.web.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Invention> Inventions => Set<Invention>();
}