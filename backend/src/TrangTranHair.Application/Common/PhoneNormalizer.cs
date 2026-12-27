namespace TrangTranHair.Application.Common;

public static class PhoneNormalizer
{
    /// <summary>Digits only, with the +84 prefix written as a leading 0 so both spellings match.</summary>
    public static string Normalize(string phone)
    {
        var digits = new string(phone.Where(char.IsDigit).ToArray());
        return digits.Length == 11 && digits.StartsWith("84", StringComparison.Ordinal) ? $"0{digits[2..]}" : digits;
    }
}
