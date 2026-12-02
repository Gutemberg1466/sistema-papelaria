using PapelariaApp.DAO;
using PapelariaApp.Models;
using PapelariaApp.Util;

namespace PapelariaApp.Forms;

public class FrmFornecedores : FrmCrudBase
{
    private readonly FornecedorDAO dao = new();
    private readonly TextBox txtRazao = new(), txtCnpj = new(), txtEmail = new(), txtTelefone = new(), txtEndereco = new();
    private readonly CheckBox chkAtivo = new() { Text = "Ativo", Checked = true };
    private Fornecedor atual;

    public FrmFornecedores() : base("Cadastro de Fornecedores")
    {
        AddColuna("Id", "Cód.", 50);
        AddColuna("RazaoSocial", "Razão social", 220, preencher: true);
        AddColuna("Cnpj", "CNPJ", 130);
        AddColuna("Email", "E-mail", 190);
        AddColuna("Telefone", "Telefone", 120);
        AddColuna("Ativo", "Ativo", 50);

        AddCampo("Razão social *", txtRazao);
        AddCampo("CNPJ (14 dígitos)", txtCnpj);
        AddCampo("E-mail", txtEmail);
        AddCampo("Telefone", txtTelefone);
        AddCampo("Endereço", txtEndereco);
        AddCampo("", chkAtivo);
        txtRazao.MaxLength = 120; txtCnpj.MaxLength = 18; txtEmail.MaxLength = 120; txtTelefone.MaxLength = 20; txtEndereco.MaxLength = 200;
    }

    protected override bool TemSelecao => atual != null;
    protected override object Consultar(string filtro, bool incluirInativos) => dao.Listar(filtro, !incluirInativos);

    protected override void PreencherCampos(object item)
    {
        atual = (Fornecedor)item;
        txtRazao.Text = atual.RazaoSocial; txtCnpj.Text = atual.Cnpj; txtEmail.Text = atual.Email;
        txtTelefone.Text = atual.Telefone; txtEndereco.Text = atual.Endereco; chkAtivo.Checked = atual.Ativo;
    }

    protected override void LimparCampos()
    {
        atual = null;
        txtRazao.Clear(); txtCnpj.Clear(); txtEmail.Clear(); txtTelefone.Clear(); txtEndereco.Clear();
        chkAtivo.Checked = true; txtRazao.Focus();
    }

    protected override void Salvar()
    {
        Validador.Obrigatorio(txtRazao.Text, "Razão social");
        Validador.DocumentoOpcional(txtCnpj.Text, 14, "CNPJ");
        Validador.EmailOpcional(txtEmail.Text);

        var f = atual ?? new Fornecedor();
        f.RazaoSocial = txtRazao.Text.Trim();
        f.Cnpj = Validador.NuloSeVazio(Validador.SomenteDigitos(txtCnpj.Text));
        f.Email = Validador.NuloSeVazio(txtEmail.Text);
        f.Telefone = Validador.NuloSeVazio(txtTelefone.Text);
        f.Endereco = Validador.NuloSeVazio(txtEndereco.Text);
        f.Ativo = chkAtivo.Checked;

        if (atual == null) dao.Inserir(f); else dao.Atualizar(f);
        MessageBox.Show("Fornecedor salvo com sucesso.", "Fornecedores", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    protected override string DescricaoExclusao => "Inativar este fornecedor?";
    protected override void Remover() => dao.Inativar(atual.Id);
}
