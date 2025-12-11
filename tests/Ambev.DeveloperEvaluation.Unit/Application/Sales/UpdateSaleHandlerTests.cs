using Ambev.DeveloperEvaluation.Application.Sales.Common;
using Ambev.DeveloperEvaluation.Application.Sales.UpdateSale;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using AutoMapper;
using FluentAssertions;
using NSubstitute;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Application.Sales;

public class UpdateSaleHandlerTests
{
    private readonly ISaleRepository _repo = Substitute.For<ISaleRepository>();
    private readonly IMapper _mapper;

    public UpdateSaleHandlerTests()
    {
        var cfg = new MapperConfiguration(c => c.AddProfile(new SalesProfile()));
        _mapper = cfg.CreateMapper();
    }

    [Fact]
    public async Task Handle_ShouldReplaceItemsAndRecalculateTotal()
    {
        var sale = new Sale { Id = Guid.NewGuid(), SaleNumber = "S-001", CustomerId = Guid.NewGuid(), CustomerName = "John", BranchId = Guid.NewGuid(), BranchName = "Main", SaleDate = DateTime.UtcNow };
        sale.AddItem(new SaleItem { ProductId = Guid.NewGuid(), ProductName = "Old", Quantity = 3, UnitPrice = 10m });
        _repo.GetByIdAsync(sale.Id).Returns(sale);
        _repo.UpdateAsync(Arg.Any<Sale>()).Returns(ci => ci.Arg<Sale>());

        var handler = new UpdateSaleHandler(_repo, _mapper);
        var cmd = new UpdateSaleCommand(
            sale.Id,
            sale.SaleNumber,
            sale.SaleDate,
            sale.CustomerId,
            sale.CustomerName,
            sale.BranchId,
            sale.BranchName,
            new List<SaleItemModel>
            {
                new() { ProductId = Guid.NewGuid(), ProductName = "A", Quantity = 5, UnitPrice = 10m },
                new() { ProductId = Guid.NewGuid(), ProductName = "B", Quantity = 3, UnitPrice = 20m }
            }
        );

        var result = await handler.Handle(cmd, CancellationToken.None);
        result.Items.Should().HaveCount(2);
        result.TotalAmount.Should().BeGreaterThan(0);
    }
}
