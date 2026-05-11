namespace core.Entities;

public class Order : BaseEntity
{
    public DateTime OrderDate { get; set; } = DateTime.Now;
    public string OrderNumber { get; set; } = string.Empty;
    public string CustomerId { get; set; } = string.Empty;
    public Customer? Customer { get; set; }
    public ICollection<OrderItem> OrderItems { get; set; } = [];
}
