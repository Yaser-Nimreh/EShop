using FluentValidation;

namespace Application.UseCases.Categories.Commands.Create;

internal sealed class CreateCategoryCommandValidator 
    : AbstractValidator<CreateCategoryCommand>
{
    public CreateCategoryCommandValidator()
    {
        RuleFor(category => category.Name)
            .NotEmpty().WithMessage("Category name is required.");

        RuleFor(category => category.Description)
            .MinimumLength(10).WithMessage("Description must be at least 10 characters long.")
            .MaximumLength(200).WithMessage("Description must not exceed 200 characters.");
    }
}