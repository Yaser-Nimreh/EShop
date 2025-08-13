using Application.Abstractions.Messaging;
using Application.UseCases.Categories.Responses;
using Domain.Entities;
using Domain.Errors;
using Domain.Results;
using Mapster;
using Marten;

namespace Application.UseCases.Categories.Queries.GetById;

internal sealed class GetCategoryByIdQueryHandler(
    IQuerySession querySession)
    : IQueryHandler<GetCategoryByIdQuery, GetCategoryByIdQueryResult>
{
    private readonly IQuerySession _querySession = querySession;

    public async Task<Result<GetCategoryByIdQueryResult>> Handle(GetCategoryByIdQuery query, CancellationToken cancellationToken)
    {
        var _category = await _querySession
            .Query<Category>()
            .SingleOrDefaultAsync(c => c.Id == query.Id, cancellationToken);

        if (_category is null)
        {
            return Result.Failure<GetCategoryByIdQueryResult>(CategoryErrors.NotFound(query.Id));
        }

        var category = _category.Adapt<CategoryResponse>();

        return new GetCategoryByIdQueryResult(category);
    }
}