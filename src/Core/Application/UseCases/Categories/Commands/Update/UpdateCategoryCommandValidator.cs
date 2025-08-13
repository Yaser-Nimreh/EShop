using FluentValidation;

namespace Application.UseCases.Categories.Commands.Update;

internal sealed class UpdateCategoryCommandValidator
    : AbstractValidator<UpdateCategoryCommand>
{
    public UpdateCategoryCommandValidator()
    {
        RuleFor(category => category.Id)
            .NotEmpty().WithMessage("Category ID is required.");

        RuleFor(category => category.Name)
            .NotEmpty().WithMessage("Category name is required.");

        RuleFor(category => category.Description)
            .MinimumLength(10).WithMessage("Description must be at least 10 characters long.")
            .MaximumLength(200).WithMessage("Description must not exceed 200 characters.");
    }
}