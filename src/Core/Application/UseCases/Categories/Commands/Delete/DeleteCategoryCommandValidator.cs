using FluentValidation;

namespace Application.UseCases.Categories.Commands.Delete;

internal sealed class DeleteCategoryCommandValidator
    : AbstractValidator<DeleteCategoryCommand>
{
    public DeleteCategoryCommandValidator()
    {
        RuleFor(category => category.Id)
            .NotEmpty().WithMessage("Category ID is required.");
    }
}