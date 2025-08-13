using Application.UseCases.Categories.Commands.Update;
using Domain.Results;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Presentation.Abstractions;
using Presentation.Constants;

namespace Presentation.Endpoints.Categories.Update;

internal sealed class UpdateCategoryEndpoint : ApiEndpoint
{
    public override void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/categories/{id:guid}", async (
            [FromRoute] Guid id,
            [FromBody] UpdateCategoryRequest request,
            ISender sender,
            CancellationToken cancellationToken) =>
        {
            return await Result
                .Create(request.Adapt<UpdateCategoryCommand>() with { Id = id })
                .Bind(command => sender.Send(command, cancellationToken))
                .Match(
                    onSuccess: result => Results.NoContent(),
                    onFailure: HandleFailure);

        })
        .WithName("UpdateCategory")
        .WithTags(Tags.Categories)
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .WithSummary("Update a category");
    }
}