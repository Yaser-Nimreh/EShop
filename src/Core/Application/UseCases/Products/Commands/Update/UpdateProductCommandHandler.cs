using Application.Abstractions.Messaging;
using Domain.Entities;
using Domain.Errors;
using Domain.Results;
using Marten;

namespace Application.UseCases.Products.Commands.Update;

internal sealed class UpdateProductCommandHandler(
    IDocumentSession documentSession)
    : ICommandHandler<UpdateProductCommand, UpdateProductCommandResult>
{
    private readonly IDocumentSession _documentSession = documentSession;

    public async Task<Result<UpdateProductCommandResult>> Handle(UpdateProductCommand command, CancellationToken cancellationToken)
    {
        var product = await _documentSession.LoadAsync<Product>(command.Id, cancellationToken);

        if (product is null)
        {
            return Result.Failure<UpdateProductCommandResult>(ProductErrors.NotFound(command.Id));
        }

        product.Update(command.Name, command.Description, command.Price, command.ImagePath, command.Tags, command.CategoryId);

        _documentSession.Update(product);

        await _documentSession.SaveChangesAsync(cancellationToken);

        return new UpdateProductCommandResult(true);
    }
}