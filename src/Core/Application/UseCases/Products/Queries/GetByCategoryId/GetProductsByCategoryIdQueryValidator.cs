using FluentValidation;

namespace Application.UseCases.Products.Queries.GetByCategoryId;

internal sealed class GetProductsByCategoryIdQueryValidator
    : AbstractValidator<GetProductsByCategoryIdQuery>
{
    public GetProductsByCategoryIdQueryValidator()
    {
        RuleFor(product => product.CategoryId)
            .NotEmpty().WithMessage("Category ID is required.");
    }
}