using Application.UseCases.Products.Commands.Delete;
using Domain.Results;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Presentation.Abstractions;
using Presentation.Constants;

namespace Presentation.Endpoints.Products.Delete;

internal sealed class DeleteProductEndpoint : ApiEndpoint
{
    public override void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapDelete("/products/{id:guid}", async (
            [FromRoute] Guid id,
            ISender sender,
            CancellationToken cancellationToken) =>
        {
            return await Result
                .Create(new DeleteProductCommand(id))
                .Bind(command => sender.Send(command, cancellationToken))
                .Match(
                    onSuccess: result => Results.NoContent(),
                    onFailure: HandleFailure);
        })
        .WithName("DeleteProduct")
        .WithTags(Tags.Products)
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .WithSummary("Deletes a product by its ID.");
    }
}