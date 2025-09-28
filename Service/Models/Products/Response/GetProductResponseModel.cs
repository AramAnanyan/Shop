namespace Service.Models.Products.Response;

public sealed record GetProductResponseModel(long Id, string Name, List<CategoryResponseModel> Categories);
public sealed record CategoryResponseModel(long Id, string Name);
