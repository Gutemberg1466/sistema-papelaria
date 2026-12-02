using MySqlConnector;
using PapelariaApp.Data;
using PapelariaApp.Models;
using PapelariaApp.Util;

namespace PapelariaApp.DAO;

public class ProdutoDAO
{
    private const string SelectBase = @"
        SELECT p.id, p.codigo, p.nome, p.descricao, p.categoria_id, c.nome AS categoria,
               p.preco_custo, p.preco_venda, p.ativo,
               COALESCE(e.quantidade, 0) AS quantidade, COALESCE(e.estoque_minimo, 0) AS estoque_minimo
        FROM produtos p
        JOIN categorias c ON c.id = p.categoria_id
        LEFT JOIN estoque e ON e.produto_id = p.id";

    public List<Produto> Listar(string filtro = "", int? categoriaId = null, bool apenasAtivos = true, bool apenasEstoqueBaixo = false)
    {
        var lista = new List<Produto>();
        using var con = Conexao.Abrir();
        using var cmd = new MySqlCommand(SelectBase + @"
            WHERE (p.nome LIKE @l OR p.codigo LIKE @l OR p.descricao LIKE @l)
              AND (@cat IS NULL OR p.categoria_id = @cat)
              AND (@a = 0 OR p.ativo = 1)
              AND (@baixo = 0 OR COALESCE(e.quantidade,0) <= COALESCE(e.estoque_minimo,0))
            ORDER BY p.nome", con);
        cmd.Parameters.AddWithValue("@l", "%" + filtro + "%");
        cmd.Parameters.AddWithValue("@cat", (object)categoriaId ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@a", apenasAtivos ? 1 : 0);
        cmd.Parameters.AddWithValue("@baixo", apenasEstoqueBaixo ? 1 : 0);
        using var r = cmd.ExecuteReader();
        while (r.Read()) lista.Add(Mapear(r));
        return lista;
    }

    private static Produto Mapear(System.Data.Common.DbDataReader r) => new()
    {
        Id = r.Int("id"), Codigo = r.Str("codigo"), Nome = r.Str("nome"), Descricao = r.Str("descricao"),
        CategoriaId = r.Int("categoria_id"), CategoriaNome = r.Str("categoria"),
        PrecoCusto = r.Dec("preco_custo"), PrecoVenda = r.Dec("preco_venda"), Ativo = r.Bool("ativo"),
        Quantidade = r.Int("quantidade"), EstoqueMinimo = r.Int("estoque_minimo")
    };

    /// <summary>Insere o produto e cria seu saldo de estoque na mesma transação.</summary>
    public int Inserir(Produto p, int usuarioId)
    {
        using var con = Conexao.Abrir();
        using var tx = con.BeginTransaction();
        try
        {
            using var cmd = new MySqlCommand(
                @"INSERT INTO produtos (codigo, nome, descricao, categoria_id, preco_custo, preco_venda, ativo)
                  VALUES (@cod, @nome, @desc, @cat, @custo, @venda, @ativo)", con, tx);
            Preencher(cmd, p);
            cmd.ExecuteNonQuery();
            int id = (int)cmd.LastInsertedId;

            using var est = new MySqlCommand(
                "INSERT INTO estoque (produto_id, quantidade, estoque_minimo) VALUES (@id, @q, @min)", con, tx);
            est.Parameters.AddWithValue("@id", id);
            est.Parameters.AddWithValue("@q", p.Quantidade);
            est.Parameters.AddWithValue("@min", p.EstoqueMinimo);
            est.ExecuteNonQuery();

            if (p.Quantidade > 0)
            {
                using var mov = new MySqlCommand(
                    @"INSERT INTO movimentacoes_estoque (produto_id, usuario_id, tipo, quantidade, motivo)
                      VALUES (@id, @u, 'ENTRADA', @q, 'Estoque inicial')", con, tx);
                mov.Parameters.AddWithValue("@id", id);
                mov.Parameters.AddWithValue("@u", usuarioId);
                mov.Parameters.AddWithValue("@q", p.Quantidade);
                mov.ExecuteNonQuery();
            }

            tx.Commit();
            return id;
        }
        catch { tx.Rollback(); throw; }
    }

    /// <summary>Atualiza dados cadastrais e o estoque mínimo (o saldo só muda por movimentação).</summary>
    public void Atualizar(Produto p)
    {
        using var con = Conexao.Abrir();
        using var tx = con.BeginTransaction();
        try
        {
            using var cmd = new MySqlCommand(
                @"UPDATE produtos SET codigo=@cod, nome=@nome, descricao=@desc, categoria_id=@cat,
                         preco_custo=@custo, preco_venda=@venda, ativo=@ativo WHERE id=@id", con, tx);
            Preencher(cmd, p);
            cmd.Parameters.AddWithValue("@id", p.Id);
            cmd.ExecuteNonQuery();

            using var est = new MySqlCommand("UPDATE estoque SET estoque_minimo=@min WHERE produto_id=@id", con, tx);
            est.Parameters.AddWithValue("@min", p.EstoqueMinimo);
            est.Parameters.AddWithValue("@id", p.Id);
            est.ExecuteNonQuery();

            tx.Commit();
        }
        catch { tx.Rollback(); throw; }
    }

    public void Inativar(int id)
    {
        using var con = Conexao.Abrir();
        using var cmd = new MySqlCommand("UPDATE produtos SET ativo = 0 WHERE id = @id", con);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    /// <summary>Maior percentual de desconto entre as promoções ativas e vigentes do produto (0 se não houver).</summary>
    public decimal PercentualPromocao(int produtoId)
    {
        using var con = Conexao.Abrir();
        using var cmd = new MySqlCommand(
            @"SELECT COALESCE(MAX(pr.percentual_desconto), 0)
              FROM promocoes pr
              JOIN promocao_produto pp ON pp.promocao_id = pr.id
              WHERE pp.produto_id = @id AND pr.ativa = 1 AND CURDATE() BETWEEN pr.data_inicio AND pr.data_fim", con);
        cmd.Parameters.AddWithValue("@id", produtoId);
        return Convert.ToDecimal(cmd.ExecuteScalar());
    }

    private static void Preencher(MySqlCommand cmd, Produto p)
    {
        cmd.Parameters.AddWithValue("@cod", p.Codigo);
        cmd.Parameters.AddWithValue("@nome", p.Nome);
        cmd.Parameters.AddWithValue("@desc", (object)p.Descricao ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@cat", p.CategoriaId);
        cmd.Parameters.AddWithValue("@custo", p.PrecoCusto);
        cmd.Parameters.AddWithValue("@venda", p.PrecoVenda);
        cmd.Parameters.AddWithValue("@ativo", p.Ativo ? 1 : 0);
    }
}
