using FluentValidation;

namespace Application.UseCases.Categories.Queries.GetById;

internal sealed class GetProductByIdQueryValidator
    : AbstractValidator<GetCategoryByIdQuery>
{
    public GetProductByIdQueryValidator()
    {
        RuleFor(category => category.Id)
            .NotEmpty().WithMessage("Category ID is required.");
    }
}