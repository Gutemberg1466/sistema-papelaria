using PapelariaApp.DAO;
using PapelariaApp.Models;
using PapelariaApp.Util;

namespace PapelariaApp.Forms;

public class FrmClientes : FrmCrudBase
{
    private readonly ClienteDAO dao = new();
    private readonly TextBox txtNome = new(), txtCpf = new(), txtEmail = new(), txtTelefone = new(), txtEndereco = new();
    private readonly CheckBox chkAtivo = new() { Text = "Ativo", Checked = true };
    private Cliente atual;

    public FrmClientes() : base("Cadastro de Clientes")
    {
        AddColuna("Id", "Cód.", 50);
        AddColuna("Nome", "Nome", 200, preencher: true);
        AddColuna("Cpf", "CPF", 110);
        AddColuna("Email", "E-mail", 180);
        AddColuna("Telefone", "Telefone", 120);
        AddColuna("Ativo", "Ativo", 50);

        AddCampo("Nome *", txtNome);
        AddCampo("CPF (11 dígitos)", txtCpf);
        AddCampo("E-mail", txtEmail);
        AddCampo("Telefone", txtTelefone);
        AddCampo("Endereço", txtEndereco);
        AddCampo("", chkAtivo);
        txtNome.MaxLength = 120; txtCpf.MaxLength = 14; txtEmail.MaxLength = 120; txtTelefone.MaxLength = 20; txtEndereco.MaxLength = 200;
    }

    protected override bool TemSelecao => atual != null;
    protected override object Consultar(string filtro, bool incluirInativos) => dao.Listar(filtro, !incluirInativos);

    protected override void PreencherCampos(object item)
    {
        atual = (Cliente)item;
        txtNome.Text = atual.Nome; txtCpf.Text = atual.Cpf; txtEmail.Text = atual.Email;
        txtTelefone.Text = atual.Telefone; txtEndereco.Text = atual.Endereco; chkAtivo.Checked = atual.Ativo;
    }

    protected override void LimparCampos()
    {
        atual = null;
        txtNome.Clear(); txtCpf.Clear(); txtEmail.Clear(); txtTelefone.Clear(); txtEndereco.Clear();
        chkAtivo.Checked = true; txtNome.Focus();
    }

    protected override void Salvar()
    {
        Validador.Obrigatorio(txtNome.Text, "Nome");
        Validador.DocumentoOpcional(txtCpf.Text, 11, "CPF");
        Validador.EmailOpcional(txtEmail.Text);

        var c = atual ?? new Cliente();
        c.Nome = txtNome.Text.Trim();
        c.Cpf = Validador.NuloSeVazio(Validador.SomenteDigitos(txtCpf.Text));
        c.Email = Validador.NuloSeVazio(txtEmail.Text);
        c.Telefone = Validador.NuloSeVazio(txtTelefone.Text);
        c.Endereco = Validador.NuloSeVazio(txtEndereco.Text);
        c.Ativo = chkAtivo.Checked;

        if (atual == null) dao.Inserir(c); else dao.Atualizar(c);
        MessageBox.Show("Cliente salvo com sucesso.", "Clientes", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    protected override string DescricaoExclusao => "Inativar este cliente? O histórico de vendas será preservado.";
    protected override void Remover() => dao.Inativar(atual.Id);
}
