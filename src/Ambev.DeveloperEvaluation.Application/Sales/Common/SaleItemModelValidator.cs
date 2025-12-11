using FluentValidation;

namespace Ambev.DeveloperEvaluation.Application.Sales.Common;

public class SaleItemModelValidator : AbstractValidator<SaleItemModel>
{
    public SaleItemModelValidator()
    {
        RuleFor(x => x.ProductId).NotEmpty();
        RuleFor(x => x.ProductName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Quantity).GreaterThan(0).LessThanOrEqualTo(20);
        RuleFor(x => x.UnitPrice).GreaterThan(0);
    }
}
