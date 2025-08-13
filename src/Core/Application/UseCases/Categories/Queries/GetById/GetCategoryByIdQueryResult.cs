using Application.UseCases.Categories.Responses;

namespace Application.UseCases.Categories.Queries.GetById;

public sealed record GetCategoryByIdQueryResult(CategoryResponse category);