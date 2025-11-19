using System.Globalization;

namespace BookStore.Domain.ValueObjects;

public record Money
{
    // Moedas suportadas
    private static readonly Dictionary<string, CurrencyInfo> SupportedCurrencies = new()
    {
        { "BRL", new CurrencyInfo("BRL", "Real Brasileiro", "R$", 2) },
        { "USD", new CurrencyInfo("USD", "Dólar Americano", "$", 2) },
        { "EUR", new CurrencyInfo("EUR", "Euro", "€", 2) },
        { "GBP", new CurrencyInfo("GBP", "Libra Esterlina", "£", 2) },
        { "JPY", new CurrencyInfo("JPY", "Iene Japonês", "¥", 0) },
        { "CAD", new CurrencyInfo("CAD", "Dólar Canadense", "C$", 2) },
        { "AUD", new CurrencyInfo("AUD", "Dólar Australiano", "A$", 2) },
        { "CHF", new CurrencyInfo("CHF", "Franco Suíço", "CHF", 2) }
    };

    public decimal Amount { get; init; }
    public string Currency { get; init; }
    public CurrencyInfo CurrencyInfo => !string.IsNullOrEmpty(Currency) && SupportedCurrencies.ContainsKey(Currency) 
        ? SupportedCurrencies[Currency] 
        : SupportedCurrencies["BRL"];

    private Money(decimal amount, string currency)
    {
        Amount = amount;
        Currency = currency;
    }
    
    // Construtor sem parâmetros para EF Core
    protected Money() : this(0, "BRL") { }

    public static Money Create(decimal amount, string currency = "BRL")
    {
        if (amount < 0)
            throw new ArgumentException("Amount cannot be negative", nameof(amount));

        if (string.IsNullOrWhiteSpace(currency))
            throw new ArgumentException("Currency cannot be empty", nameof(currency));

        currency = currency.ToUpperInvariant();

        if (!SupportedCurrencies.ContainsKey(currency))
            throw new ArgumentException($"Currency '{currency}' is not supported", nameof(currency));

        // Arredondar para o número correto de casas decimais da moeda
        var currencyInfo = SupportedCurrencies[currency];
        var roundedAmount = Math.Round(amount, currencyInfo.DecimalPlaces, MidpointRounding.AwayFromZero);

        return new Money(roundedAmount, currency);
    }

    public static Money Zero(string currency = "BRL")
    {
        return Create(0, currency);
    }

    public static bool TryCreate(decimal amount, string currency, out Money? result)
    {
        try
        {
            result = Create(amount, currency);
            return true;
        }
        catch
        {
            result = null;
            return false;
        }
    }

    // Operações aritméticas
    public Money Add(Money other)
    {
        ValidateSameCurrency(other);
        return Create(Amount + other.Amount, Currency);
    }

    public Money Subtract(Money other)
    {
        ValidateSameCurrency(other);
        var result = Amount - other.Amount;

        if (result < 0)
            throw new InvalidOperationException("Subtraction would result in negative amount");

        return Create(result, Currency);
    }

    public Money Multiply(decimal multiplier)
    {
        if (multiplier < 0)
            throw new ArgumentException("Multiplier cannot be negative", nameof(multiplier));

        return Create(Amount * multiplier, Currency);
    }

    public Money Multiply(int quantity)
    {
        if (quantity < 0)
            throw new ArgumentException("Quantity cannot be negative", nameof(quantity));

        return Create(Amount * quantity, Currency);
    }

    public Money Divide(decimal divisor)
    {
        if (divisor <= 0)
            throw new ArgumentException("Divisor must be greater than zero", nameof(divisor));

        return Create(Amount / divisor, Currency);
    }

    public Money Divide(int divisor)
    {
        if (divisor <= 0)
            throw new ArgumentException("Divisor must be greater than zero", nameof(divisor));

        return Create(Amount / divisor, Currency);
    }

    // Operações de porcentagem
    public Money AddPercentage(decimal percentage)
    {
        if (percentage < -100)
            throw new ArgumentException("Percentage cannot be less than -100%", nameof(percentage));

        var multiplier = 1 + (percentage / 100);
        return Create(Amount * multiplier, Currency);
    }

    public Money SubtractPercentage(decimal percentage)
    {
        if (percentage < 0 || percentage > 100)
            throw new ArgumentException("Percentage must be between 0 and 100", nameof(percentage));

        var multiplier = 1 - (percentage / 100);
        return Create(Amount * multiplier, Currency);
    }

    public Money CalculatePercentage(decimal percentage)
    {
        if (percentage < 0)
            throw new ArgumentException("Percentage cannot be negative", nameof(percentage));

        return Create((Amount * percentage) / 100, Currency);
    }

    // Operadores de comparação
    public static bool operator >(Money left, Money right)
    {
        left.ValidateSameCurrency(right);
        return left.Amount > right.Amount;
    }

    public static bool operator <(Money left, Money right)
    {
        left.ValidateSameCurrency(right);
        return left.Amount < right.Amount;
    }

    public static bool operator >=(Money left, Money right)
    {
        left.ValidateSameCurrency(right);
        return left.Amount >= right.Amount;
    }

    public static bool operator <=(Money left, Money right)
    {
        left.ValidateSameCurrency(right);
        return left.Amount <= right.Amount;
    }

