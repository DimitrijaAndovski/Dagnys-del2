using api.DTOs.Customers;
using core.Entities;
using core.Interfaces;
using core.Specifications;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CustomersController(IGenericRepository<Customer> repo) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult> ListCustomers(string? search)
    {
        var spec = new CustomerSpecification(id: null, search);
        var customers = await repo.ListAsync(spec);
        return Ok(customers.Select(CreateCustomerListDto).ToList());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult> FindCustomer(string id)
    {
        var spec = new CustomerSpecification(id, search: null, includeOrders: true);
        var customer = await repo.FindAsync(spec);
        if (customer is null) return NotFound();

        return Ok(CreateCustomerDto(customer));
    }

    [HttpGet("{id}/products")]
    public async Task<ActionResult> FindCustomerProducts(string id)
    {
        var spec = new CustomerSpecification(id, search: null, includeOrders: true);
        var customer = await repo.FindAsync(spec);
        if (customer is null) return NotFound();

        var products = customer.Orders
            .SelectMany(order => order.OrderItems)
            .Where(item => item.Product is not null)
            .GroupBy(item => new { item.ProductId, item.Product!.ProductName })
            .Select(group => new CustomerProductDto
            {
                ProductId = group.Key.ProductId,
                ProductName = group.Key.ProductName,
                Quantity = group.Sum(item => item.Quantity),
                Price = group.Last().Price,
                TotalPrice = group.Sum(item => item.Quantity * item.Price)
            })
            .ToList();

        return Ok(products);
    }

    [HttpPost]
    public async Task<ActionResult> AddCustomer(PostCustomerDto model)
    {
        var customer = new Customer
        {
            StoreName = model.StoreName,
            Phone = model.Phone,
            Email = model.Email,
            ContactPerson = model.ContactPerson,
            DeliveryAddress = model.DeliveryAddress,
            InvoiceAddress = model.InvoiceAddress
        };

        repo.Add(customer);

        if (await repo.SaveAllAsync()) return StatusCode(201, CreateCustomerDto(customer));

        return StatusCode(500, "Ett server fel inträffade");
    }

    [HttpPut("{id}/contactperson")]
    public async Task<ActionResult> UpdateContactPerson(string id, PutCustomerContactDto model)
    {
        var customer = await repo.FindByIdAsync(id);
        if (customer is null) return NotFound();

        customer.ContactPerson = model.ContactPerson;
        customer.Updated = DateTime.Now;
        repo.Update(customer);

        if (await repo.SaveAllAsync()) return NoContent();

        return StatusCode(500, "Ett server fel inträffade");
    }

    private static GetCustomersDto CreateCustomerListDto(Customer customer)
    {
        return new GetCustomersDto
        {
            Id = customer.Id,
            StoreName = customer.StoreName,
            Phone = customer.Phone,
            Email = customer.Email,
            ContactPerson = customer.ContactPerson,
            DeliveryAddress = customer.DeliveryAddress,
            InvoiceAddress = customer.InvoiceAddress
        };
    }

    private static GetCustomerDto CreateCustomerDto(Customer customer)
    {
        return new GetCustomerDto
        {
            Id = customer.Id,
            StoreName = customer.StoreName,
            Phone = customer.Phone,
            Email = customer.Email,
            ContactPerson = customer.ContactPerson,
            DeliveryAddress = customer.DeliveryAddress,
            InvoiceAddress = customer.InvoiceAddress,
            Orders = customer.Orders.Select(order => new CustomerOrderDto
            {
                Id = order.Id,
                OrderNumber = order.OrderNumber,
                OrderDate = order.OrderDate,
                TotalPrice = order.OrderItems.Sum(item => item.Quantity * item.Price)
            }).ToList()
        };
    }
}
