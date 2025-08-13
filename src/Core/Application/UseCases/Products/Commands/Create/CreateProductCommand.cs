using Application.Abstractions.Messaging;

namespace Application.UseCases.Products.Commands.Create;

public sealed record CreateProductCommand(
    string Name,
    string Description,
    decimal Price,
    List<string> Tags,
    string ImagePath,
    Guid CategoryId)
    : ICommand<CreateProductCommandResult>;