    // Operadores aritméticos
    public static Money operator +(Money left, Money right)
    {
        return left.Add(right);
    }

    public static Money operator -(Money left, Money right)
    {
        return left.Subtract(right);
    }

    public static Money operator *(Money money, decimal multiplier)
    {
        return money.Multiply(multiplier);
    }

    public static Money operator *(Money money, int quantity)
    {
        return money.Multiply(quantity);
    }

    public static Money operator /(Money money, decimal divisor)
    {
        return money.Divide(divisor);
    }

    public static Money operator /(Money money, int divisor)
    {
        return money.Divide(divisor);
    }

    // Métodos de verificação
    public bool IsZero() => Amount == 0;
    public bool IsPositive() => Amount > 0;
    public bool IsNegative() => Amount < 0; // Nunca deveria ser true, mas mantemos para completude
    public bool HasSameCurrency(Money other) => Currency == other.Currency;

    // Métodos de formatação
    public string ToFormattedString()
    {
        var culture = GetCultureForCurrency();
        return Amount.ToString("C", culture);
    }

    public string ToFormattedString(string format)
    {
        var culture = GetCultureForCurrency();
        return Amount.ToString(format, culture);
    }

    public string ToSimpleString()
    {
        return $"{CurrencyInfo.Symbol} {Amount:N2}";
    }

    public string ToInternationalString()
    {
        return $"{Amount:N2} {Currency}";
    }

    // Conversão para diferentes moedas (placeholder - seria implementado com API de câmbio)
    public Money ConvertTo(string targetCurrency, decimal exchangeRate)
    {
        if (targetCurrency == Currency)
            return this;

        if (exchangeRate <= 0)
            throw new ArgumentException("Exchange rate must be greater than zero", nameof(exchangeRate));

        var convertedAmount = Amount * exchangeRate;
        return Create(convertedAmount, targetCurrency);
    }

    // Métodos estáticos de conveniência
    public static Money FromBRL(decimal amount) => Create(amount, "BRL");
    public static Money FromUSD(decimal amount) => Create(amount, "USD");
    public static Money FromEUR(decimal amount) => Create(amount, "EUR");

    public static Money Max(Money first, Money second)
    {
        first.ValidateSameCurrency(second);
        return first.Amount >= second.Amount ? first : second;
    }

    public static Money Min(Money first, Money second)
    {
        first.ValidateSameCurrency(second);
        return first.Amount <= second.Amount ? first : second;
    }

    public static Money Sum(IEnumerable<Money> amounts)
    {
        var amountsList = amounts.ToList();
        if (!amountsList.Any())
            return Zero();

        var firstCurrency = amountsList.First().Currency;
        if (amountsList.Any(m => m.Currency != firstCurrency))
            throw new InvalidOperationException("Cannot sum money with different currencies");

        var total = amountsList.Sum(m => m.Amount);
        return Create(total, firstCurrency);
    }

    public static Money Average(IEnumerable<Money> amounts)
    {
        var amountsList = amounts.ToList();
        if (!amountsList.Any())
            return Zero();

        var sum = Sum(amountsList);
        return sum.Divide(amountsList.Count);
    }

    // Métodos auxiliares privados
    private void ValidateSameCurrency(Money other)
    {
        if (Currency != other.Currency)
            throw new InvalidOperationException($"Cannot perform operation between {Currency} and {other.Currency}");
    }

    private CultureInfo GetCultureForCurrency()
    {
        return Currency switch
        {
            "BRL" => new CultureInfo("pt-BR"),
            "USD" => new CultureInfo("en-US"),
            "EUR" => new CultureInfo("de-DE"),
            "GBP" => new CultureInfo("en-GB"),
            "JPY" => new CultureInfo("ja-JP"),
            "CAD" => new CultureInfo("en-CA"),
            "AUD" => new CultureInfo("en-AU"),
            "CHF" => new CultureInfo("de-CH"),
            _ => CultureInfo.InvariantCulture
        };
    }

    // Validação de moedas suportadas
    public static bool IsSupportedCurrency(string currency)
    {
        return SupportedCurrencies.ContainsKey(currency?.ToUpperInvariant() ?? string.Empty);
    }

    public static IReadOnlyCollection<string> GetSupportedCurrencies()
    {
        return SupportedCurrencies.Keys.ToList().AsReadOnly();
    }

    public static CurrencyInfo GetCurrencyInfo(string currency)
    {
        currency = currency?.ToUpperInvariant() ?? string.Empty;
        return SupportedCurrencies.TryGetValue(currency, out var info)
            ? info
            : throw new ArgumentException($"Currency '{currency}' is not supported");
    }

    // Conversões implícitas e explícitas
    public static implicit operator decimal(Money money) => money.Amount;
    public static explicit operator Money(decimal amount) => Create(amount);

    // Override de métodos base
    public override string ToString() => ToFormattedString();

    public virtual bool Equals(Money? other)
    {
        if (other is null) return false;
        return Amount == other.Amount && Currency == other.Currency;
    }

    public override int GetHashCode() => HashCode.Combine(Amount, Currency);
}

public record CurrencyInfo(
    string Code,
    string Name,
    string Symbol,
    int DecimalPlaces
);
