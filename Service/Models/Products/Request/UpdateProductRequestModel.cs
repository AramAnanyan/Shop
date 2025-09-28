namespace Service.Models.Products.Request;

public sealed record UpdateProductRequestModel(long Id, string Name, decimal Price, List<long> CategoryIds);
