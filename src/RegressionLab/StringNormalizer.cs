using System.Text.RegularExpressions;

namespace RegressionLab;

public static class StringNormalizer
{
    // BUGS: ��������� ������������� � �������� �����, ������������� ����������� �� �������������.
    public static string NormalizeProductCode(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
            return string.Empty;

        var s = raw.Trim();

        s = Regex.Replace(s, @"[^A-Za-z0-9]+", "-");

        s = s.Trim('-');

        return s.ToUpperInvariant();
    }
}
