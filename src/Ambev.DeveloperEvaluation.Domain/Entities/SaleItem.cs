using Ambev.DeveloperEvaluation.Domain.Common;

namespace Ambev.DeveloperEvaluation.Domain.Entities;

public class SaleItem : BaseEntity
{
    public Guid SaleId { get; set; }
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal DiscountRate { get; private set; }
    public decimal TotalAmount { get; private set; }
    public bool IsCancelled { get; set; }

    public void RecalculateTotals()
    {
        DiscountRate = CalculateDiscountRate(Quantity);
        var subtotal = UnitPrice * Quantity;
        var discount = subtotal * DiscountRate;
        TotalAmount = subtotal - discount;
    }

    private static decimal CalculateDiscountRate(int quantity)
    {
        if (quantity >= 10 && quantity <= 20) return 0.20m;
        if (quantity >= 4 && quantity < 10) return 0.10m;
        return 0m;
    }
}
