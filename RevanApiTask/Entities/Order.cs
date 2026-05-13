namespace RevanApiTask.Entities;

public class Order
{
    public int Id { get; set; }

    public int ItemId { get; set; }

    public string ItemName { get; set; } = string.Empty;

    public int Count { get; set; }

    public decimal TotalAmount { get; set; }

    public DateTime CreatedDate { get; set; }
}