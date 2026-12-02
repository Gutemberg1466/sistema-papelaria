using MySqlConnector;
using PapelariaApp.Data;
using PapelariaApp.Models;
using PapelariaApp.Util;

namespace PapelariaApp.DAO;

public class UsuarioDAO
{
    /// <summary>Valida login e senha. Retorna o usuário ou null se inválido.</summary>
    public Usuario Autenticar(string login, string senha)
    {
        using var con = Conexao.Abrir();
        using var cmd = new MySqlCommand(
            "SELECT id, nome, login, salt, senha_hash, perfil, ativo FROM usuarios WHERE login = @login AND ativo = 1", con);
        cmd.Parameters.AddWithValue("@login", login);
        using var r = cmd.ExecuteReader();
        if (!r.Read()) return null;

        string hashInformado = Seguranca.Hash(r.Str("salt"), senha);
        if (!string.Equals(hashInformado, r.Str("senha_hash"), StringComparison.OrdinalIgnoreCase)) return null;

        return new Usuario { Id = r.Int("id"), Nome = r.Str("nome"), Login = r.Str("login"), Perfil = r.Str("perfil"), Ativo = true };
    }

    public List<Usuario> Listar(string filtro = "", bool apenasAtivos = true)
    {
        var lista = new List<Usuario>();
        using var con = Conexao.Abrir();
        using var cmd = new MySqlCommand(
            @"SELECT id, nome, login, perfil, ativo FROM usuarios
              WHERE (nome LIKE @l OR login LIKE @l) AND (@a = 0 OR ativo = 1) ORDER BY nome", con);
        cmd.Parameters.AddWithValue("@l", "%" + filtro + "%");
        cmd.Parameters.AddWithValue("@a", apenasAtivos ? 1 : 0);
        using var r = cmd.ExecuteReader();
        while (r.Read())
            lista.Add(new Usuario { Id = r.Int("id"), Nome = r.Str("nome"), Login = r.Str("login"), Perfil = r.Str("perfil"), Ativo = r.Bool("ativo") });
        return lista;
    }

    public int Inserir(Usuario u, string senha)
    {
        string salt = Seguranca.GerarSalt();
        using var con = Conexao.Abrir();
        using var cmd = new MySqlCommand(
            @"INSERT INTO usuarios (nome, login, salt, senha_hash, perfil, ativo)
              VALUES (@nome, @login, @salt, @hash, @perfil, @ativo)", con);
        cmd.Parameters.AddWithValue("@nome", u.Nome);
        cmd.Parameters.AddWithValue("@login", u.Login);
        cmd.Parameters.AddWithValue("@salt", salt);
        cmd.Parameters.AddWithValue("@hash", Seguranca.Hash(salt, senha));
        cmd.Parameters.AddWithValue("@perfil", u.Perfil);
        cmd.Parameters.AddWithValue("@ativo", u.Ativo ? 1 : 0);
        cmd.ExecuteNonQuery();
        return (int)cmd.LastInsertedId;
    }

    /// <summary>Atualiza dados; se novaSenha for vazia, mantém a senha atual.</summary>
    public void Atualizar(Usuario u, string novaSenha)
    {
        using var con = Conexao.Abrir();
        string sql = "UPDATE usuarios SET nome=@nome, login=@login, perfil=@perfil, ativo=@ativo";
        string salt = null;
        if (!string.IsNullOrEmpty(novaSenha))
        {
            salt = Seguranca.GerarSalt();
            sql += ", salt=@salt, senha_hash=@hash";
        }
        sql += " WHERE id=@id";

        using var cmd = new MySqlCommand(sql, con);
        cmd.Parameters.AddWithValue("@nome", u.Nome);
        cmd.Parameters.AddWithValue("@login", u.Login);
        cmd.Parameters.AddWithValue("@perfil", u.Perfil);
        cmd.Parameters.AddWithValue("@ativo", u.Ativo ? 1 : 0);
        cmd.Parameters.AddWithValue("@id", u.Id);
        if (salt != null)
        {
            cmd.Parameters.AddWithValue("@salt", salt);
            cmd.Parameters.AddWithValue("@hash", Seguranca.Hash(salt, novaSenha));
        }
        cmd.ExecuteNonQuery();
    }

    public void Inativar(int id)
    {
        using var con = Conexao.Abrir();
        using var cmd = new MySqlCommand("UPDATE usuarios SET ativo = 0 WHERE id = @id", con);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }
}
