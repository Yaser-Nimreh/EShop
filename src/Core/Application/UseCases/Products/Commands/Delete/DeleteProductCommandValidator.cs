using FluentValidation;

namespace Application.UseCases.Products.Commands.Delete;

internal sealed class DeleteProductCommandValidator
    : AbstractValidator<DeleteProductCommand>
{
    public DeleteProductCommandValidator()
    {
        RuleFor(product => product.Id)
            .NotEmpty().WithMessage("Product ID is required.");
    }
}