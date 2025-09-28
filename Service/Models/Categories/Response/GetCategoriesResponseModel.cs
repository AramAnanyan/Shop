namespace Service.Models.Categories.Response;

public sealed record GetCategoriesResponseModel(long Id, string Name, List<ProductResponse> Products);

public sealed record ProductResponse(long Id, string Name);
