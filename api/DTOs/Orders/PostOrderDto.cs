namespace api.DTOs.Orders;

public class PostOrderDto
{
    public string OrderNumber { get; set; } = string.Empty;
    public DateTime OrderDate { get; set; } = DateTime.Now;
    public string CustomerId { get; set; } = string.Empty;
    public IList<PostOrderItemDto> OrderItems { get; set; } = [];
}
