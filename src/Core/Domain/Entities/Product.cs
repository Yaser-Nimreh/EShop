using Domain.Errors;
using Domain.Events.Products;
using Domain.Primitives;
using Domain.Results;

namespace Domain.Entities;

public sealed class Product : AggregateRoot
{
    private Product(Guid id, string name, string description, decimal price, List<string> tags, string imagePath, Guid categoryId)
        : base(id)
    {
        Name = name;
        Description = description;
        Price = price;
        Tags = tags;
        ImagePath = imagePath;
        CategoryId = categoryId;
    }

    private Product() { }

    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public decimal Price { get; private set; }
    public List<string> Tags { get; private set; } = [];
    public string ImagePath { get; private set; } = string.Empty;

    public Guid CategoryId { get; private set; }
    public Category Category { get; set; }

    public static Result<Product> Create(Guid id, string name, string description, decimal price, List<string> tags, string imageFile, Guid categoryId)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return Result.Failure<Product>(ProductErrors.NameIsRequired);
        }

        if (price <= 0)
        {
            return Result.Failure<Product>(ProductErrors.InvalidPrice);
        }

        var product = new Product(id, name, description, price, tags, imageFile, categoryId);

        product.Raise(new ProductCreatedEvent(Guid.NewGuid(), product.Id));

        return product;
    }

    public Result<Product> Update(string name, string description, decimal price, string imagePath, List<string> tags, Guid categoryId)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return Result.Failure<Product>(ProductErrors.NameIsRequired);
        }

        if (price <= 0)
        {
            return Result.Failure<Product>(ProductErrors.InvalidPrice);
        }

        Name = name;
        Description = description;
        Tags = tags;
        ImagePath = imagePath;
        CategoryId = categoryId;

        if (Price != price)
        {
            Price = price;
            Raise(new ProductPriceChangedEvent(Guid.NewGuid(), Id));
        }

        Raise(new ProductUpdatedEvent(Guid.NewGuid(), Id));

        return this;
    }
}