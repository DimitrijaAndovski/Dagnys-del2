using System.ComponentModel.DataAnnotations.Schema;

namespace core.Entities;

public class OrderItem : BaseEntity
{
    public string OrderId { get; set; } = string.Empty;
    public Order? Order { get; set; }
    public string ProductId { get; set; } = string.Empty;
    public Product? Product { get; set; }
    public int Quantity { get; set; }
    public decimal Price { get; set; }
    [NotMapped]
    public decimal TotalPrice => Quantity * Price;
}
