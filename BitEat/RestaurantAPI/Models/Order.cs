namespace RestaurantAPI.Models;

public class Order
{
    public int Id { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public int TableNumber { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? PaidAt { get; set; }
    public List<OrderItem> Items { get; set; } = new();

    public decimal Total => Items.Sum(i => i.Total);
    public string Status { get; set; } = "Open";

    public bool IsPaid => Status == "Paid";
}
