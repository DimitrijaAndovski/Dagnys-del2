using core.Entities;

namespace core.Specifications;

public class ProductSpecification : BaseSpecification<Product>
{
    public ProductSpecification(string? id, string? search)
        : base(x =>
            (string.IsNullOrEmpty(id) || x.Id == id) &&
            (string.IsNullOrEmpty(search) || x.ProductName.ToLower().Contains(search.ToLower())))
    {
        UserOrderByAscending(x => x.ProductName);
    }
}
