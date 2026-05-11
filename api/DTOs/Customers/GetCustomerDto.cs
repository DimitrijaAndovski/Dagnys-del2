namespace api.DTOs.Customers;

public class GetCustomerDto : BaseCustomerDto
{
    public string Id { get; set; } = string.Empty;
    public IList<CustomerOrderDto> Orders { get; set; } = [];
}
