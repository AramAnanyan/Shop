using Repository.Entities;
using Repository.Repositories;
using Repository.Repositories.Abstraction;
using Repository.Repositories.Impl;
using Service.Abstraction;
using Service.Models.Categories.Request;
using Service.Models.Categories.Response;

namespace Service.Impl;

public sealed class CategoryService(ICategoryRepository categoryRepository) : ICategoryService
{
    public async Task AddAsync(AddCategoriesRequestModel model)
    {
        await categoryRepository.AddAsync(new Category
        {
            Name = model.Name
        });
    }

    public async Task DeleteAsync(long id)
    {
        var category = await categoryRepository.GetByIdAsync(id,
        x => new Category
        {
            Id = x.Id,
            Name = x.Name,
            Products = x.Products
        });
        
        await categoryRepository.DeleteAsync(category);
    }

    public async Task<PagedResult<GetCategoriesResponseModel>> GetAsync(GetCategoriesRequestModel model)
    {
        return await categoryRepository.GetAsync(x =>
        (model.Id == null || x.Id == model.Id) &&
        (model.Name == null || x.Name.Contains(model.Name)) &&
        (model.ProductIds == null || model.ProductIds.All(a => x.Products.Select(s => s.ProductId).Any(z => z == a))),
        x=>new GetCategoriesResponseModel(x.Id, x.Name,x.Products.Select(x=>x.Product).Select(s=>new ProductResponse(s.Id,s.Name)).ToList()), model.PageSize, model.PageCount);
    }

    public async Task<GetCategoriesResponseModel> GetByIdAsync(long id)
    {
        return await categoryRepository.GetByIdAsync(id,
        x => new GetCategoriesResponseModel(x.Id, x.Name,
            x.Products.Select(x => x.Product).Select(s => new ProductResponse(s.Id, s.Name)).ToList()));
    }

    public async Task UpdateAsync(UpdateCategoryRequestModel model)
    {
        var category = await categoryRepository.GetByIdAsync(model.Id, x => new Category { 
        Id = x.Id,
        Name = x.Name,
        });
        category.Name = model.Name;
        await categoryRepository.UpdateAsync(category);
    }
}
