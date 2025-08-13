using Application.Abstractions.Messaging;

namespace Application.UseCases.Categories.Queries.GetById;

public sealed record GetCategoryByIdQuery(Guid Id) 
    : IQuery<GetCategoryByIdQueryResult>;