using AutoMapper;
using Ambev.DeveloperEvaluation.Domain.Entities;

namespace Ambev.DeveloperEvaluation.Application.Sales.Common;

public class SalesProfile : Profile
{
    public SalesProfile()
    {
        CreateMap<Sale, SaleResult>()
            .ForMember(d => d.Items, o => o.MapFrom(s => s.Items));
        CreateMap<SaleItem, SaleItemResult>();
    }
}
