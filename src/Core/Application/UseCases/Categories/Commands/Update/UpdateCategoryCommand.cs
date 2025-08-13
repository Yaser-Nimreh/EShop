using Application.Abstractions.Messaging;

namespace Application.UseCases.Categories.Commands.Update;

public sealed record UpdateCategoryCommand(
    Guid Id,
    string Name,
    string Description)
    : ICommand<UpdateCategoryCommandResult>;