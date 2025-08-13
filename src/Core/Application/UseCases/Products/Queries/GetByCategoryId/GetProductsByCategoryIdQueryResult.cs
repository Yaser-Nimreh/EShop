using Application.UseCases.Products.Responses;
using Domain.Pagination;

namespace Application.UseCases.Products.Queries.GetByCategoryId;

public sealed record GetProductsByCategoryIdQueryResult(PaginatedResult<ProductResponse> Products);