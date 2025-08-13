using Application.UseCases.Categories.Queries.Get;
using Application.UseCases.Categories.Responses;
using Domain.Pagination;
using Domain.Results;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Presentation.Abstractions;
using Presentation.Constants;

namespace Presentation.Endpoints.Categories.Get;

internal sealed class GetCategoriesEndpoint : ApiEndpoint
{
    public override void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/categories", async (
            ISender sender, 
            CancellationToken cancellationToken) =>
        {
            return await Result
                .Create(new GetCategoriesQuery(new PaginationRequest()))
                .Bind(query => sender.Send(query, cancellationToken))
                .Match(
                    onSuccess: result => Results.Ok(result.Categories),
                    onFailure: HandleFailure);
        })
        .WithName("GetCategories")
        .WithTags(Tags.Categories)
        .Produces<IEnumerable<CategoryResponse>>(StatusCodes.Status200OK)
        .WithSummary("Retrieves all categories");
    }
}