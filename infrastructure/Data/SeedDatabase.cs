using System.Text.Json;
using core.Entities;

namespace infrastructure.Data;

public class SeedDatabase
{
    private static readonly JsonSerializerOptions options = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public static async Task SeedAsync(DagnysContext context)
    {
        var jsonPath = Path.Combine(Directory.GetCurrentDirectory(), "..", "infrastructure", "Data", "Json");

        if (!context.Products.Any())
        {
            var json = await File.ReadAllTextAsync(Path.Combine(jsonPath, "Products.json"));
            var products = JsonSerializer.Deserialize<List<Product>>(json, options);

            if (products is not null)
            {
                await context.Products.AddRangeAsync(products);
                await context.SaveChangesAsync();
            }
        }

        if (!context.Customers.Any())
        {
            var json = await File.ReadAllTextAsync(Path.Combine(jsonPath, "Customers.json"));
            var customers = JsonSerializer.Deserialize<List<Customer>>(json, options);

            if (customers is not null)
            {
                await context.Customers.AddRangeAsync(customers);
                await context.SaveChangesAsync();
            }
        }

        if (!context.Orders.Any())
        {
            var json = await File.ReadAllTextAsync(Path.Combine(jsonPath, "Order.json"));
            var orders = JsonSerializer.Deserialize<List<Order>>(json, options);

            if (orders is not null)
            {
                await context.Orders.AddRangeAsync(orders);
                await context.SaveChangesAsync();
            }
        }

        if (!context.OrderItems.Any())
        {
            var json = await File.ReadAllTextAsync(Path.Combine(jsonPath, "OrderItems.json"));
            var orderItems = JsonSerializer.Deserialize<List<OrderItem>>(json, options);

            if (orderItems is not null)
            {
                await context.OrderItems.AddRangeAsync(orderItems);
                await context.SaveChangesAsync();
            }
        }
    }
}