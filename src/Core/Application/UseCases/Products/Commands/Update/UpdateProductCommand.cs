using Application.Abstractions.Messaging;

namespace Application.UseCases.Products.Commands.Update;

public sealed record UpdateProductCommand(
    Guid Id,
    string Name,
    string Description,
    decimal Price,
    List<string> Tags,
    string ImagePath,
    Guid CategoryId)
    : ICommand<UpdateProductCommandResult>;