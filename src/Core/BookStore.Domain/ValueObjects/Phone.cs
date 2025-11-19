using System.Text.RegularExpressions;

namespace BookStore.Domain.ValueObjects;

public enum PhoneType
{
    Landline,
    Mobile
}

public record Phone
{
    private static readonly Regex BrazilianPhoneRegex = new(
        @"^(\+55\s?)?(\(?\d{2}\)?\s?)?(9\s?)?\d{4}[-\s]?\d{4}$",
        RegexOptions.Compiled);

    private static readonly Regex CleanPhoneRegex = new(@"^\d{10,11}$", RegexOptions.Compiled);

    // Códigos de área válidos do Brasil
    private static readonly HashSet<string> ValidAreaCodes = new()
    {
        "11", "12", "13", "14", "15", "16", "17", "18", "19", // São Paulo
        "21", "22", "24", // Rio de Janeiro
        "27", "28", // Espírito Santo
        "31", "32", "33", "34", "35", "37", "38", // Minas Gerais
        "41", "42", "43", "44", "45", "46", // Paraná
        "47", "48", "49", // Santa Catarina
        "51", "53", "54", "55", // Rio Grande do Sul
        "61", // Distrito Federal
        "62", "64", // Goiás
        "63", // Tocantins
        "65", "66", // Mato Grosso
        "67", // Mato Grosso do Sul
        "68", // Acre
        "69", // Rondônia
        "71", "73", "74", "75", "77", // Bahia
        "79", // Sergipe
        "81", "87", // Pernambuco
        "82", // Alagoas
        "83", // Paraíba
        "84", // Rio Grande do Norte
        "85", "88", // Ceará
        "86", "89", // Piauí
        "91", "93", "94", // Pará
        "92", "97", // Amazonas
        "95", // Roraima
        "96", // Amapá
        "98", "99" // Maranhão
    };

    public string Value { get; init; }
    public string FormattedValue => FormatPhone(Value);
    public PhoneType Type { get; init; }
    public string AreaCode { get; init; }
    public bool IsValid => !string.IsNullOrEmpty(AreaCode) && ValidAreaCodes.Contains(AreaCode);

    private Phone(string value, PhoneType type, string areaCode)
    {
        Value = value;
        Type = type;
        AreaCode = areaCode;
    }
    
    // Construtor sem parâmetros para EF Core
    protected Phone() : this(string.Empty, PhoneType.Landline, string.Empty) { }

    public static Phone Create(string phone)
    {
        if (string.IsNullOrWhiteSpace(phone))
            throw new ArgumentException("Phone cannot be empty", nameof(phone));

        if (!BrazilianPhoneRegex.IsMatch(phone))
            throw new ArgumentException("Invalid Brazilian phone format", nameof(phone));

        // Limpa o telefone mantendo apenas dígitos
        var cleanPhone = Regex.Replace(phone, @"[^\d]", "");

        // Remove código do país se presente
        if (cleanPhone.StartsWith("55") && cleanPhone.Length > 11)
        {
            cleanPhone = cleanPhone[2..];
        }

        if (!CleanPhoneRegex.IsMatch(cleanPhone))
            throw new ArgumentException("Phone must have 10 or 11 digits", nameof(phone));

        var areaCode = cleanPhone[..2];

        if (!ValidAreaCodes.Contains(areaCode))
            throw new ArgumentException($"Invalid area code: {areaCode}", nameof(phone));

        var phoneType = DeterminePhoneType(cleanPhone);

        return new Phone(cleanPhone, phoneType, areaCode);
    }

    public static bool TryCreate(string phone, out Phone? result)
    {
        try
        {
            result = Create(phone);
            return true;
        }
        catch
        {
            result = null;
            return false;
        }
    }

    private static PhoneType DeterminePhoneType(string cleanPhone)
    {
        // Telefone com 11 dígitos e terceiro dígito 9 = celular
        if (cleanPhone.Length == 11 && cleanPhone[2] == '9')
            return PhoneType.Mobile;

        // Telefone com 10 dígitos = fixo
        if (cleanPhone.Length == 10)
            return PhoneType.Landline;

        // Telefone com 11 dígitos mas terceiro dígito não é 9 = fixo com código especial
        return PhoneType.Landline;
    }

    private static string FormatPhone(string phone)
    {
        if (string.IsNullOrEmpty(phone)) return phone;
        
        return phone.Length switch
        {
            10 => $"({phone[..2]}) {phone.Substring(2, 4)}-{phone.Substring(6, 4)}",
            11 => $"({phone[..2]}) {phone.Substring(2, 5)}-{phone.Substring(7, 4)}",
            _ => phone
        };
    }

    public string ToInternationalFormat()
    {
        return $"+55 {FormattedValue}";
    }

    public bool IsMobile() => Type == PhoneType.Mobile;
    public bool IsLandline() => Type == PhoneType.Landline;

    public static bool IsValidAreaCode(string areaCode)
    {
        return ValidAreaCodes.Contains(areaCode);
    }

    public static implicit operator string(Phone phone) => phone.Value;
    public override string ToString() => FormattedValue;
}