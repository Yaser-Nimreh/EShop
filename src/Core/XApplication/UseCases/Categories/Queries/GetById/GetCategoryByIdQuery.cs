using Application.Abstractions.Messaging;
using Application.UseCases.Categories.Responses;

namespace Application.UseCases.Categories.Queries.GetById;

public sealed record GetCategoryByIdQuery(Guid CategoryId) : IQuery<CategoryResponse>;