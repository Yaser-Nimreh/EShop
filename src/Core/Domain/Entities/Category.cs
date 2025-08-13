using Domain.Errors;
using Domain.Events.Categories;
using Domain.Primitives;
using Domain.Results;

namespace Domain.Entities;

public sealed class Category : AggregateRoot
{
    private Category(Guid id, string name, string description) 
        : base(id)
    {
        Name = name; 
        Description = description;
    }

    private Category() { }

    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;

    public List<Product> Products { get; private set; } = [];

    public static Result<Category> Create(Guid id, string name, string description)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return Result.Failure<Category>(CategoryErrors.NameIsRequired);
        }

        var category = new Category(id, name, description);

        category.Raise(new CategoryCreatedEvent(Guid.NewGuid(), category.Id));

        return category;
    }

    public Result<Category> Update(string name, string description)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return Result.Failure<Category>(CategoryErrors.NameIsRequired);
        }

        Name = name;
        Description = description;

        Raise(new CategoryUpdatedEvent(Guid.NewGuid(), Id));

        return this;
    }
}