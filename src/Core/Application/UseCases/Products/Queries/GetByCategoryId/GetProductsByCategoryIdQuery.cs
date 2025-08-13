using Application.Abstractions.Messaging;
using Domain.Pagination;

namespace Application.UseCases.Products.Queries.GetByCategoryId;

public sealed record GetProductsByCategoryIdQuery(Guid CategoryId, PaginationRequest PaginationRequest)
    : IQuery<GetProductsByCategoryIdQueryResult>;