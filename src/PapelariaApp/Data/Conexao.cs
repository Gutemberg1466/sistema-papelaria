using System.Text.Json;
using MySqlConnector;

namespace PapelariaApp.Data;

/// <summary>Classe de conexão: lê a string de conexão do appsettings.json e abre conexões MySQL.</summary>
public static class Conexao
{
    private static string _stringConexao;

    public static string StringConexao => _stringConexao ??= Carregar();

    private static string Carregar()
    {
        string caminho = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        if (!File.Exists(caminho))
            throw new FileNotFoundException("Arquivo appsettings.json não encontrado em: " + caminho);

        using var doc = JsonDocument.Parse(File.ReadAllText(caminho));
        return doc.RootElement.GetProperty("ConnectionString").GetString();
    }

    /// <summary>Abre e devolve uma nova conexão (quem chamar deve descartar com using).</summary>
    public static MySqlConnection Abrir()
    {
        var con = new MySqlConnection(StringConexao);
        con.Open();
        return con;
    }

    public static bool Testar(out string erro)
    {
        try
        {
            using var con = Abrir();
            erro = null;
            return true;
        }
        catch (Exception ex)
        {
            erro = ex.Message;
            return false;
        }
    }
}
