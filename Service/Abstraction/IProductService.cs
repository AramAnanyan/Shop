using Repository.Repositories;
using Service.Models.Products.Request;
using Service.Models.Products.Response;

namespace Service.Abstraction;

public interface IProductService
{
    Task AddAsync(AddProductsRequestModel model);
    Task DeleteAsync(long id);
    Task<PagedResult<GetProductsResponseModel>> GetAsync(GetProductsRequestModel model);
    Task<GetProductResponseModel> GetByIdAsync(long id);
    Task UpdateAsync(UpdateProductRequestModel model);
}
