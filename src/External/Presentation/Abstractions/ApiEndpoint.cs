using Carter;
using Domain.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Presentation.Infrastructure;

namespace Presentation.Abstractions;

internal abstract class ApiEndpoint : ICarterModule
{
    public abstract void AddRoutes(IEndpointRouteBuilder app);

    protected static IResult HandleFailure(Result result)
    {
        var details = ApiResponseHelper.CreateProblemDetails(result);
        return Results.Problem(
            title: details.Title,
            detail: details.Detail,
            statusCode: details.Status,
            type: details.Type);
    }
}