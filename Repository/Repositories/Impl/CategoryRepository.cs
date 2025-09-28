using Microsoft.EntityFrameworkCore;
using Repository.Entities;
using Repository.Repositories.Abstraction;
using Repository.SQL;
using System.Linq.Expressions;

namespace Repository.Repositories.Impl;

public sealed class CategoryRepository(SqlDbContext context) : ICategoryRepository
{
    public async Task AddAsync(Category Category)
    {
        await context.Categories.AddAsync(Category);
        await context.SaveChangesAsync();
    }

    public async Task<TResult> GetByIdAsync<TResult>(long id, Expression<Func<Category, TResult>> select)
    {
        return await context.Categories.Where(x => x.Id == id).Select(select).FirstOrDefaultAsync();
    }

    public async Task<PagedResult<TResult>> GetAsync<TResult>(Expression<Func<Category, bool>> filter, Expression<Func<Category, TResult>> select,int pageSize,int pageCount)
    {
        return await context.Categories.Where(filter).Select(select).GetPagedAsync(pageSize,pageCount);
    }

    public async Task UpdateAsync(Category Category)
    {
        context.Categories.Update(Category);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Category Category)
    {
        context.Categories.Remove(Category);
        await context.SaveChangesAsync();
    }
}
