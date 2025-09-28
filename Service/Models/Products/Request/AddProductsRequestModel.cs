namespace Service.Models.Products.Request;

public sealed record AddProductsRequestModel(string Name, decimal Price, List<long> CategoryIds);
