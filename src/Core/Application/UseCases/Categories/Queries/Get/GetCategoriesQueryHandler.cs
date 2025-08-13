using Application.Abstractions.Messaging;
using Application.UseCases.Categories.Responses;
using Domain.Entities;
using Domain.Pagination;
using Domain.Results;
using Mapster;
using Marten;

namespace Application.UseCases.Categories.Queries.Get;

internal sealed class GetCategoriesQueryHandler(
    IQuerySession querySession)
    : IQueryHandler<GetCategoriesQuery, GetCategoriesQueryResult>
{
    private readonly IQuerySession _querySession = querySession;

    public async Task<Result<GetCategoriesQueryResult>> Handle(GetCategoriesQuery query, CancellationToken cancellationToken)
    {
        var pageIndex = query.PaginationRequest.PageIndex;
        var pageSize = query.PaginationRequest.PageSize;

        var totalCount = await _querySession
            .Query<Category>()
            .LongCountAsync(cancellationToken);

        var _categories = await _querySession
            .Query<Category>()
            .OrderBy(c => c.Name)
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        var categories = _categories.Adapt<List<CategoryResponse>>();

        var paginatedResult = new PaginatedResult<CategoryResponse>(
            pageIndex,
            pageSize,
            totalCount,
            categories);

        return new GetCategoriesQueryResult(paginatedResult);
    }
}

internal sealed class GetCategoriesCursorQueryHandler(
    IQuerySession querySession)
    : IQueryHandler<GetCategoriesCursorQuery, GetCategoriesCursorQueryResult>
{
    private readonly IQuerySession _querySession = querySession;

    public async Task<Result<GetCategoriesCursorQueryResult>> Handle(GetCategoriesCursorQuery query, CancellationToken cancellationToken)
    {
        var cursor = query.CursorPaginationRequest.Cursor;
        var pageSize = query.CursorPaginationRequest.PageSize;

        IQueryable<Category> categoriesQuery = _querySession
            .Query<Category>()
            .OrderBy(c => c.Id); // Cursor pagination must have a consistent order

        if (cursor.HasValue && cursor != Guid.Empty)
        {
            categoriesQuery = categoriesQuery.Where(c => c.Id > cursor.Value); // Fetch categories after the cursor
        }

        var _categories = await categoriesQuery
            .Take(pageSize + 1) // Fetch one extra to detect next page
            .ToListAsync(cancellationToken);

        var hasNextPage = _categories.Count > pageSize;

        var categories = _categories.Take(pageSize).Adapt<List<CategoryResponse>>();

        Guid? nextCursor = hasNextPage ? _categories[^1].Id : null;

        var cursorPaginatedResult = new CursorPaginatedResult<CategoryResponse>(
            categories,
            nextCursor,
            hasNextPage);

        return new GetCategoriesCursorQueryResult(cursorPaginatedResult);
    }
}