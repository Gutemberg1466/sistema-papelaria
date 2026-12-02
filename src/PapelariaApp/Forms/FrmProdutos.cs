using PapelariaApp.DAO;
using PapelariaApp.Models;
using PapelariaApp.Util;

namespace PapelariaApp.Forms;

public class FrmProdutos : FrmCrudBase
{
    private readonly ProdutoDAO dao = new();
    private readonly CategoriaDAO categoriaDao = new();
    private readonly TextBox txtCodigo = new(), txtNome = new(), txtDescricao = new(), txtCusto = new(), txtVenda = new();
    private readonly NumericUpDown nudMinimo = new() { Maximum = 100000, Value = 5 };
    private readonly NumericUpDown nudQtdInicial = new() { Maximum = 1000000 };
    private readonly ComboBox cmbCategoria = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox cmbFiltroCategoria = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 180 };
    private readonly CheckBox chkAtivo = new() { Text = "Ativo", Checked = true };
    private Produto atual;
    private bool preparando;

    public FrmProdutos() : base("Cadastro de Produtos")
    {
        AddColuna("Codigo", "Código", 80);
        AddColuna("Nome", "Produto", 220, preencher: true);
        AddColuna("CategoriaNome", "Categoria", 130);
        AddColuna("PrecoCusto", "Custo", 80, formato: "N2");
        AddColuna("PrecoVenda", "Venda", 80, formato: "N2");
        AddColuna("Quantidade", "Estoque", 70);
        AddColuna("EstoqueMinimo", "Mínimo", 65);
        AddColuna("Ativo", "Ativo", 50);

        // filtro por categoria na barra de busca
        barraBusca.Controls.Add(new Label { Text = "Categoria:", AutoSize = true, Margin = new Padding(12, 6, 4, 0) });
        barraBusca.Controls.Add(cmbFiltroCategoria);

        AddCampo("Código *", txtCodigo);
        AddCampo("Nome *", txtNome);
        AddCampo("Categoria *", cmbCategoria);
        AddCampo("Descrição", txtDescricao);
        AddCampo("Preço de custo", txtCusto);
        AddCampo("Preço de venda *", txtVenda);
        AddCampo("Estoque mínimo", nudMinimo);
        AddCampo("Qtd. inicial (só novo)", nudQtdInicial);
        AddCampo("", chkAtivo);
        txtCodigo.MaxLength = 30; txtNome.MaxLength = 120; txtDescricao.MaxLength = 250;

        Load += (_, _) => Executar(CarregarCategorias);
        cmbFiltroCategoria.SelectedIndexChanged += (_, _) => { if (!preparando) Executar(() => { AtualizarGrade(); NovoRegistro(); }); };
    }

    private void CarregarCategorias()
    {
        preparando = true;
        var cats = categoriaDao.Listar();
        cmbCategoria.DataSource = cats.ToList();
        cmbCategoria.DisplayMember = "Nome"; cmbCategoria.ValueMember = "Id";

        var filtro = new List<Categoria> { new() { Id = 0, Nome = "(Todas)" } };
        filtro.AddRange(cats);
        cmbFiltroCategoria.DataSource = filtro;
        cmbFiltroCategoria.DisplayMember = "Nome"; cmbFiltroCategoria.ValueMember = "Id";
        preparando = false;
    }

    protected override bool TemSelecao => atual != null;

    protected override object Consultar(string filtro, bool incluirInativos)
    {
        int? cat = cmbFiltroCategoria.SelectedValue is int id && id > 0 ? id : null;
        return dao.Listar(filtro, cat, !incluirInativos);
    }

    protected override void PreencherCampos(object item)
    {
        atual = (Produto)item;
        txtCodigo.Text = atual.Codigo; txtNome.Text = atual.Nome; txtDescricao.Text = atual.Descricao;
        cmbCategoria.SelectedValue = atual.CategoriaId;
        txtCusto.Text = atual.PrecoCusto.ToString("N2"); txtVenda.Text = atual.PrecoVenda.ToString("N2");
        nudMinimo.Value = atual.EstoqueMinimo; nudQtdInicial.Value = 0; nudQtdInicial.Enabled = false;
        chkAtivo.Checked = atual.Ativo;
    }

    protected override void LimparCampos()
    {
        atual = null;
        txtCodigo.Clear(); txtNome.Clear(); txtDescricao.Clear(); txtCusto.Text = "0,00"; txtVenda.Clear();
        nudMinimo.Value = 5; nudQtdInicial.Value = 0; nudQtdInicial.Enabled = true; chkAtivo.Checked = true;
        if (cmbCategoria.Items.Count > 0) cmbCategoria.SelectedIndex = 0;
        txtCodigo.Focus();
    }

    protected override void Salvar()
    {
        Validador.Obrigatorio(txtCodigo.Text, "Código");
        Validador.Obrigatorio(txtNome.Text, "Nome");
        if (cmbCategoria.SelectedValue == null) throw new RegraNegocioException("Cadastre e selecione uma categoria.");
        decimal custo = Validador.Decimal(string.IsNullOrWhiteSpace(txtCusto.Text) ? "0" : txtCusto.Text, "Preço de custo");
        decimal venda = Validador.Decimal(txtVenda.Text, "Preço de venda");
        if (venda <= 0) throw new RegraNegocioException("O preço de venda deve ser maior que zero.");

        var p = atual ?? new Produto();
        p.Codigo = txtCodigo.Text.Trim().ToUpperInvariant();
        p.Nome = txtNome.Text.Trim();
        p.Descricao = Validador.NuloSeVazio(txtDescricao.Text);
        p.CategoriaId = (int)cmbCategoria.SelectedValue;
        p.PrecoCusto = custo; p.PrecoVenda = venda;
        p.EstoqueMinimo = (int)nudMinimo.Value;
        p.Ativo = chkAtivo.Checked;

        if (atual == null)
        {
            p.Quantidade = (int)nudQtdInicial.Value;
            dao.Inserir(p, Sessao.Atual.Id);
        }
        else dao.Atualizar(p);
        MessageBox.Show("Produto salvo com sucesso.", "Produtos", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    protected override string DescricaoExclusao => "Inativar este produto? O histórico de vendas será preservado.";
    protected override void Remover() => dao.Inativar(atual.Id);
}
