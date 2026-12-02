using MySqlConnector;
using PapelariaApp.Data;
using PapelariaApp.Models;
using PapelariaApp.Util;

namespace PapelariaApp.DAO;

public class EstoqueDAO
{
    /// <summary>
    /// Registra entrada ou saída manual de estoque. Atualiza o saldo e grava o histórico
    /// na mesma transação. Bloqueia a linha (FOR UPDATE) para evitar saldo negativo em acessos simultâneos.
    /// </summary>
    public void Movimentar(int produtoId, int usuarioId, string tipo, int quantidade, string motivo)
    {
        if (quantidade <= 0) throw new RegraNegocioException("A quantidade deve ser maior que zero.");
        if (tipo != "ENTRADA" && tipo != "SAIDA") throw new RegraNegocioException("Tipo de movimentação inválido.");

        using var con = Conexao.Abrir();
        using var tx = con.BeginTransaction();
        try
        {
            using var sel = new MySqlCommand("SELECT quantidade FROM estoque WHERE produto_id = @id FOR UPDATE", con, tx);
            sel.Parameters.AddWithValue("@id", produtoId);
            object atual = sel.ExecuteScalar();
            if (atual == null) throw new RegraNegocioException("Produto sem registro de estoque.");

            int saldo = Convert.ToInt32(atual);
            int novo = tipo == "ENTRADA" ? saldo + quantidade : saldo - quantidade;
            if (novo < 0) throw new RegraNegocioException($"Estoque insuficiente. Saldo atual: {saldo}.");

            using var upd = new MySqlCommand("UPDATE estoque SET quantidade = @q WHERE produto_id = @id", con, tx);
            upd.Parameters.AddWithValue("@q", novo);
            upd.Parameters.AddWithValue("@id", produtoId);
            upd.ExecuteNonQuery();

            using var mov = new MySqlCommand(
                @"INSERT INTO movimentacoes_estoque (produto_id, usuario_id, tipo, quantidade, motivo)
                  VALUES (@p, @u, @t, @q, @m)", con, tx);
            mov.Parameters.AddWithValue("@p", produtoId);
            mov.Parameters.AddWithValue("@u", usuarioId);
            mov.Parameters.AddWithValue("@t", tipo);
            mov.Parameters.AddWithValue("@q", quantidade);
            mov.Parameters.AddWithValue("@m", (object)Validador.NuloSeVazio(motivo) ?? DBNull.Value);
            mov.ExecuteNonQuery();

            tx.Commit();
        }
        catch { tx.Rollback(); throw; }
    }

    public List<Movimentacao> ListarMovimentacoes(int produtoId, int limite = 50)
    {
        var lista = new List<Movimentacao>();
        using var con = Conexao.Abrir();
        using var cmd = new MySqlCommand(
            @"SELECT m.data_mov, m.tipo, m.quantidade, m.motivo, u.nome AS usuario
              FROM movimentacoes_estoque m
              LEFT JOIN usuarios u ON u.id = m.usuario_id
              WHERE m.produto_id = @id ORDER BY m.data_mov DESC, m.id DESC LIMIT @lim", con);
        cmd.Parameters.AddWithValue("@id", produtoId);
        cmd.Parameters.AddWithValue("@lim", limite);
        using var r = cmd.ExecuteReader();
        while (r.Read())
            lista.Add(new Movimentacao
            {
                Data = r.Data("data_mov"), Tipo = r.Str("tipo"), Quantidade = r.Int("quantidade"),
                Motivo = r.Str("motivo"), Usuario = r.Str("usuario")
            });
        return lista;
    }
}
