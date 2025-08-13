using Application.Abstractions.Messaging;
using Domain.Entities;
using Domain.Results;
using Marten;

namespace Application.UseCases.Products.Commands.Create;

internal sealed class CreateProductCommandHandler(
    IDocumentSession documentSession)
    : ICommandHandler<CreateProductCommand, CreateProductCommandResult>
{
    private readonly IDocumentSession _documentSession = documentSession;

    public async Task<Result<CreateProductCommandResult>> Handle(CreateProductCommand command, CancellationToken cancellationToken)
    {
        var productResult = Product.Create(
            Guid.NewGuid(),
            command.Name,
            command.Description,
            command.Price,
            command.Tags,
            command.ImagePath,
            command.CategoryId);

        if (productResult.IsFailure)
        {
            return Result.Failure<CreateProductCommandResult>(productResult.Errors);
        }

        var product = productResult.Value;

        _documentSession.Store(product);

        await _documentSession.SaveChangesAsync(cancellationToken);

        return new CreateProductCommandResult(product.Id);
    }
}