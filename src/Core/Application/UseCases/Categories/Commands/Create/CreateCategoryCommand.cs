using Application.Abstractions.Messaging;

namespace Application.UseCases.Categories.Commands.Create;

public sealed record CreateCategoryCommand(
    string Name,
    string Description) 
    : ICommand<CreateCategoryCommandResult>;