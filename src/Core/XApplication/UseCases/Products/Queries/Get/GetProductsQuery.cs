using Application.Abstractions.Messaging;
using Application.UseCases.Products.Responses;

namespace Application.UseCases.Products.Queries.Get;

public sealed record GetProductsQuery : IQuery<IEnumerable<ProductResponse>>;