using Application.Abstractions.Messaging;
using Domain.Pagination;

namespace Application.UseCases.Products.Queries.Get;

public sealed record GetProductsQuery(PaginationRequest PaginationRequest) 
    : IQuery<GetProductsQueryResult>;