using System.Globalization;
using System.Text;
namespace SLib23T1080025.BusinessLayer;
public sealed class CatalogValidationException(string fieldName, string message) : ArgumentException(message)
{
    public string FieldName { get; } = fieldName;
}
public static class CatalogText
{
    public static string Fold(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return string.Empty;
        var normalized = value.Trim().Normalize(NormalizationForm.FormD);
        var builder = new StringBuilder(normalized.Length);
        foreach (var ch in normalized)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark)
                builder.Append(ch is 'đ' or 'Đ' ? 'd' : char.ToLowerInvariant(ch));
        }
        return string.Join(' ', builder.ToString().Split(' ', StringSplitOptions.RemoveEmptyEntries));
    }
    public static bool Same(string? left, string? right) => Fold(left) == Fold(right) && Fold(left).Length > 0;
    public static string NormalizeSort(string? sort) => sort?.Trim().ToLowerInvariant() switch
    {
        "usage" => "usage", "status" => "status", "newest" => "newest", "name-desc" => "name-desc", _ => "name"
    };
}
