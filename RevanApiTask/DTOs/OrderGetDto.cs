namespace RevanApiTask.DTOs;

public class OrderGetDto
{
    public int Id { get; set; }

    public int ItemId { get; set; }

    public string ItemName { get; set; } = string.Empty;

    public int Count { get; set; }

    public decimal TotalAmount { get; set; }

    public DateTime CreatedDate { get; set; }
}
