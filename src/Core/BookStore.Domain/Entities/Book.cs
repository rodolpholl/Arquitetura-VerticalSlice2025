using BookStore.Domain.Common;
using BookStore.Domain.ValueObjects;

namespace BookStore.Domain.Entities;

public class Book : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public ISBN ISBN { get; set; } = null!;
    public Money Price { get; set; } = null!;
    public int Stock { get; set; }
    public DateTime? PublishedDate { get; set; }
    public string? Description { get; set; }

    // Foreign Key
    public int AuthorId { get; set; }

    // Navigation properties
    public virtual Author Author { get; set; } = null!;
    public virtual ICollection<Sale> Sales { get; set; } = new List<Sale>();

    // Métodos de conveniência para queries (sem lógica de negócio)
    public bool IsAvailable => Stock > 0 && !IsDeleted;
    public bool IsInStock(int quantity) => Stock >= quantity;
    public bool IsPublished => PublishedDate.HasValue && PublishedDate.Value <= DateTime.Today;
    public bool IsNewRelease => PublishedDate.HasValue && PublishedDate.Value >= DateTime.Today.AddMonths(-6);
    public string FormattedISBN => ISBN?.ToString() ?? string.Empty;
    public string FormattedPrice => Price?.ToString() ?? string.Empty;
}

