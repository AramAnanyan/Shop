namespace Service.Models.Categories.Request;

public sealed record GetCategoriesRequestModel(long? Id, string Name, List<long> ProductIds,int PageSize,int PageCount);
