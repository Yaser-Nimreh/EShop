using Application.Abstractions.Messaging;
using Application.UseCases.Products.Responses;
using Domain.Entities;
using Domain.Pagination;
using Domain.Results;
using Mapster;
using Marten;

namespace Application.UseCases.Products.Queries.Get;

internal sealed class GetProductsQueryHandler(
    IQuerySession querySession)
    : IQueryHandler<GetProductsQuery, GetProductsQueryResult>
{
    private readonly IQuerySession _querySession = querySession;

    public async Task<Result<GetProductsQueryResult>> Handle(GetProductsQuery query, CancellationToken cancellationToken)
    {
        var pageIndex = query.PaginationRequest.PageIndex;
        var pageSize = query.PaginationRequest.PageSize;

        var totalCount = await _querySession
            .Query<Product>()
            .LongCountAsync(cancellationToken);

        var _products = await _querySession
            .Query<Product>()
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

        return new GetProductsQueryResult(paginatedResult);
    }
}