using Application.Abstractions.Messaging;
using Domain.Entities;
using Domain.Errors;
using Domain.Results;
using Marten;

namespace Application.UseCases.Products.Commands.Delete;

internal sealed class DeleteProductCommandHandler(
    IDocumentSession documentSession)
    : ICommandHandler<DeleteProductCommand, DeleteProductCommandResult>
{
    private readonly IDocumentSession _documentSession = documentSession;

    public async Task<Result<DeleteProductCommandResult>> Handle(DeleteProductCommand command, CancellationToken cancellationToken)
    {
        var product = await _documentSession.LoadAsync<Product>(command.Id, cancellationToken);

        if (product is null)
        {
            return Result.Failure<DeleteProductCommandResult>(ProductErrors.NotFound(command.Id));
        }

        _documentSession.Delete<Product>(command.Id);

        await _documentSession.SaveChangesAsync(cancellationToken);

        return new DeleteProductCommandResult(true);
    }
}