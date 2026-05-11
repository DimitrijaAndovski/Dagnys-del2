namespace core.Entities;

public class Customer : BaseEntity
{
    public string StoreName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string ContactPerson { get; set; } = string.Empty;
    public string DeliveryAddress { get; set; } = string.Empty;
    public string InvoiceAddress { get; set; } = string.Empty;
    public ICollection<Order> Orders { get; set; } = [];
}
