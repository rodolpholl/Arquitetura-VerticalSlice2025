using BookStore.Domain.Common;

namespace BookStore.Domain.Entities;

public class Author : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Biography { get; set; }
    public DateTime? BirthDate { get; set; }
    public string? Nationality { get; set; }

    // Navigation property
    public virtual ICollection<Book> Books { get; set; } = new List<Book>();

    // Métodos de conveniência para queries (sem lógica de negócio)
    public bool HasBirthDate => BirthDate.HasValue;
    public bool HasBiography => !string.IsNullOrWhiteSpace(Biography);
    public bool HasNationality => !string.IsNullOrWhiteSpace(Nationality);
    public int Age => BirthDate.HasValue ? DateTime.Today.Year - BirthDate.Value.Year : 0;
    public bool IsAlive => BirthDate.HasValue; // Simplificado - não temos data de morte
    public int BooksCount => Books?.Count(b => !b.IsDeleted) ?? 0;
    public bool HasPublishedBooks => Books?.Any(b => !b.IsDeleted) ?? false;
}

