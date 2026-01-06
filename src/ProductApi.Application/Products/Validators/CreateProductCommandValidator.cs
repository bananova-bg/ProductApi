using FluentValidation;
using Microsoft.EntityFrameworkCore;
using ProductApi.Persistence.Db;

namespace ProductApi.Application.Products.Validators;

public class CreateProductCommandValidator : AbstractValidator<CreateProductCommand>
{
    // Parameterless constructor for tests; does basic shape validation.
    public CreateProductCommandValidator()
    {
        DefineBasicRules();
    }

    // DI constructor with DbContext enables async uniqueness check.
    public CreateProductCommandValidator(AppDbContext db)
    {
        DefineBasicRules();

        RuleFor(x => x.Request.Name)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.Request.Sku)
            .NotEmpty()
            .MaximumLength(64)
            .MustAsync(async (cmd, sku, ct) =>
            {
                if (string.IsNullOrWhiteSpace(sku)) return false;
                // Unique SKU check
                var exists = await db.Products.AnyAsync(p => p.Sku == sku, ct);
                return !exists;
            })
            .WithMessage("SKU must be unique.");

        // Price rule already defined in basic rules
    }

    private void DefineBasicRules()
    {
        RuleFor(x => x.Request.Name)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.Request.Sku)
            .NotEmpty()
            .MaximumLength(64);

        RuleFor(x => x.Request.Price)
            .GreaterThanOrEqualTo(0)
            .LessThanOrEqualTo(1_000_000_000);
    }
}
