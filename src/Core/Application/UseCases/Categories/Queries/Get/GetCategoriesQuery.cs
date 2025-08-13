using Application.Abstractions.Messaging;
using Domain.Pagination;

namespace Application.UseCases.Categories.Queries.Get;

public sealed record GetCategoriesQuery(PaginationRequest PaginationRequest) 
    : IQuery<GetCategoriesQueryResult>;

public sealed record GetCategoriesCursorQuery(CursorPaginationRequest CursorPaginationRequest)
    : IQuery<GetCategoriesCursorQueryResult>;