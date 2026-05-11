namespace api.DTOs.Products;

public class BaseProductDto
{
    public string ProductName { get; set; } = string.Empty;
    public decimal PricePerPiece { get; set; }
    public double Weight { get; set; }
    public int QuantityInPackage { get; set; }
    public DateTime BestBeforeDate { get; set; }
    public DateTime ManufacturingDate { get; set; }
}
