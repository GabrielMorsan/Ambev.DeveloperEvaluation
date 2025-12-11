using Ambev.DeveloperEvaluation.Application.Sales.Common;
using MediatR;

namespace Ambev.DeveloperEvaluation.Application.Sales.CancelItem;

public record CancelItemCommand(Guid SaleId, Guid ItemId) : IRequest<SaleResult>;
