using core.Entities;

namespace core.Specifications;

public class OrderSpecification : BaseSpecification<Order>
{
    public OrderSpecification(string? id, string? orderNumber, DateTime? orderDate)
        : base(x =>
            (string.IsNullOrEmpty(id) || x.Id == id) &&
            (string.IsNullOrEmpty(orderNumber) || x.OrderNumber == orderNumber) &&
            (!orderDate.HasValue || x.OrderDate >= orderDate.Value.Date && x.OrderDate < orderDate.Value.Date.AddDays(1)))
    {
        AddInclude("Customer");
        AddInclude("OrderItems");
        AddInclude("OrderItems.Product");
        UserOrderByDescending(x => x.OrderDate);
    }
}
