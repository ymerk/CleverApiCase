namespace Clever.ChargeTags.Domain;

public readonly record struct ChargeTagId
{
    private const string Prefix = "dk-";
    private const string Suffix = "-clever";
    private const int DigitCount = 10;

    public string Value { get; }

    private ChargeTagId(string value) => Value = value;

    public static ChargeTagId Parse(string? input)
    {
        if (!TryParse(input, out var id))
        {
            throw new FormatException("Invalid ID. Format is: dk-{10cifre}-clever");
        }

        return id;
    }

    public static bool TryParse(string? input, out ChargeTagId id)
    {
        id = default;

        if (string.IsNullOrWhiteSpace(input))
        {
            return false;
        }

        var value = input.Trim();

        var validLength = Prefix.Length + DigitCount + Suffix.Length;
        if (value.Length != validLength)
        {
            return false;
        }

        if (!value.StartsWith(Prefix, StringComparison.Ordinal) ||
            !value.EndsWith(Suffix, StringComparison.Ordinal))
        {
            return false;
        }

        foreach (var c in value.AsSpan(Prefix.Length, DigitCount))
        {
            if (!char.IsAsciiDigit(c))
            {
                return false;
            }
        }

        id = new ChargeTagId(value);
        return true;
    }

    public override string ToString() => Value;
}
