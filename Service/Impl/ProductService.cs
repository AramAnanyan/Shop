using Repository.Entities;
using Repository.Repositories;
using Repository.Repositories.Abstraction;
using Repository.Repositories.Impl;
using Service.Abstraction;
using Service.Models.Categories.Request;
using Service.Models.Products.Request;
using Service.Models.Products.Response;

namespace Service.Impl;

public sealed class ProductService(IProductRepository productRepository, IProductCategoryRepository productCategoryRepository) : IProductService
{
    public async Task AddAsync(AddProductsRequestModel model)
    {
        await productRepository.AddAsync(new Product
        {
            Name = model.Name,
            Price = model.Price,
            Categories = [..model.CategoryIds.Select(categoryId => new ProductCategory
            {
                CategoryId = categoryId,
            })]
        });
    }

    public async Task<PagedResult<GetProductsResponseModel>> GetAsync(GetProductsRequestModel model)
    {
        return await productRepository.GetAsync(x =>
            (model.Id == null || model.Id == x.Id) &&
            (model.Name == null || x.Name.Contains(model.Name)) &&
            (model.PriceFrom == null || x.Price >= model.PriceFrom) &&
            (model.PriceTo == null || x.Price <= model.PriceTo) &&
            (model.CategoryId == null || x.Categories.Select(x => x.CategoryId).Contains(model.CategoryId.Value)),
        x => new GetProductsResponseModel(x.Id, x.Name, x.Price),model.PageSize,model.PageCount);
    }

    public async Task<GetProductResponseModel> GetByIdAsync(long id)
    {
        return await productRepository.GetByIdAsync(id,
        x => new GetProductResponseModel(x.Id, x.Name,
            x.Categories
            .Select(x => new CategoryResponseModel(x.CategoryId, x.Category.Name))
            .ToList()));
    }

    public async Task UpdateAsync(UpdateProductRequestModel model)
    {
        var product = await productRepository.GetByIdAsync(model.Id,
        x => new Product
        {
            Id = x.Id,
            Name = x.Name,
            Price = x.Price,
            Categories = x.Categories
        });

        product.Name = model.Name;
        product.Price = model.Price;

        await productCategoryRepository.RemoveCategoriesFromProductAsync(model.Id);
        product.Categories = [.. model.CategoryIds.Select(x => new ProductCategory
        {
            CategoryId = x
        })];

        await productRepository.UpdateAsync(product);
    }

    public async Task DeleteAsync(long id)
    {
        var product = await productRepository.GetByIdAsync(id,
        x => new Product
        {
            Id = x.Id,
            Name = x.Name,
            Price = x.Price,
            Categories = x.Categories
        });

        await productRepository.DeleteAsync(product);
    }
}
