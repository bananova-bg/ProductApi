using FluentValidation;
using Microsoft.EntityFrameworkCore;
using ProductApi.Persistence.Db;

namespace ProductApi.Application.Products.Validators;

public class UpdateProductCommandValidator : AbstractValidator<UpdateProductCommand>
{
    // Parameterless constructor for tests; does basic shape validation.
    public UpdateProductCommandValidator()
    {
        DefineBasicRules();
    }

    public UpdateProductCommandValidator(AppDbContext db)
    {
        DefineBasicRules();

        RuleFor(x => x.Request.Sku)
            .NotEmpty()
            .MaximumLength(64)
            .MustAsync(async (cmd, sku, ct) =>
            {
                if (string.IsNullOrWhiteSpace(sku)) return false;
                var existsOther = await db.Products.AnyAsync(p => p.Sku == sku && p.Id != cmd.Id, ct);
                return !existsOther;
            })
            .WithMessage("SKU must be unique.");
    }

    private void DefineBasicRules()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0);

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
