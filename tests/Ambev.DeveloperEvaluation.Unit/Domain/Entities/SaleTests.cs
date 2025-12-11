using Ambev.DeveloperEvaluation.Domain.Entities;
using FluentAssertions;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Domain.Entities;

public class SaleTests
{
    [Fact]
    public void AddItem_ShouldApply10PercentDiscount_ForQuantityBetween4And9()
    {
        var sale = new Sale();
        var item = new SaleItem { ProductId = Guid.NewGuid(), ProductName = "P", Quantity = 5, UnitPrice = 100m };
        sale.AddItem(item);
        item.TotalAmount.Should().Be(450m);
        sale.TotalAmount.Should().Be(450m);
    }

    [Fact]
    public void AddItem_ShouldApply20PercentDiscount_ForQuantityBetween10And20()
    {
        var sale = new Sale();
        var item = new SaleItem { ProductId = Guid.NewGuid(), ProductName = "P", Quantity = 10, UnitPrice = 100m };
        sale.AddItem(item);
        item.TotalAmount.Should().Be(800m);
        sale.TotalAmount.Should().Be(800m);
    }

    [Fact]
    public void AddItem_ShouldApplyNoDiscount_ForQuantityLessThan4()
    {
        var sale = new Sale();
        var item = new SaleItem { ProductId = Guid.NewGuid(), ProductName = "P", Quantity = 3, UnitPrice = 100m };
        sale.AddItem(item);
        item.TotalAmount.Should().Be(300m);
        sale.TotalAmount.Should().Be(300m);
    }

    [Fact]
    public void RecalculateTotal_ShouldExcludeCancelledItems()
    {
        var sale = new Sale();
        var i1 = new SaleItem { ProductId = Guid.NewGuid(), ProductName = "A", Quantity = 4, UnitPrice = 50m };
        var i2 = new SaleItem { ProductId = Guid.NewGuid(), ProductName = "B", Quantity = 10, UnitPrice = 20m };
        sale.AddItem(i1);
        sale.AddItem(i2);
        sale.CancelItem(i2.Id);
        sale.TotalAmount.Should().Be(i1.TotalAmount);
    }
}
