using Application.Abstractions.Messaging;
using Application.UseCases.Products.Responses;

namespace Application.UseCases.Products.Queries.GetByCategoryId;

public sealed record GetProductsByCategoryIdQuery(Guid CategoryId)
    : IQuery<IEnumerable<ProductResponse>>;