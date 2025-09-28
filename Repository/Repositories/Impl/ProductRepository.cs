using Microsoft.EntityFrameworkCore;
using Repository.Entities;
using Repository.Repositories.Abstraction;
using Repository.SQL;
using System.Linq.Expressions;

namespace Repository.Repositories.Impl;

public sealed class ProductRepository(SqlDbContext context) : IProductRepository
{
    public async Task AddAsync(Product product)
    {
        await context.Products.AddAsync(product);
        await context.SaveChangesAsync();
    }

    public async Task<TResult> GetByIdAsync<TResult>(long id, Expression<Func<Product, TResult>> select)
    {
        return await context.Products.Where(x => x.Id == id)
            .Include(x => x.Categories).ThenInclude(x => x.Category)
            .Select(select).FirstOrDefaultAsync();
    }

    public async Task<PagedResult<TResult>> GetAsync<TResult>(Expression<Func<Product, bool>> filter,
        Expression<Func<Product, TResult>> select,int pageNumber,int pageSize)
    {
        return await context.Products.Where(filter)
            .Select(select).GetPagedAsync(pageNumber,pageSize);
    }

    public async Task UpdateAsync(Product product)
    {
        context.Products.Update(product);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Product product)
    {
        context.Products.Remove(product);
        await context.SaveChangesAsync();
    }
}
