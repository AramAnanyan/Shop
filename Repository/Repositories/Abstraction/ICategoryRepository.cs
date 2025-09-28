using Repository.Entities;
using System.Linq.Expressions;

namespace Repository.Repositories.Abstraction;

public interface ICategoryRepository
{
    Task AddAsync(Category Category);
    Task DeleteAsync(Category Category);
    Task<PagedResult<TResult>> GetAsync<TResult>(Expression<Func<Category, bool>> filter, Expression<Func<Category, TResult>> select,int pageSize,int pageCount);
    Task<TResult> GetByIdAsync<TResult>(long id, Expression<Func<Category, TResult>> select);
    Task UpdateAsync(Category Category);
}
