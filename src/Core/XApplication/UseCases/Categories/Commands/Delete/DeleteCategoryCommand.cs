using Application.Abstractions.Messaging;

namespace Application.UseCases.Categories.Commands.Delete;

public sealed record DeleteCategoryCommand(Guid CategoryId) : ICommand;