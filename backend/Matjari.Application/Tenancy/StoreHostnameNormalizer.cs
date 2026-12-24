using System.Globalization;
using System.Net;
namespace Matjari.Application.Tenancy;
/// <summary>Canonicalizes DNS hostnames before looking them up in the verified store-domain registry.</summary>
public static class StoreHostnameNormalizer
{
    public static bool TryNormalize(string? host, out string normalizedHost)
    {
        normalizedHost = string.Empty;
        if (string.IsNullOrWhiteSpace(host)) return false;
        var candidate = host.Trim();
        if (candidate.EndsWith(".", StringComparison.Ordinal)) candidate = candidate[..^1];
        if (candidate.Length is 0 or > 253 || candidate.Contains('/') || candidate.Contains('@') || candidate.Contains(':')) return false;
        try
        {
            var idn = new IdnMapping { UseStd3AsciiRules = true };
            var ascii = idn.GetAscii(candidate).ToLowerInvariant();
            if (ascii.Length is 0 or > 253 || IPAddress.TryParse(ascii, out _)) return false;
            foreach (var label in ascii.Split('.'))
            {
                if (label.Length is 0 or > 63 || label[0] == '-' || label[^1] == '-') return false;
                foreach (var character in label)
                {
                    if (!(character is >= 'a' and <= 'z') &&
                        !(character is >= '0' and <= '9') && character != '-') return false;
                }
            }
            normalizedHost = ascii;
            return true;
        }
        catch (ArgumentException) { return false; }
    }
}
