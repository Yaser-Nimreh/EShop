using FluentValidation;

namespace Application.UseCases.Products.Commands.Update;

internal sealed class UpdateProductCommandValidator
    : AbstractValidator<UpdateProductCommand>
{
    public UpdateProductCommandValidator()
    {
        RuleFor(product => product.Id)
            .NotEmpty().WithMessage("Product ID is required.");

        RuleFor(product => product.Name)
            .NotEmpty().WithMessage("Product name is required.");

        RuleFor(product => product.Description)
            .MinimumLength(10).WithMessage("Product description must be at least 10 characters long.")
            .MaximumLength(500).WithMessage("Product description must not exceed 500 characters.");

        RuleFor(product => product.Price)
            .GreaterThan(0).WithMessage("Product price must be greater than 0.");

        RuleFor(product => product.Tags)
            .NotNull().WithMessage("Tags list is required.")
            .Must(tags => tags.Count <= 10).WithMessage("You can specify a maximum of 10 tags.");

        RuleFor(product => product.ImagePath)
            .Matches(@"\.(jpg|jpeg|png|gif|webp)$").WithMessage("Image must be a valid JPG, JPEG, PNG, GIF, or WEBP file.");

        RuleFor(product => product.CategoryId)
            .NotEmpty().WithMessage("Category ID is required.");
    }
}