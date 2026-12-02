using PapelariaApp.DAO;
using PapelariaApp.Models;
using PapelariaApp.Util;

namespace PapelariaApp.Forms;

public class FrmCategorias : FrmCrudBase
{
    private readonly CategoriaDAO dao = new();
    private readonly TextBox txtNome = new(), txtDescricao = new();
    private Categoria atual;

    public FrmCategorias() : base("Cadastro de Categorias")
    {
        chkInativos.Visible = false;
        AddColuna("Id", "Cód.", 60);
        AddColuna("Nome", "Nome", 220);
        AddColuna("Descricao", "Descrição", 300, preencher: true);

        AddCampo("Nome *", txtNome);
        AddCampo("Descrição", txtDescricao);
        txtNome.MaxLength = 60; txtDescricao.MaxLength = 200;
    }

    protected override bool TemSelecao => atual != null;
    protected override object Consultar(string filtro, bool incluirInativos) => dao.Listar(filtro);

    protected override void PreencherCampos(object item)
    {
        atual = (Categoria)item;
        txtNome.Text = atual.Nome; txtDescricao.Text = atual.Descricao;
    }

    protected override void LimparCampos()
    {
        atual = null; txtNome.Clear(); txtDescricao.Clear(); txtNome.Focus();
    }

    protected override void Salvar()
    {
        Validador.Obrigatorio(txtNome.Text, "Nome");
        var c = atual ?? new Categoria();
        c.Nome = txtNome.Text.Trim();
        c.Descricao = Validador.NuloSeVazio(txtDescricao.Text);
        if (atual == null) dao.Inserir(c); else dao.Atualizar(c);
        MessageBox.Show("Categoria salva com sucesso.", "Categorias", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    protected override string DescricaoExclusao => "Excluir esta categoria? (só é possível se não houver produtos nela)";
    protected override void Remover() => dao.Excluir(atual.Id);
}
