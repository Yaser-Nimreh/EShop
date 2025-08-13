namespace Application.UseCases.Products.Responses;

public sealed record ProductResponse(
    Guid Id,
    string Name,
    string Description,
    decimal Price,
    List<string> Tags,
    string ImagePath,
    Guid CategoryId);