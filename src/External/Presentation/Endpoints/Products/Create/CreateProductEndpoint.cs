using Application.UseCases.Products.Commands.Create;
using Carter;
using Domain.Results;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Presentation.Abstractions;
using Presentation.Constants;

namespace Presentation.Endpoints.Products.Create;

internal sealed class CreateProductEndpoint : ApiEndpoint
{
    public override void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/products", async (
            [FromBody] CreateProductRequest request,
            ISender sender,
            CancellationToken cancellationToken) =>
        {
            return await Result
                .Create(request.Adapt<CreateProductCommand>())
                .Bind(command => sender.Send(command, cancellationToken))
                .Match(
                    onSuccess: result => Results.Created($"/products/{result.Id}", result.Id),
                    onFailure: HandleFailure);
        })
        .WithName("CreateProduct")
        .WithTags(Tags.Products)
        .Produces<Guid>(StatusCodes.Status201Created)
        .Produces(StatusCodes.Status400BadRequest)
        .WithSummary("Creates a new product");
    }
}