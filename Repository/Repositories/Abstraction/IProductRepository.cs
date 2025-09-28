using Repository.Entities;
using System.Linq.Expressions;

namespace Repository.Repositories.Abstraction;

public interface IProductRepository
{
    Task AddAsync(Product product);
    Task DeleteAsync(Product product);
    Task<PagedResult<TResult>> GetAsync<TResult>(Expression<Func<Product, bool>> filter, Expression<Func<Product, TResult>> select, int pageNumber, int pageSize);
    Task<TResult> GetByIdAsync<TResult>(long id, Expression<Func<Product, TResult>> select);
    Task UpdateAsync(Product product);
}
