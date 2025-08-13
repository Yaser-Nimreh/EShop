using Application.Abstractions.Messaging;
using Domain.Entities;
using Domain.Errors;
using Domain.Results;
using Marten;

namespace Application.UseCases.Categories.Commands.Update;

internal sealed class UpdateCategoryCommandHandler(
    IDocumentSession documentSession
/*    IDocumentStore documentStore*/)
    : ICommandHandler<UpdateCategoryCommand, UpdateCategoryCommandResult>
{
    private readonly IDocumentSession _documentSession = documentSession;
    //private readonly IDocumentSession _documentSession = documentStore.DirtyTrackedSession(); // 3

    public async Task<Result<UpdateCategoryCommandResult>> Handle(UpdateCategoryCommand command, CancellationToken cancellationToken)
    {
        var category = await _documentSession.LoadAsync<Category>(command.Id, cancellationToken);

        if (category is null)
        {
            return Result.Failure<UpdateCategoryCommandResult>(CategoryErrors.NotFound(command.Id));
        }

        category.Update(command.Name, command.Description);

        //_documentSession.Store(category); // 1

        _documentSession.Update(category); // 2

        await _documentSession.SaveChangesAsync(cancellationToken);

        return new UpdateCategoryCommandResult(true);
    }
}