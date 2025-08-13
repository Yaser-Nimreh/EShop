using Application.UseCases.Categories.Commands.Delete;
using Domain.Results;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Presentation.Abstractions;
using Presentation.Constants;

namespace Presentation.Endpoints.Categories.Delete;

internal sealed class DeleteCategoryEndpoint : ApiEndpoint
{
    public override void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapDelete("/categories/{id:guid}", async (
            [FromRoute] Guid id,
            ISender sender,
            CancellationToken cancellationToken) =>
        {
            return await Result
                .Create(new DeleteCategoryCommand(id))
                .Bind(command => sender.Send(command, cancellationToken))
                .Match(
                    onSuccess: result => Results.NoContent(),
                    onFailure: HandleFailure);
        })
        .WithName("DeleteCategory")
        .WithTags(Tags.Categories)
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .WithSummary("Deletes a category by its ID.");
    }
}