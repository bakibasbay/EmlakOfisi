using System.Text.RegularExpressions;
using DevExpress.XtraEditors.DXErrorProvider;

namespace EmlakOfisi.UI;

/// <summary>
/// DXValidationProvider için özel kural: e-posta isteğe bağlıdır,
/// ama girildiyse "ad@alan.uzanti" biçiminde olmalıdır.
/// </summary>
public class EpostaKurali : ValidationRule
{
    private static readonly Regex Bicim = new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);

    public EpostaKurali()
    {
        ErrorText = "Geçerli bir e-posta adresi girin (ör. ad@alanadi.com).";
        ErrorType = ErrorType.Critical;
    }

    public override bool Validate(Control control, object value)
    {
        var metin = value?.ToString()?.Trim();
        return string.IsNullOrEmpty(metin) || Bicim.IsMatch(metin);
    }
}
