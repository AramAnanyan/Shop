using Microsoft.AspNetCore.Mvc;
using Service.Abstraction;
using Service.Models.Categories.Request;

namespace Shop.Controllers;

[Route("api/[controller]")]
[ApiController]
public sealed class CategoriesController(ICategoryService categoryService) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Add(AddCategoriesRequestModel model)
    {
        await categoryService.AddAsync(model);
        return Created();
    }

    [HttpGet("All")]
    public async Task<IActionResult> Get([FromQuery]GetCategoriesRequestModel model)
    {
        return Ok(await categoryService.GetAsync(model));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(long id)
    {
        return Ok(await categoryService.GetByIdAsync(id));
    }

    [HttpPut]
    public async Task<IActionResult> Update(UpdateCategoryRequestModel model)
    { 
        await categoryService.UpdateAsync(model);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(long id)
    {
        await categoryService.DeleteAsync(id);
        return NoContent();
    }
}
