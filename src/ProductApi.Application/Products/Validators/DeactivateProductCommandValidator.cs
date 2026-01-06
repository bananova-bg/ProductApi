using FluentValidation;

namespace ProductApi.Application.Products.Validators;

public class DeactivateProductCommandValidator : AbstractValidator<DeactivateProductCommand>
{
    public DeactivateProductCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0);
    }
}
