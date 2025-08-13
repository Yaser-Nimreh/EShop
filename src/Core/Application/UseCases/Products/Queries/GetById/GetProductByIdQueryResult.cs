using Application.UseCases.Products.Responses;

namespace Application.UseCases.Products.Queries.GetById;

public sealed record GetProductByIdQueryResult(ProductResponse Product);