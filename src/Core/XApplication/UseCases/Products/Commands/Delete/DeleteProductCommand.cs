using Application.Abstractions.Messaging;

namespace Application.UseCases.Products.Commands.Delete;

public sealed record DeleteProductCommand(Guid ProductId) : ICommand;