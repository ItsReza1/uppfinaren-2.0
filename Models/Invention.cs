namespace uppfinnaren.web.Models;

public class Invention
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string ShortDescription { get; set; } = string.Empty;
    public string Material { get; set; } = string.Empty;
    public decimal PriceSek { get; set; }
    public bool IsAvailable { get; set; } = true;
}