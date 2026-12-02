using MySqlConnector;
using PapelariaApp.Data;
using PapelariaApp.Models;

namespace PapelariaApp.DAO;

public class FornecedorDAO
{
    public List<Fornecedor> Listar(string filtro = "", bool apenasAtivos = true)
    {
        var lista = new List<Fornecedor>();
        using var con = Conexao.Abrir();
        using var cmd = new MySqlCommand(
            @"SELECT id, razao_social, cnpj, email, telefone, endereco, ativo FROM fornecedores
              WHERE (razao_social LIKE @l OR cnpj LIKE @l OR email LIKE @l) AND (@a = 0 OR ativo = 1)
              ORDER BY razao_social", con);
        cmd.Parameters.AddWithValue("@l", "%" + filtro + "%");
        cmd.Parameters.AddWithValue("@a", apenasAtivos ? 1 : 0);
        using var r = cmd.ExecuteReader();
        while (r.Read())
            lista.Add(new Fornecedor
            {
                Id = r.Int("id"), RazaoSocial = r.Str("razao_social"), Cnpj = r.Str("cnpj"), Email = r.Str("email"),
                Telefone = r.Str("telefone"), Endereco = r.Str("endereco"), Ativo = r.Bool("ativo")
            });
        return lista;
    }

    public int Inserir(Fornecedor f)
    {
        using var con = Conexao.Abrir();
        using var cmd = new MySqlCommand(
            @"INSERT INTO fornecedores (razao_social, cnpj, email, telefone, endereco, ativo)
              VALUES (@rs, @cnpj, @email, @tel, @end, @ativo)", con);
        Preencher(cmd, f);
        cmd.ExecuteNonQuery();
        return (int)cmd.LastInsertedId;
    }

    public void Atualizar(Fornecedor f)
    {
        using var con = Conexao.Abrir();
        using var cmd = new MySqlCommand(
            @"UPDATE fornecedores SET razao_social=@rs, cnpj=@cnpj, email=@email, telefone=@tel, endereco=@end, ativo=@ativo
              WHERE id=@id", con);
        Preencher(cmd, f);
        cmd.Parameters.AddWithValue("@id", f.Id);
        cmd.ExecuteNonQuery();
    }

    public void Inativar(int id)
    {
        using var con = Conexao.Abrir();
        using var cmd = new MySqlCommand("UPDATE fornecedores SET ativo = 0 WHERE id = @id", con);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    private static void Preencher(MySqlCommand cmd, Fornecedor f)
    {
        cmd.Parameters.AddWithValue("@rs", f.RazaoSocial);
        cmd.Parameters.AddWithValue("@cnpj", (object)f.Cnpj ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@email", (object)f.Email ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@tel", (object)f.Telefone ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@end", (object)f.Endereco ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@ativo", f.Ativo ? 1 : 0);
    }
}
