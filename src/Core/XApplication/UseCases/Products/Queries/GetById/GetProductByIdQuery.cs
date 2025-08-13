using Application.Abstractions.Messaging;
using Application.UseCases.Products.Responses;

namespace Application.UseCases.Products.Queries.GetById;

public sealed record GetProductByIdQuery(Guid ProductId) : IQuery<ProductResponse>;