using Ambev.DeveloperEvaluation.Domain.Common;
using Ambev.DeveloperEvaluation.Domain.Validation;

namespace Ambev.DeveloperEvaluation.Domain.Entities;

public class Sale : BaseEntity
{
    public string SaleNumber { get; set; } = string.Empty;
    public DateTime SaleDate { get; set; } = DateTime.UtcNow;
    public Guid CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public Guid BranchId { get; set; }
    public string BranchName { get; set; } = string.Empty;
    public bool IsCancelled { get; set; }
    public decimal TotalAmount { get; private set; }
    public ICollection<SaleItem> Items { get; set; } = new List<SaleItem>();

    public void AddItem(SaleItem item)
    {
        var validator = new SaleItemValidator();
        var result = validator.Validate(item);
        if (!result.IsValid)
            throw new FluentValidation.ValidationException(result.Errors);
        if (item.Id == Guid.Empty)
            item.Id = Guid.NewGuid();
        item.RecalculateTotals();
        Items.Add(item);
        RecalculateTotal();
    }

    public void UpdateItem(Guid itemId, int quantity, decimal unitPrice)
    {
        var item = Items.FirstOrDefault(i => i.Id == itemId);
        if (item == null) throw new KeyNotFoundException("Item not found");
        item.Quantity = quantity;
        item.UnitPrice = unitPrice;
        var validator = new SaleItemValidator();
        var result = validator.Validate(item);
        if (!result.IsValid)
            throw new FluentValidation.ValidationException(result.Errors);
        item.RecalculateTotals();
        RecalculateTotal();
    }

    public void Cancel()
    {
        IsCancelled = true;
    }

    public void CancelItem(Guid itemId)
    {
        var item = Items.FirstOrDefault(i => i.Id == itemId);
        if (item == null) throw new KeyNotFoundException("Item not found");
        item.IsCancelled = true;
        RecalculateTotal();
    }

    public void RecalculateTotal()
    {
        TotalAmount = Items.Where(i => !i.IsCancelled).Sum(i => i.TotalAmount);
    }
}
