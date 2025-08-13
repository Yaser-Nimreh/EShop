using Application.UseCases.Categories.Commands.Create;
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

namespace Presentation.Endpoints.Categories.Create;

internal sealed class CreateCategoryEndpoint : ApiEndpoint
{
    public override void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/categories", async (
            [FromBody] CreateCategoryRequest request,
            ISender sender,
            CancellationToken cancellationToken) =>
        {
            return await Result
                .Create(request.Adapt<CreateCategoryCommand>())
                .Bind(command => sender.Send(command, cancellationToken))
                .Match(
                    onSuccess: result => Results.Created($"/categories/{result.Id}", result.Id),
                    onFailure: HandleFailure);
        })
        .WithName("CreateCategory")
        .WithTags(Tags.Categories)
        .Produces<Guid>(StatusCodes.Status201Created)
        .Produces(StatusCodes.Status400BadRequest)
        .WithSummary("Creates a new category");
    }
}