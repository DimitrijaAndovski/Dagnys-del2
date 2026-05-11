using api.DTOs.Orders;
using core.Entities;
using core.Interfaces;
using core.Specifications;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class OrdersController(
    IGenericRepository<Order> orderRepo,
    IGenericRepository<Customer> customerRepo,
    IGenericRepository<Product> productRepo) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult> ListOrders(string? orderNumber, DateTime? orderDate)
    {
        var spec = new OrderSpecification(id: null, orderNumber, orderDate);
        var orders = await orderRepo.ListAsync(spec);

        var model = orders.Select(order => new GetOrdersDto
        {
            Id = order.Id,
            OrderNumber = order.OrderNumber,
            OrderDate = order.OrderDate,
            CustomerId = order.CustomerId,
            CustomerName = order.Customer?.StoreName ?? string.Empty,
            TotalPrice = order.OrderItems.Sum(item => item.Quantity * item.Price)
        }).ToList();

        return Ok(model);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult> FindOrder(string id)
    {
        var spec = new OrderSpecification(id, orderNumber: null, orderDate: null);
        var order = await orderRepo.FindAsync(spec);
        if (order is null) return NotFound();

        return Ok(CreateOrderDto(order));
    }

    [HttpPost]
    public async Task<ActionResult> AddOrder(PostOrderDto model)
    {
        var customer = await customerRepo.FindByIdAsync(model.CustomerId);
        if (customer is null) return BadRequest("Kunden finns inte");

        if (!model.OrderItems.Any()) return BadRequest("Beställningen saknar produkter");

        var order = new Order
        {
            OrderNumber = model.OrderNumber,
            OrderDate = model.OrderDate,
            CustomerId = model.CustomerId
        };

        foreach (var item in model.OrderItems)
        {
            var product = await productRepo.FindByIdAsync(item.ProductId);
            if (product is null) return BadRequest("Produkten finns inte");

            order.OrderItems.Add(new OrderItem
            {
                ProductId = product.Id,
                Quantity = item.Quantity,
                Price = product.PricePerPiece
            });
        }

        orderRepo.Add(order);

        if (await orderRepo.SaveAllAsync()) return StatusCode(201);

        return StatusCode(500, "Ett server fel inträffade");
    }

    private static GetOrderDto CreateOrderDto(Order order)
    {
        var items = order.OrderItems.Select(item => new GetOrderItemDto
        {
            ProductId = item.ProductId,
            ProductName = item.Product?.ProductName ?? string.Empty,
            Quantity = item.Quantity,
            Price = item.Price,
            TotalPrice = item.Quantity * item.Price
        }).ToList();

        return new GetOrderDto
        {
            Id = order.Id,
            OrderNumber = order.OrderNumber,
            OrderDate = order.OrderDate,
            CustomerId = order.CustomerId,
            CustomerName = order.Customer?.StoreName ?? string.Empty,
            OrderItems = items,
            TotalPrice = items.Sum(item => item.TotalPrice)
        };
    }
}
