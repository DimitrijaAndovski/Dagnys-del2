namespace core.Entities;

public class Product : BaseEntity
{
    public string ProductName { get; set; } = string.Empty;
    public decimal PricePerPiece { get; set; }
    public double Weight { get; set; }
    public int QuantityInPackage { get; set; }
    public DateTime BestBeforeDate { get; set; }
    public DateTime ManufacturingDate { get; set; }
    public ICollection<OrderItem> OrderItems { get; set; } = [];
}
