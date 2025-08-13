using Application.UseCases.Products.Commands.Update;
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

namespace Presentation.Endpoints.Products.Update;

internal sealed class UpdateProductEndpoint : ApiEndpoint
{
    public override void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/products/{id:guid}", async (
            [FromRoute] Guid id,
            [FromBody] UpdateProductRequest request,
            ISender sender,
            CancellationToken cancellationToken) =>
        {
            return await Result
                .Create(request.Adapt<UpdateProductCommand>() with { Id = id })
                .Bind(command => sender.Send(command, cancellationToken))
                .Match(
                    onSuccess: result => Results.NoContent(),
                    onFailure: HandleFailure);
        })
        .WithName("UpdateProduct")
        .WithTags(Tags.Products)
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .WithSummary("Update a product");
    }
}