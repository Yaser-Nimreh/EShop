using Application.UseCases.Products.Queries.Get;
using Application.UseCases.Products.Responses;
using Domain.Pagination;
using Domain.Results;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Presentation.Abstractions;
using Presentation.Constants;

namespace Presentation.Endpoints.Products.Get;

internal sealed class GetProductsEndpoint : ApiEndpoint
{
    public override void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/products", async (
            ISender sender, 
            CancellationToken cancellationToken) =>
        {
            return await Result
                .Create(new GetProductsQuery(new PaginationRequest()))
                .Bind(query => sender.Send(query, cancellationToken))
                .Match(
                    onSuccess: result => Results.Ok(result.Products),
                    onFailure: HandleFailure);
        })
        .WithName("GetProducts")
        .WithTags(Tags.Products)
        .Produces<IEnumerable<ProductResponse>>(StatusCodes.Status200OK)
        .WithSummary("Retrieves all products");
    }
}