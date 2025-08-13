using Application.Abstractions.Messaging;

namespace Application.UseCases.Products.Queries.GetById;

public sealed record GetProductByIdQuery(Guid Id) 
    : IQuery<GetProductByIdQueryResult>;