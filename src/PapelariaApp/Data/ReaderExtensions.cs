using System.Data.Common;

namespace PapelariaApp.Data;

/// <summary>Métodos auxiliares para ler colunas pelo nome, tratando NULL.</summary>
public static class ReaderExtensions
{
    public static int Int(this DbDataReader r, string c) => Convert.ToInt32(r[c]);
    public static int? IntN(this DbDataReader r, string c) => r[c] is DBNull ? null : Convert.ToInt32(r[c]);
    public static decimal Dec(this DbDataReader r, string c) => Convert.ToDecimal(r[c]);
    public static string Str(this DbDataReader r, string c) => r[c] is DBNull ? null : Convert.ToString(r[c]);
    public static DateTime Data(this DbDataReader r, string c) => Convert.ToDateTime(r[c]);
    public static bool Bool(this DbDataReader r, string c) => Convert.ToInt32(r[c]) != 0;
}
