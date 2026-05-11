using api.DTOs.Products;
using core.Entities;
using core.Interfaces;
using core.Specifications;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProductsController(IGenericRepository<Product> repo) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult> ListProducts(string? search)
    {
        var spec = new ProductSpecification(id: null, search);
        var products = await repo.ListAsync(spec);
        return Ok(products.Select(CreateProductDto).ToList());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult> FindProduct(string id)
    {
        var product = await repo.FindByIdAsync(id);
        if (product is null) return NotFound();

        return Ok(CreateProductDto(product));
    }

    [HttpPost("id")]
    public async Task<ActionResult> AddProduct(PostProductDto model)
    {
        var product = new Product
        {
            ProductName = model.ProductName,
            PricePerPiece = model.PricePerPiece,
            Weight = model.Weight,
            QuantityInPackage = model.QuantityInPackage,
            BestBeforeDate = model.BestBeforeDate,
            ManufacturingDate = model.ManufacturingDate
        };

        repo.Add(product);

        if (await repo.SaveAllAsync()) return StatusCode(201, CreateProductDto(product));

        return StatusCode(500, "Ett server fel inträffade");
    }

    [HttpPut("{id}/price")]
    public async Task<ActionResult> UpdateProductPrice(string id, PutProductPriceDto model)
    {
        var product = await repo.FindByIdAsync(id);
        if (product is null) return NotFound();

        product.PricePerPiece = model.PricePerPiece;
        product.Updated = DateTime.Now;
        repo.Update(product);

        if (await repo.SaveAllAsync()) return NoContent();

        return StatusCode(500, "Ett server fel inträffade");
    }

    private static GetProductDto CreateProductDto(Product product)
    {
        return new GetProductDto
        {
            Id = product.Id,
            ProductName = product.ProductName,
            PricePerPiece = product.PricePerPiece,
            Weight = product.Weight,
            QuantityInPackage = product.QuantityInPackage,
            BestBeforeDate = product.BestBeforeDate,
            ManufacturingDate = product.ManufacturingDate
        };
    }
}
