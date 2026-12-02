using MySqlConnector;
using PapelariaApp.Data;
using PapelariaApp.Models;

namespace PapelariaApp.DAO;

public class CategoriaDAO
{
    public List<Categoria> Listar(string filtro = "")
    {
        var lista = new List<Categoria>();
        using var con = Conexao.Abrir();
        using var cmd = new MySqlCommand(
            "SELECT id, nome, descricao FROM categorias WHERE nome LIKE @l OR descricao LIKE @l ORDER BY nome", con);
        cmd.Parameters.AddWithValue("@l", "%" + filtro + "%");
        using var r = cmd.ExecuteReader();
        while (r.Read())
            lista.Add(new Categoria { Id = r.Int("id"), Nome = r.Str("nome"), Descricao = r.Str("descricao") });
        return lista;
    }

    public int Inserir(Categoria c)
    {
        using var con = Conexao.Abrir();
        using var cmd = new MySqlCommand("INSERT INTO categorias (nome, descricao) VALUES (@n, @d)", con);
        cmd.Parameters.AddWithValue("@n", c.Nome);
        cmd.Parameters.AddWithValue("@d", (object)c.Descricao ?? DBNull.Value);
        cmd.ExecuteNonQuery();
        return (int)cmd.LastInsertedId;
    }

    public void Atualizar(Categoria c)
    {
        using var con = Conexao.Abrir();
        using var cmd = new MySqlCommand("UPDATE categorias SET nome=@n, descricao=@d WHERE id=@id", con);
        cmd.Parameters.AddWithValue("@n", c.Nome);
        cmd.Parameters.AddWithValue("@d", (object)c.Descricao ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@id", c.Id);
        cmd.ExecuteNonQuery();
    }

    /// <summary>Exclusão física. Se houver produtos na categoria, o MySQL bloqueia (FK RESTRICT, erro 1451).</summary>
    public void Excluir(int id)
    {
        using var con = Conexao.Abrir();
        using var cmd = new MySqlCommand("DELETE FROM categorias WHERE id = @id", con);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }
}
