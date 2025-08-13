using Application.Abstractions.Messaging;
using Application.UseCases.Categories.Responses;

namespace Application.UseCases.Categories.Queries.Get;

public sealed record GetCategoriesQuery : IQuery<IEnumerable<CategoryResponse>>;