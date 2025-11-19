using System.Text.RegularExpressions;

namespace BookStore.Domain.ValueObjects;

public record ISBN
{
    private static readonly Regex ISBN13Regex = new(@"^978\d{10}$", RegexOptions.Compiled);
    private static readonly Regex ISBN10Regex = new(@"^\d{9}[\dX]$", RegexOptions.Compiled);

    public string Value { get; init; }

    private ISBN(string value)
    {
        Value = value;
    }
    
    // Construtor sem parâmetros para EF Core
    protected ISBN() : this(string.Empty) { }

    public static ISBN Create(string isbn)
    {
        if (string.IsNullOrWhiteSpace(isbn))
            throw new InvalidOperationException("ISBN cannot be empty");

        // Remove hífens e espaços
        isbn = isbn.Replace("-", "").Replace(" ", "").ToUpperInvariant();

        if (!ISBN13Regex.IsMatch(isbn) && !ISBN10Regex.IsMatch(isbn))
            throw new InvalidOperationException("Invalid ISBN format. Must be ISBN-10 or ISBN-13");

        return new ISBN(isbn);
    }

    public static implicit operator string(ISBN isbn) => isbn.Value;
    public override string ToString() => Value;
}

