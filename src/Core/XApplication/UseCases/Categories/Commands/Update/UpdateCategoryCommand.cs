using Application.Abstractions.Messaging;

namespace Application.UseCases.Categories.Commands.Update;

public sealed record UpdateCategoryCommand(
    string Name,
    string Description)
    : ICommand;