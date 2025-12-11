using AutoMapper;
using Ambev.DeveloperEvaluation.Application.Sales.Common;
using Ambev.DeveloperEvaluation.Application.Sales.CreateSale;
using Ambev.DeveloperEvaluation.Application.Sales.GetSale;
using Ambev.DeveloperEvaluation.Application.Sales.UpdateSale;
using Ambev.DeveloperEvaluation.WebApi.Features.Sales.Common;
using Ambev.DeveloperEvaluation.WebApi.Features.Sales.CreateSale;

namespace Ambev.DeveloperEvaluation.WebApi.Features.Sales;

public class SalesProfile : Profile
{
    public SalesProfile()
    {
        CreateMap<SaleItemRequest, SaleItemModel>();
        CreateMap<CreateSaleRequest, CreateSaleCommand>();

        CreateMap<SaleResult, SaleResponse>()
            .ForMember(d => d.Items, o => o.MapFrom(s => s.Items));
        CreateMap<SaleItemResult, SaleItemResponse>();

        CreateMap<Guid, GetSaleCommand>()
            .ConstructUsing(id => new GetSaleCommand(id));

        CreateMap<UpdateSaleRequest, UpdateSaleCommand>();
    }
}

public class UpdateSaleRequest
{
    public string SaleNumber { get; set; } = string.Empty;
    public DateTime SaleDate { get; set; }
    public Guid CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public Guid BranchId { get; set; }
    public string BranchName { get; set; } = string.Empty;
    public IReadOnlyList<SaleItemRequest> Items { get; set; } = Array.Empty<SaleItemRequest>();
}
