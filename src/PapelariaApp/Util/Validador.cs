using System.Net.Mail;

namespace PapelariaApp.Util;

/// <summary>Validações de campos obrigatórios e formatos. Lançam RegraNegocioException.</summary>
public static class Validador
{
    public static void Obrigatorio(string valor, string campo)
    {
        if (string.IsNullOrWhiteSpace(valor))
            throw new RegraNegocioException($"O campo \"{campo}\" é obrigatório.");
    }

    public static string SomenteDigitos(string valor) =>
        new string((valor ?? "").Where(char.IsDigit).ToArray());

    public static void DocumentoOpcional(string valor, int tamanho, string campo)
    {
        string d = SomenteDigitos(valor);
        if (d.Length != 0 && d.Length != tamanho)
            throw new RegraNegocioException($"{campo} deve ter {tamanho} dígitos.");
    }

    public static void EmailOpcional(string valor)
    {
        if (string.IsNullOrWhiteSpace(valor)) return;
        try { _ = new MailAddress(valor.Trim()); }
        catch { throw new RegraNegocioException("E-mail inválido."); }
    }

    public static decimal Decimal(string texto, string campo)
    {
        if (!decimal.TryParse(texto, out decimal v) || v < 0)
            throw new RegraNegocioException($"Valor inválido no campo \"{campo}\".");
        return v;
    }

    public static string NuloSeVazio(string s) => string.IsNullOrWhiteSpace(s) ? null : s.Trim();
}
