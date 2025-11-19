using System.Text.RegularExpressions;

namespace BookStore.Domain.ValueObjects;

public record CPF
{
    private static readonly Regex CPFRegex = new(@"^\d{11}$", RegexOptions.Compiled);

    // CPFs inválidos conhecidos (todos os dígitos iguais)
    private static readonly HashSet<string> InvalidCPFs = new()
    {
        "00000000000", "11111111111", "22222222222", "33333333333", "44444444444",
        "55555555555", "66666666666", "77777777777", "88888888888", "99999999999"
    };

    public string Value { get; init; }
    public string FormattedValue => FormatCPF(Value);

    // Construtor privado para uso interno
    private CPF(string value)
    {
        Value = value;
    }
    
    // Construtor sem parâmetros para EF Core
    protected CPF() : this(string.Empty) { }

    public static CPF Create(string cpf)
    {
        if (string.IsNullOrWhiteSpace(cpf))
            throw new ArgumentException("CPF cannot be empty", nameof(cpf));

        // Remove pontos, hífens e espaços
        cpf = Regex.Replace(cpf, @"[^\d]", "");

        if (!CPFRegex.IsMatch(cpf))
            throw new ArgumentException("CPF must contain exactly 11 digits", nameof(cpf));

        if (InvalidCPFs.Contains(cpf))
            throw new ArgumentException("Invalid CPF - all digits are the same", nameof(cpf));

        if (!IsValidCPF(cpf))
            throw new ArgumentException("Invalid CPF - verification digits are incorrect", nameof(cpf));

        return new CPF(cpf);
    }

    public static bool TryCreate(string cpf, out CPF? result)
    {
        try
        {
            result = Create(cpf);
            return true;
        }
        catch
        {
            result = null;
            return false;
        }
    }

    private static bool IsValidCPF(string cpf)
    {
        // Calcula o primeiro dígito verificador
        var sum = 0;
        for (int i = 0; i < 9; i++)
        {
            sum += int.Parse(cpf[i].ToString()) * (10 - i);
        }

        var remainder = sum % 11;
        var firstDigit = remainder < 2 ? 0 : 11 - remainder;

        if (int.Parse(cpf[9].ToString()) != firstDigit)
            return false;

        // Calcula o segundo dígito verificador
        sum = 0;
        for (int i = 0; i < 10; i++)
        {
            sum += int.Parse(cpf[i].ToString()) * (11 - i);
        }

        remainder = sum % 11;
        var secondDigit = remainder < 2 ? 0 : 11 - remainder;

        return int.Parse(cpf[10].ToString()) == secondDigit;
    }

    private static string FormatCPF(string cpf)
    {
        if (string.IsNullOrEmpty(cpf) || cpf.Length != 11) return cpf;
        return $"{cpf[..3]}.{cpf.Substring(3, 3)}.{cpf.Substring(6, 3)}-{cpf.Substring(9, 2)}";
    }

    public static bool IsValid(string cpf)
    {
        return TryCreate(cpf, out _);
    }

    public static implicit operator string(CPF cpf) => cpf.Value;
    public override string ToString() => FormattedValue;
}

