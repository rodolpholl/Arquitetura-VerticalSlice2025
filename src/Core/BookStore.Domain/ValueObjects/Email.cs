using System.Text.RegularExpressions;

namespace BookStore.Domain.ValueObjects;

public record Email
{
    private static readonly Regex EmailRegex = new(
        @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    // Domínios brasileiros comuns para validação adicional
    private static readonly HashSet<string> CommonBrazilianDomains = new(StringComparer.OrdinalIgnoreCase)
    {
        "gmail.com", "hotmail.com", "outlook.com", "yahoo.com.br", "uol.com.br",
        "bol.com.br", "terra.com.br", "ig.com.br", "globo.com", "r7.com"
    };

    public string Value { get; init; }
    public string Domain => Value?.Contains('@') == true ? Value.Split('@')[1] : string.Empty;
    public string LocalPart => Value?.Contains('@') == true ? Value.Split('@')[0] : string.Empty;
    public bool IsCommonBrazilianProvider => !string.IsNullOrEmpty(Domain) && CommonBrazilianDomains.Contains(Domain);

    private Email(string value)
    {
        Value = value;
    }
    
    // Construtor sem parâmetros para EF Core
    protected Email() : this(string.Empty) { }

    public static Email Create(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new InvalidOperationException("Email cannot be empty");

        email = email.Trim().ToLowerInvariant();

        if (email.Length > 254) // RFC 5321 limit
            throw new InvalidOperationException("Email cannot exceed 254 characters");

        if (!EmailRegex.IsMatch(email))
            throw new InvalidOperationException("Invalid email format");

        var parts = email.Split('@');
        if (parts[0].Length > 64) // RFC 5321 local part limit
            throw new InvalidOperationException("Email local part cannot exceed 64 characters");

        // Validações adicionais
        if (email.Contains(".."))
            throw new InvalidOperationException("Email cannot contain consecutive dots");

        if (email.StartsWith('.') || email.EndsWith('.'))
            throw new InvalidOperationException("Email cannot start or end with a dot");

        return new Email(email);
    }

    public bool IsDisposableEmail()
    {
        // Lista básica de provedores de email temporário
        var disposableDomains = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "10minutemail.com", "tempmail.org", "guerrillamail.com",
            "mailinator.com", "throwaway.email"
        };

        return !string.IsNullOrEmpty(Domain) && disposableDomains.Contains(Domain);
    }

    public static implicit operator string(Email email) => email.Value;
    public override string ToString() => Value;
}

