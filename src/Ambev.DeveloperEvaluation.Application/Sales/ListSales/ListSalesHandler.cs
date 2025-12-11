using Ambev.DeveloperEvaluation.Application.Sales.Common;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using MediatR;
using AutoMapper;

namespace Ambev.DeveloperEvaluation.Application.Sales.ListSales;

public class ListSalesHandler : IRequestHandler<ListSalesQuery, IReadOnlyList<SaleResult>>
{
    private readonly ISaleRepository _repository;
    private readonly IMapper _mapper;

    public ListSalesHandler(ISaleRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<SaleResult>> Handle(ListSalesQuery request, CancellationToken cancellationToken)
    {
        var list = await _repository.ListAsync(cancellationToken);
        return _mapper.Map<IReadOnlyList<SaleResult>>(list);
    }
}
