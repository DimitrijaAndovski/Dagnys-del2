namespace api.DTOs.Orders;

public class GetOrderDto
{
    public string Id { get; set; } = string.Empty;
    public string OrderNumber { get; set; } = string.Empty;
    public DateTime OrderDate { get; set; }
    public string CustomerId { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public IList<GetOrderItemDto> OrderItems { get; set; } = [];
    public decimal TotalPrice { get; set; }
}
