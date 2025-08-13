using Application.UseCases.Categories.Responses;
using Domain.Pagination;

namespace Application.UseCases.Categories.Queries.Get;

public sealed record GetCategoriesQueryResult(PaginatedResult<CategoryResponse> Categories);

public sealed record GetCategoriesCursorQueryResult(CursorPaginatedResult<CategoryResponse> Categories);