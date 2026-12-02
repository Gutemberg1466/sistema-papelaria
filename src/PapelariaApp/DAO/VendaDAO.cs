using MySqlConnector;
using PapelariaApp.Data;
using PapelariaApp.Models;
using PapelariaApp.Util;

namespace PapelariaApp.DAO;

public class VendaDAO
{
    /// <summary>
    /// Registra a venda inteira em UMA transação: cabeçalho, itens, baixa de estoque e histórico.
    /// Se qualquer item não tiver estoque suficiente, tudo é desfeito (rollback).
    /// </summary>
    public int Registrar(Venda venda)
    {
        if (venda.Itens.Count == 0) throw new RegraNegocioException("Adicione ao menos um item à venda.");
        if (string.IsNullOrEmpty(venda.FormaPagamento)) throw new RegraNegocioException("Informe a forma de pagamento.");

        using var con = Conexao.Abrir();
        using var tx = con.BeginTransaction();
        try
        {
            using var cab = new MySqlCommand(
                @"INSERT INTO vendas (cliente_id, usuario_id, data_venda, forma_pagamento, valor_total)
                  VALUES (@cli, @usu, @data, @forma, @total)", con, tx);
            cab.Parameters.AddWithValue("@cli", (object)venda.ClienteId ?? DBNull.Value);
            cab.Parameters.AddWithValue("@usu", venda.UsuarioId);
            cab.Parameters.AddWithValue("@data", venda.DataVenda);
            cab.Parameters.AddWithValue("@forma", venda.FormaPagamento);
            cab.Parameters.AddWithValue("@total", venda.ValorTotal);
            cab.ExecuteNonQuery();
            int vendaId = (int)cab.LastInsertedId;

            foreach (var item in venda.Itens)
            {
                // 1) trava a linha de estoque e confere o saldo
                using var sel = new MySqlCommand("SELECT quantidade FROM estoque WHERE produto_id = @p FOR UPDATE", con, tx);
                sel.Parameters.AddWithValue("@p", item.ProdutoId);
                object saldoObj = sel.ExecuteScalar();
                int saldo = saldoObj == null ? 0 : Convert.ToInt32(saldoObj);
                if (saldo < item.Quantidade)
                    throw new RegraNegocioException(
                        $"Estoque insuficiente para \"{item.ProdutoNome}\". Disponível: {saldo}, solicitado: {item.Quantidade}.");

                // 2) grava o item (N:N vendas x produtos)
                using var ins = new MySqlCommand(
                    @"INSERT INTO itens_venda (venda_id, produto_id, quantidade, preco_unitario, desconto)
                      VALUES (@v, @p, @q, @preco, @desc)", con, tx);
                ins.Parameters.AddWithValue("@v", vendaId);
                ins.Parameters.AddWithValue("@p", item.ProdutoId);
                ins.Parameters.AddWithValue("@q", item.Quantidade);
                ins.Parameters.AddWithValue("@preco", item.PrecoUnitario);
                ins.Parameters.AddWithValue("@desc", item.Desconto);
                ins.ExecuteNonQuery();

                // 3) baixa automática do estoque
                using var upd = new MySqlCommand("UPDATE estoque SET quantidade = quantidade - @q WHERE produto_id = @p", con, tx);
                upd.Parameters.AddWithValue("@q", item.Quantidade);
                upd.Parameters.AddWithValue("@p", item.ProdutoId);
                upd.ExecuteNonQuery();

                // 4) histórico da movimentação
                using var mov = new MySqlCommand(
                    @"INSERT INTO movimentacoes_estoque (produto_id, usuario_id, tipo, quantidade, motivo)
                      VALUES (@p, @u, 'SAIDA', @q, @m)", con, tx);
                mov.Parameters.AddWithValue("@p", item.ProdutoId);
                mov.Parameters.AddWithValue("@u", venda.UsuarioId);
                mov.Parameters.AddWithValue("@q", item.Quantidade);
                mov.Parameters.AddWithValue("@m", $"Venda #{vendaId}");
                mov.ExecuteNonQuery();
            }

            tx.Commit();
            return vendaId;
        }
        catch { tx.Rollback(); throw; }
    }

    public List<VendaResumo> ListarResumo(DateTime inicio, DateTime fim)
    {
        var lista = new List<VendaResumo>();
        using var con = Conexao.Abrir();
        using var cmd = new MySqlCommand(
            @"SELECT id, data_venda, cliente, vendedor, forma_pagamento, qtd_itens, valor_total
              FROM vw_vendas_resumo
              WHERE data_venda >= @ini AND data_venda < @fim
              ORDER BY data_venda DESC", con);
        cmd.Parameters.AddWithValue("@ini", inicio.Date);
        cmd.Parameters.AddWithValue("@fim", fim.Date.AddDays(1));
        using var r = cmd.ExecuteReader();
        while (r.Read())
            lista.Add(new VendaResumo
            {
                Id = r.Int("id"), DataVenda = r.Data("data_venda"), Cliente = r.Str("cliente"),
                Vendedor = r.Str("vendedor"), FormaPagamento = r.Str("forma_pagamento"),
                QtdItens = r.Int("qtd_itens"), ValorTotal = r.Dec("valor_total")
            });
        return lista;
    }

    public List<ItemVenda> ListarItens(int vendaId)
    {
        var lista = new List<ItemVenda>();
        using var con = Conexao.Abrir();
        using var cmd = new MySqlCommand(
            @"SELECT iv.produto_id, p.codigo, p.nome, iv.quantidade, iv.preco_unitario, iv.desconto
              FROM itens_venda iv JOIN produtos p ON p.id = iv.produto_id
              WHERE iv.venda_id = @id ORDER BY p.nome", con);
        cmd.Parameters.AddWithValue("@id", vendaId);
        using var r = cmd.ExecuteReader();
        while (r.Read())
            lista.Add(new ItemVenda
            {
                ProdutoId = r.Int("produto_id"), Codigo = r.Str("codigo"), ProdutoNome = r.Str("nome"),
                Quantidade = r.Int("quantidade"), PrecoUnitario = r.Dec("preco_unitario"), Desconto = r.Dec("desconto")
            });
        return lista;
    }

    public List<ProdutoVendido> ProdutosMaisVendidos(DateTime inicio, DateTime fim, int limite = 10)
    {
        var lista = new List<ProdutoVendido>();
        using var con = Conexao.Abrir();
        using var cmd = new MySqlCommand(
            @"SELECT p.nome, SUM(iv.quantidade) AS qtd, SUM(iv.subtotal) AS total
              FROM itens_venda iv
              JOIN vendas v   ON v.id = iv.venda_id
              JOIN produtos p ON p.id = iv.produto_id
              WHERE v.data_venda >= @ini AND v.data_venda < @fim
              GROUP BY p.id, p.nome
              ORDER BY qtd DESC, total DESC LIMIT @lim", con);
        cmd.Parameters.AddWithValue("@ini", inicio.Date);
        cmd.Parameters.AddWithValue("@fim", fim.Date.AddDays(1));
        cmd.Parameters.AddWithValue("@lim", limite);
        using var r = cmd.ExecuteReader();
        while (r.Read())
            lista.Add(new ProdutoVendido { Produto = r.Str("nome"), QuantidadeVendida = r.Int("qtd"), Total = r.Dec("total") });
        return lista;
    }
}
