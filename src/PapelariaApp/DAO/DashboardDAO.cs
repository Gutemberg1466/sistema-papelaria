using MySqlConnector;
using PapelariaApp.Data;

namespace PapelariaApp.DAO;

/// <summary>Indicadores da tela principal.</summary>
public class DashboardDAO
{
    public (int vendasHoje, decimal faturamentoHoje, decimal faturamentoMes, int estoqueBaixo, int clientes) Indicadores()
    {
        using var con = Conexao.Abrir();
        int vendasHoje = (int)Escalar(con, "SELECT COUNT(*) FROM vendas WHERE DATE(data_venda) = CURDATE()");
        decimal fatHoje = Escalar(con, "SELECT COALESCE(SUM(valor_total),0) FROM vendas WHERE DATE(data_venda) = CURDATE()");
        decimal fatMes = Escalar(con,
            "SELECT COALESCE(SUM(valor_total),0) FROM vendas WHERE YEAR(data_venda)=YEAR(CURDATE()) AND MONTH(data_venda)=MONTH(CURDATE())");
        int baixo = (int)Escalar(con, "SELECT COUNT(*) FROM vw_estoque_baixo");
        int clientes = (int)Escalar(con, "SELECT COUNT(*) FROM clientes WHERE ativo = 1");
        return (vendasHoje, fatHoje, fatMes, baixo, clientes);
    }

    private static decimal Escalar(MySqlConnection con, string sql)
    {
        using var cmd = new MySqlCommand(sql, con);
        return Convert.ToDecimal(cmd.ExecuteScalar());
    }
}
