using PapelariaApp.DAO;
using PapelariaApp.Models;
using PapelariaApp.Util;

namespace PapelariaApp.Forms;

public class FrmUsuarios : FrmCrudBase
{
    private readonly UsuarioDAO dao = new();
    private readonly TextBox txtNome = new(), txtLogin = new(), txtSenha = new() { UseSystemPasswordChar = true };
    private readonly ComboBox cmbPerfil = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly CheckBox chkAtivo = new() { Text = "Ativo", Checked = true };
    private Usuario atual;

    public FrmUsuarios() : base("Cadastro de Usuários")
    {
        AddColuna("Id", "Cód.", 50);
        AddColuna("Nome", "Nome", 220, preencher: true);
        AddColuna("Login", "Login", 130);
        AddColuna("Perfil", "Perfil", 120);
        AddColuna("Ativo", "Ativo", 50);

        cmbPerfil.Items.AddRange(new object[] { "ADMIN", "VENDEDOR", "ESTOQUISTA" });
        AddCampo("Nome *", txtNome);
        AddCampo("Login *", txtLogin);
        AddCampo("Senha (vazio = manter)", txtSenha);
        AddCampo("Perfil *", cmbPerfil);
        AddCampo("", chkAtivo);
        txtNome.MaxLength = 100; txtLogin.MaxLength = 40;
    }

    protected override bool TemSelecao => atual != null;
    protected override object Consultar(string filtro, bool incluirInativos) => dao.Listar(filtro, !incluirInativos);

    protected override void PreencherCampos(object item)
    {
        atual = (Usuario)item;
        txtNome.Text = atual.Nome; txtLogin.Text = atual.Login; txtSenha.Clear();
        cmbPerfil.SelectedItem = atual.Perfil; chkAtivo.Checked = atual.Ativo;
    }

    protected override void LimparCampos()
    {
        atual = null;
        txtNome.Clear(); txtLogin.Clear(); txtSenha.Clear(); cmbPerfil.SelectedItem = "VENDEDOR"; chkAtivo.Checked = true;
        txtNome.Focus();
    }

    protected override void Salvar()
    {
        Validador.Obrigatorio(txtNome.Text, "Nome");
        Validador.Obrigatorio(txtLogin.Text, "Login");
        if (cmbPerfil.SelectedItem == null) throw new RegraNegocioException("Selecione o perfil.");
        if (atual == null && string.IsNullOrEmpty(txtSenha.Text)) throw new RegraNegocioException("Informe a senha do novo usuário.");
        if (!string.IsNullOrEmpty(txtSenha.Text) && txtSenha.Text.Length < 6)
            throw new RegraNegocioException("A senha deve ter pelo menos 6 caracteres.");

        var u = atual ?? new Usuario();
        u.Nome = txtNome.Text.Trim();
        u.Login = txtLogin.Text.Trim();
        u.Perfil = (string)cmbPerfil.SelectedItem;
        u.Ativo = chkAtivo.Checked;

        // não permite que o admin logado se desative / rebaixe sozinho
        if (atual != null && atual.Id == Sessao.Atual.Id && (!u.Ativo || u.Perfil != "ADMIN"))
            throw new RegraNegocioException("Você não pode desativar nem rebaixar o seu próprio usuário.");

        if (atual == null) dao.Inserir(u, txtSenha.Text); else dao.Atualizar(u, txtSenha.Text);
        MessageBox.Show("Usuário salvo com sucesso.", "Usuários", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    protected override string DescricaoExclusao => "Inativar este usuário?";
    protected override void Remover()
    {
        if (atual.Id == Sessao.Atual.Id) throw new RegraNegocioException("Você não pode inativar o seu próprio usuário.");
        dao.Inativar(atual.Id);
    }
}
