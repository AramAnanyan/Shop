
namespace Repository.Repositories.Abstraction;

public interface IProductCategoryRepository
{
    Task RemoveCategoriesFromProductAsync(long productId);
}
