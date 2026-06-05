namespace AmirsShop.Models;

public class Order
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int ProductId { get; set; }

    public decimal PaidPrice { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}