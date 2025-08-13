using FluentValidation;

namespace Application.UseCases.Products.Queries.GetById;

internal sealed class GetProductByIdQueryValidator
    : AbstractValidator<GetProductByIdQuery>
{
    public GetProductByIdQueryValidator()
    {
        RuleFor(product => product.Id)
            .NotEmpty().WithMessage("Product ID is required.");
    }
}