namespace RevanApiTask.DTOs;

public class ItemGetDto
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public int StockCount { get; set; }
}