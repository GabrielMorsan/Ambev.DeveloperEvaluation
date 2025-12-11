using Ambev.DeveloperEvaluation.Application.Sales.Common;
using Ambev.DeveloperEvaluation.Application.Sales.GetSale;
using Ambev.DeveloperEvaluation.Application.Sales.ListSales;
using Ambev.DeveloperEvaluation.Application.Sales.DeleteSale;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using AutoMapper;
using FluentAssertions;
using NSubstitute;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Application.Sales;

public class GetListDeleteHandlersTests
{
    private readonly ISaleRepository _repo = Substitute.For<ISaleRepository>();
    private readonly IMapper _mapper;

    public GetListDeleteHandlersTests()
    {
        var cfg = new MapperConfiguration(c => c.AddProfile(new SalesProfile()));
        _mapper = cfg.CreateMapper();
    }

    [Fact]
    public async Task GetSale_ShouldReturnMappedResult()
    {
        var sale = new Sale { Id = Guid.NewGuid(), SaleNumber = "S-001" };
        _repo.GetByIdAsync(sale.Id).Returns(sale);
        var handler = new GetSaleHandler(_repo, _mapper);
        var result = await handler.Handle(new GetSaleCommand(sale.Id), CancellationToken.None);
        result.Id.Should().Be(sale.Id);
        result.SaleNumber.Should().Be("S-001");
    }

    [Fact]
    public async Task ListSales_ShouldReturnList()
    {
        var list = new List<Sale> { new Sale { Id = Guid.NewGuid(), SaleNumber = "S-002" } };
        _repo.ListAsync().Returns(list);
        var handler = new ListSalesHandler(_repo, _mapper);
        var result = await handler.Handle(new ListSalesQuery(), CancellationToken.None);
        result.Should().HaveCount(1);
        result[0].SaleNumber.Should().Be("S-002");
    }

    [Fact]
    public async Task DeleteSale_ShouldCallRepository()
    {
        var id = Guid.NewGuid();
        _repo.DeleteAsync(id).Returns(true);
        var handler = new DeleteSaleHandler(_repo);
        await handler.Handle(new DeleteSaleCommand(id), CancellationToken.None);
        await _repo.Received(1).DeleteAsync(id, Arg.Any<CancellationToken>());
    }
}
