using BookStore.Domain.Common;
using BookStore.Domain.ValueObjects;

namespace BookStore.Domain.Entities;

public class Customer : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public Email Email { get; set; } = default!;
    public CPF? CPF { get; set; }
    public Phone? Phone { get; set; }
    public string? Address { get; set; }

    // Navigation property
    public virtual ICollection<Sale> Sales { get; set; } = new List<Sale>();

    // Métodos de conveniência para queries (sem lógica de negócio)
    public bool HasCPF => CPF != null;
    public bool HasPhone => Phone != null;
    public bool HasMobilePhone => Phone?.IsMobile() == true;
    public bool HasLandlinePhone => Phone?.IsLandline() == true;
    public string FormattedCPF => CPF?.FormattedValue ?? string.Empty;
    public string FormattedPhone => Phone?.FormattedValue ?? string.Empty;
    public string InternationalPhone => Phone?.ToInternationalFormat() ?? string.Empty;
}

