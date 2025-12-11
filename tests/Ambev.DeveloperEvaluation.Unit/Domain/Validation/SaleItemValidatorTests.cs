using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Validation;
using FluentValidation.TestHelper;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Domain.Validation;

public class SaleItemValidatorTests
{
    private readonly SaleItemValidator _validator = new();

    [Fact]
    public void Quantity_GreaterThan20_ShouldFail()
    {
        var item = new SaleItem { ProductId = Guid.NewGuid(), ProductName = "P", Quantity = 21, UnitPrice = 10m };
        var result = _validator.TestValidate(item);
        result.ShouldHaveValidationErrorFor(x => x.Quantity);
    }

    [Fact]
    public void Quantity_Zero_ShouldFail()
    {
        var item = new SaleItem { ProductId = Guid.NewGuid(), ProductName = "P", Quantity = 0, UnitPrice = 10m };
        var result = _validator.TestValidate(item);
        result.ShouldHaveValidationErrorFor(x => x.Quantity);
    }

    [Fact]
    public void UnitPrice_LessOrEqualZero_ShouldFail()
    {
        var item = new SaleItem { ProductId = Guid.NewGuid(), ProductName = "P", Quantity = 5, UnitPrice = 0m };
        var result = _validator.TestValidate(item);
        result.ShouldHaveValidationErrorFor(x => x.UnitPrice);
    }

    [Fact]
    public void ProductName_Empty_ShouldFail()
    {
        var item = new SaleItem { ProductId = Guid.NewGuid(), ProductName = "", Quantity = 5, UnitPrice = 1m };
        var result = _validator.TestValidate(item);
        result.ShouldHaveValidationErrorFor(x => x.ProductName);
    }
}
