using Domain.Results;

namespace Domain.Errors;

public static class CategoryErrors
{
    public static readonly Error NameIsRequired = Error.Failure(
        "Categories.NameIsRequired",
        "The category name is required.");

    public static readonly Func<Guid, Error> NotFound = categoryId => Error.NotFound(
        "Categories.NotFound",
        $"The category with Id = '{categoryId}' was not found.");

    public static readonly Func<string, Error> DuplicateName = name => Error.Conflict(
        "Categories.DuplicateName",
        $"A category with the name '{name}' already exists.");
}