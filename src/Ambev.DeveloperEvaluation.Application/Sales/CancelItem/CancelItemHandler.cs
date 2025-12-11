using Ambev.DeveloperEvaluation.Application.Sales.Common;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using MediatR;
using AutoMapper;
using Serilog;

namespace Ambev.DeveloperEvaluation.Application.Sales.CancelItem;

public class CancelItemHandler : IRequestHandler<CancelItemCommand, SaleResult>
{
    private readonly ISaleRepository _repository;
    private readonly IMapper _mapper;

    public CancelItemHandler(ISaleRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<SaleResult> Handle(CancelItemCommand request, CancellationToken cancellationToken)
    {
        var sale = await _repository.GetByIdAsync(request.SaleId, cancellationToken) ?? throw new KeyNotFoundException("Sale not found");

        sale.CancelItem(request.ItemId);
        var updated = await _repository.UpdateAsync(sale, cancellationToken);
        Log.Information("ItemCancelled {SaleId} {ItemId}", updated.Id, request.ItemId);
        return _mapper.Map<SaleResult>(updated);
    }
}
