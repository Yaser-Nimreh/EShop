using Application.Abstractions.Messaging;
using Domain.Entities;
using Domain.Errors;
using Domain.Results;
using Marten;

namespace Application.UseCases.Categories.Commands.Delete;

internal sealed class DeleteCategoryCommandHandler(
    IDocumentSession documentSession)
    : ICommandHandler<DeleteCategoryCommand, DeleteCategoryCommandResult>
{
    private readonly IDocumentSession _documentSession = documentSession;

    public async Task<Result<DeleteCategoryCommandResult>> Handle(DeleteCategoryCommand command, CancellationToken cancellationToken)
    {
        var category = await _documentSession.LoadAsync<Category>(command.Id, cancellationToken);

        if (category is null)
        {
            return Result.Failure<DeleteCategoryCommandResult>(CategoryErrors.NotFound(command.Id));
        }

        _documentSession.Delete<Category>(command.Id); // 1

        //_documentSession.DeleteWhere<Category>(c => c.Id == command.Id); // 2

        //_documentSession.Delete(category); // 3

        //_documentSession.HardDelete<Category>(command.Id); // 4

        await _documentSession.SaveChangesAsync(cancellationToken);

        return new DeleteCategoryCommandResult(true);
    }
}