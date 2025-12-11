using Ambev.DeveloperEvaluation.Application.Sales.Common;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using MediatR;
using AutoMapper;
using Serilog;

namespace Ambev.DeveloperEvaluation.Application.Sales.CancelSale;

public class CancelSaleHandler : IRequestHandler<CancelSaleCommand, SaleResult>
{
    private readonly ISaleRepository _repository;
    private readonly IMapper _mapper;

    public CancelSaleHandler(ISaleRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<SaleResult> Handle(CancelSaleCommand request, CancellationToken cancellationToken)
    {
        var sale = await _repository.GetByIdAsync(request.Id, cancellationToken) ?? throw new KeyNotFoundException("Sale not found");
        sale.Cancel();
        var updated = await _repository.UpdateAsync(sale, cancellationToken);
        Log.Information("SaleCancelled {SaleId} {SaleNumber}", updated.Id, updated.SaleNumber);
        return _mapper.Map<SaleResult>(updated);
    }
}
