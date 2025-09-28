using Microsoft.CodeAnalysis;
using Microsoft.EntityFrameworkCore;
using Repository.Entities;
using Repository.Repositories.Abstraction;
using Repository.SQL;

namespace Repository.Repositories.Impl;

public sealed class ProductCategoryRepository(SqlDbContext context) : IProductCategoryRepository
{
    public async Task RemoveCategoriesFromProductAsync(long productId)
    {
        await context.ProductCategories.Where(x => x.ProductId == productId).ExecuteDeleteAsync();
    }
}
