using Application.UseCases.Products.Responses;
using Domain.Pagination;

namespace Application.UseCases.Products.Queries.Get;

public sealed record GetProductsQueryResult(PaginatedResult<ProductResponse> Products);