using Application.Abstractions.Messaging;
using Domain.Entities;
using Domain.Results;
using Marten;

namespace Application.UseCases.Categories.Commands.Create;

internal sealed class CreateCategoryCommandHandler(
    IDocumentSession documentSession)
    : ICommandHandler<CreateCategoryCommand, CreateCategoryCommandResult>
{
    private readonly IDocumentSession _documentSession = documentSession;

    public async Task<Result<CreateCategoryCommandResult>> Handle(CreateCategoryCommand command, CancellationToken cancellationToken)
    {
        var categoryResult = Category.Create(Guid.NewGuid(), command.Name, command.Description);

        if (categoryResult.IsFailure)
        {
            return Result.Failure<CreateCategoryCommandResult>(categoryResult.Errors);
        }

        var category = categoryResult.Value;

        _documentSession.Store(category);

        await _documentSession.SaveChangesAsync(cancellationToken);

        return new CreateCategoryCommandResult(category.Id);
    }
}