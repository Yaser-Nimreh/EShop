using Domain.Results;

namespace Domain.Errors;

public static class ProductErrors
{
    public static readonly Error NameIsRequired = Error.Failure(
        "Products.NameIsRequired",
        "The product name is required.");

    public static readonly Func<Guid, Error> NotFound = productId => Error.NotFound(
        "Products.NotFound",
        $"The product with Id = '{productId}' was not found.");

    public static readonly Func<string, Error> DuplicateName = name => Error.Conflict(
        "Products.DuplicateName",
        $"A product with the name '{name}' already exists.");

    public static readonly Error InvalidPrice = Error.Failure(
        "Products.InvalidPrice",
        "The product price must be greater than zero.");
}