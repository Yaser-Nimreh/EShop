using Application.Abstractions.Messaging;
using Application.UseCases.Products.Responses;
using Domain.Entities;
using Domain.Errors;
using Domain.Results;
using Mapster;
using Marten;

namespace Application.UseCases.Products.Queries.GetById;

internal sealed class GetProductByIdQueryHandler(
    IQuerySession querySession)
    : IQueryHandler<GetProductByIdQuery, GetProductByIdQueryResult>
{
    private readonly IQuerySession _querySession = querySession;

    public async Task<Result<GetProductByIdQueryResult>> Handle(GetProductByIdQuery query, CancellationToken cancellationToken)
    {
        var _product = await _querySession
            .Query<Product>()
            .SingleOrDefaultAsync(p => p.Id == query.Id, cancellationToken);

        if (_product is null)
        {
            return Result.Failure<GetProductByIdQueryResult>(ProductErrors.NotFound(query.Id));
        }

        var product = _product.Adapt<ProductResponse>();

        return new GetProductByIdQueryResult(product);
    }
}