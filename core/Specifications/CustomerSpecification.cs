using core.Entities;

namespace core.Specifications;

public class CustomerSpecification : BaseSpecification<Customer>
{
    public CustomerSpecification(string? id, string? search, bool includeOrders = false)
        : base(x =>
            (string.IsNullOrEmpty(id) || x.Id == id) &&
            (string.IsNullOrEmpty(search) || x.StoreName.ToLower().Contains(search.ToLower()) || x.ContactPerson.ToLower().Contains(search.ToLower())))
    {
        if (includeOrders)
        {
            AddInclude("Orders");
            AddInclude("Orders.OrderItems");
            AddInclude("Orders.OrderItems.Product");
        }

        UserOrderByAscending(x => x.StoreName);
    }
}
