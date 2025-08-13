namespace Application.UseCases.Categories.Responses;

public sealed record CategoryResponse(
    Guid Id,
    string Name,
    string Description);