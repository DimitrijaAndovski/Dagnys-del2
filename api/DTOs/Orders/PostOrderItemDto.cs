namespace api.DTOs.Orders;

public class PostOrderItemDto
{
    public string ProductId { get; set; } = string.Empty;
    public int Quantity { get; set; }
}
