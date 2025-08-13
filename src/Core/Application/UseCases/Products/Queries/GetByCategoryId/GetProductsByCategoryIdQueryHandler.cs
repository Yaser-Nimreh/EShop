using Application.Abstractions.Messaging;
using Application.UseCases.Products.Responses;
using Domain.Entities;
using Domain.Pagination;
using Domain.Results;
using Mapster;
using Marten;

namespace Application.UseCases.Products.Queries.GetByCategoryId;

internal sealed class GetProductsByCategoryIdQueryHandler(
    IQuerySession querySession)
    : IQueryHandler<GetProductsByCategoryIdQuery, GetProductsByCategoryIdQueryResult>
{
    private readonly IQuerySession _querySession = querySession;

    public async Task<Result<GetProductsByCategoryIdQueryResult>> Handle(GetProductsByCategoryIdQuery query, CancellationToken cancellationToken)
    {
        var pageIndex = query.PaginationRequest.PageIndex;
        var pageSize = query.PaginationRequest.PageSize;

        var totalCount = await _querySession
            .Query<Product>()
            .Where(p => p.CategoryId == query.CategoryId)
            .LongCountAsync(cancellationToken);

        var _products = await _querySession
            .Query<Product>()
            .Where(p => p.CategoryId == query.CategoryId)
            .OrderBy(p => p.Name)
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        var products = _products.Adapt<List<ProductResponse>>();

        var paginatedResult = new PaginatedResult<ProductResponse>(
            pageIndex,
            pageSize,
            totalCount,
            products);

        return new GetProductsByCategoryIdQueryResult(paginatedResult);
    }
}