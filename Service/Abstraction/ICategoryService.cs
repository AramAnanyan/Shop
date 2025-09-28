using Repository.Repositories;
using Service.Models.Categories.Request;
using Service.Models.Categories.Response;
using Service.Models.Products.Request;
using Service.Models.Products.Response;

namespace Service.Abstraction;

public interface ICategoryService
{
    Task AddAsync(AddCategoriesRequestModel model);
    Task<PagedResult<GetCategoriesResponseModel>> GetAsync(GetCategoriesRequestModel model);
    Task<GetCategoriesResponseModel> GetByIdAsync(long id);
    Task UpdateAsync(UpdateCategoryRequestModel model);
    Task DeleteAsync(long id);
}
