using MySqlConnector;
using PapelariaApp.Data;
using PapelariaApp.Models;

namespace PapelariaApp.DAO;

public class ClienteDAO
{
    public List<Cliente> Listar(string filtro = "", bool apenasAtivos = true)
    {
        var lista = new List<Cliente>();
        using var con = Conexao.Abrir();
        using var cmd = new MySqlCommand(
            @"SELECT id, nome, cpf, email, telefone, endereco, ativo FROM clientes
              WHERE (nome LIKE @l OR cpf LIKE @l OR email LIKE @l OR telefone LIKE @l)
                AND (@a = 0 OR ativo = 1) ORDER BY nome", con);
        cmd.Parameters.AddWithValue("@l", "%" + filtro + "%");
        cmd.Parameters.AddWithValue("@a", apenasAtivos ? 1 : 0);
        using var r = cmd.ExecuteReader();
        while (r.Read())
            lista.Add(new Cliente
            {
                Id = r.Int("id"), Nome = r.Str("nome"), Cpf = r.Str("cpf"), Email = r.Str("email"),
                Telefone = r.Str("telefone"), Endereco = r.Str("endereco"), Ativo = r.Bool("ativo")
            });
        return lista;
    }

    public int Inserir(Cliente c)
    {
        using var con = Conexao.Abrir();
        using var cmd = new MySqlCommand(
            @"INSERT INTO clientes (nome, cpf, email, telefone, endereco, ativo)
              VALUES (@nome, @cpf, @email, @tel, @end, @ativo)", con);
        Preencher(cmd, c);
        cmd.ExecuteNonQuery();
        return (int)cmd.LastInsertedId;
    }

    public void Atualizar(Cliente c)
    {
        using var con = Conexao.Abrir();
        using var cmd = new MySqlCommand(
            @"UPDATE clientes SET nome=@nome, cpf=@cpf, email=@email, telefone=@tel, endereco=@end, ativo=@ativo
              WHERE id=@id", con);
        Preencher(cmd, c);
        cmd.Parameters.AddWithValue("@id", c.Id);
        cmd.ExecuteNonQuery();
    }

    /// <summary>Exclusão lógica: preserva o histórico de vendas do cliente.</summary>
    public void Inativar(int id)
    {
        using var con = Conexao.Abrir();
        using var cmd = new MySqlCommand("UPDATE clientes SET ativo = 0 WHERE id = @id", con);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    private static void Preencher(MySqlCommand cmd, Cliente c)
    {
        cmd.Parameters.AddWithValue("@nome", c.Nome);
        cmd.Parameters.AddWithValue("@cpf", (object)c.Cpf ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@email", (object)c.Email ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@tel", (object)c.Telefone ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@end", (object)c.Endereco ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@ativo", c.Ativo ? 1 : 0);
    }
}
