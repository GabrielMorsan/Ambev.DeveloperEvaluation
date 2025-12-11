using Ambev.DeveloperEvaluation.Application.Sales.Common;
using Ambev.DeveloperEvaluation.Application.Sales.CreateSale;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using AutoMapper;
using FluentAssertions;
using NSubstitute;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Application.Sales;

public class CreateSaleHandlerTests
{
    private readonly ISaleRepository _repo = Substitute.For<ISaleRepository>();
    private readonly IMapper _mapper;

    public CreateSaleHandlerTests()
    {
        var cfg = new MapperConfiguration(c => c.AddProfile(new SalesProfile()));
        _mapper = cfg.CreateMapper();
    }

    [Fact]
    public async Task Handle_ShouldCreateSaleAndReturnResult()
    {
        var handler = new CreateSaleHandler(_repo, _mapper);
        var cmd = new CreateSaleCommand(
            "S-001",
            DateTime.UtcNow,
            Guid.NewGuid(),
            "John",
            Guid.NewGuid(),
            "Main",
            new List<SaleItemModel>
            {
                new() { ProductId = Guid.NewGuid(), ProductName = "A", Quantity = 5, UnitPrice = 10m },
                new() { ProductId = Guid.NewGuid(), ProductName = "B", Quantity = 3, UnitPrice = 20m }
            }
        );

        Sale? captured = null;
        _repo.CreateAsync(Arg.Any<Sale>()).Returns(ci =>
        {
            captured = ci.Arg<Sale>();
            return captured;
        });

        var result = await handler.Handle(cmd, CancellationToken.None);
        result.SaleNumber.Should().Be("S-001");
        captured!.Items.Should().HaveCount(2);
        result.TotalAmount.Should().Be(captured.TotalAmount);
    }
}
