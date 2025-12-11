using Ambev.DeveloperEvaluation.Application.Sales.Common;
using Ambev.DeveloperEvaluation.Application.Sales.CancelSale;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using AutoMapper;
using FluentAssertions;
using NSubstitute;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Application.Sales;

public class CancelSaleHandlerTests
{
    private readonly ISaleRepository _repo = Substitute.For<ISaleRepository>();
    private readonly IMapper _mapper;

    public CancelSaleHandlerTests()
    {
        var cfg = new MapperConfiguration(c => c.AddProfile(new SalesProfile()));
        _mapper = cfg.CreateMapper();
    }

    [Fact]
    public async Task Handle_ShouldCancelSale()
    {
        var sale = new Sale { Id = Guid.NewGuid(), SaleNumber = "S-001" };
        _repo.GetByIdAsync(sale.Id).Returns(sale);
        _repo.UpdateAsync(Arg.Any<Sale>()).Returns(ci => ci.Arg<Sale>());
        var handler = new CancelSaleHandler(_repo, _mapper);
        var result = await handler.Handle(new CancelSaleCommand(sale.Id), CancellationToken.None);
        result.IsCancelled.Should().BeTrue();
    }
}
