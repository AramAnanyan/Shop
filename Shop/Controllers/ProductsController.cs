using Microsoft.AspNetCore.Mvc;
using Service.Abstraction;
using Service.Models.Products.Request;

namespace Shop.Controllers;

[Route("api/[controller]")]
[ApiController]
public sealed class ProductsController(IProductService productService) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Add(AddProductsRequestModel model)
    {
        await productService.AddAsync(model);
        return Created();
    }

    [HttpGet("All")]
    public async Task<IActionResult> Get([FromQuery] GetProductsRequestModel model)
    {
        return Ok(await productService.GetAsync(model));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(long id)
    {
        return Ok(await productService.GetByIdAsync(id));
    }

    [HttpPut]
    public async Task<IActionResult> Update(UpdateProductRequestModel model)
    {
        await productService.UpdateAsync(model);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(long id)
    {
        await productService.DeleteAsync(id);
        return NoContent();
    }
}
