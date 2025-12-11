using Ambev.DeveloperEvaluation.Application.Sales.Common;
using Ambev.DeveloperEvaluation.Application.Sales.CancelItem;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using AutoMapper;
using FluentAssertions;
using NSubstitute;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Application.Sales;

public class CancelItemHandlerTests
{
    private readonly ISaleRepository _repo = Substitute.For<ISaleRepository>();
    private readonly IMapper _mapper;

    public CancelItemHandlerTests()
    {
        var cfg = new MapperConfiguration(c => c.AddProfile(new SalesProfile()));
        _mapper = cfg.CreateMapper();
    }

    [Fact]
    public async Task Handle_ShouldCancelItem()
    {
        var sale = new Sale { Id = Guid.NewGuid(), SaleNumber = "S-001" };
        var item = new SaleItem { ProductId = Guid.NewGuid(), ProductName = "A", Quantity = 5, UnitPrice = 10m };
        sale.AddItem(item);
        _repo.GetByIdAsync(sale.Id).Returns(sale);
        _repo.UpdateAsync(Arg.Any<Sale>()).Returns(ci => ci.Arg<Sale>());
        var handler = new CancelItemHandler(_repo, _mapper);
        var result = await handler.Handle(new CancelItemCommand(sale.Id, item.Id), CancellationToken.None);
        result.Items.First(i => i.Id == item.Id).IsCancelled.Should().BeTrue();
    }
}
