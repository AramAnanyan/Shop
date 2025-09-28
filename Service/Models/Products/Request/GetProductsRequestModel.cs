namespace Service.Models.Products.Request;

public sealed record GetProductsRequestModel(long? Id, string Name, decimal? PriceFrom, decimal? PriceTo,long? CategoryId, int PageSize, int PageCount);
