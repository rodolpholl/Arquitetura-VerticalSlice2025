using BookStore.Domain.Common;
using BookStore.Domain.ValueObjects;

namespace BookStore.Domain.Entities;

public class Sale : BaseEntity
{
    public int Quantity { get; set; }
    public Money UnitPrice { get; set; } = null!;
    public Money TotalPrice { get; set; } = null!;
    public DateTime SaleDate { get; set; }

    // Foreign Keys
    public int CustomerId { get; set; }
    public int BookId { get; set; }

    // Navigation properties
    public virtual Customer Customer { get; set; } = null!;
    public virtual Book Book { get; set; } = null!;

    // Métodos de conveniência para queries (sem lógica de negócio)
    public bool IsRecentSale(int days = 15) => SaleDate >= DateTime.UtcNow.AddDays(-days);
    public bool IsToday => SaleDate.Date == DateTime.Today;
    public bool IsThisMonth => SaleDate.Year == DateTime.Now.Year && SaleDate.Month == DateTime.Now.Month;
    public bool IsThisYear => SaleDate.Year == DateTime.Now.Year;
    public string FormattedUnitPrice => UnitPrice?.ToString() ?? string.Empty;
    public string FormattedTotalPrice => TotalPrice?.ToString() ?? string.Empty;
    public decimal UnitPriceAmount => UnitPrice?.Amount ?? 0;
    public decimal TotalPriceAmount => TotalPrice?.Amount ?? 0;
    public string Currency => UnitPrice?.Currency ?? "BRL";
    public Money CalculatedTotal => UnitPrice?.Multiply(Quantity) ?? Money.Create(0);
}

