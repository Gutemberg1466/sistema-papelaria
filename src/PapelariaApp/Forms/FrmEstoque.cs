using PapelariaApp.DAO;
using PapelariaApp.Models;
using PapelariaApp.Util;

namespace PapelariaApp.Forms;

/// <summary>Controle de estoque: consulta, filtros, produtos com estoque baixo e entrada/saída manual.</summary>
public class FrmEstoque : Form
{
    private readonly ProdutoDAO produtoDao = new();
    private readonly CategoriaDAO categoriaDao = new();
    private readonly EstoqueDAO estoqueDao = new();

    private readonly TextBox txtBusca = new() { Width = 220 };
    private readonly ComboBox cmbCategoria = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 180 };
    private readonly CheckBox chkBaixo = new() { Text = "Somente estoque baixo", AutoSize = true };
    private readonly Button btnBuscar = new() { Text = "Buscar", Width = 80 };
    private readonly DataGridView gridProdutos = new(), gridMov = new();
    private readonly Label lblProduto = new() { AutoSize = true, Font = new Font("Segoe UI", 10f, FontStyle.Bold), Text = "Selecione um produto na grade" };
    private readonly NumericUpDown nudQtd = new() { Minimum = 1, Maximum = 1000000, Value = 1, Width = 90 };
    private readonly TextBox txtMotivo = new() { Width = 260 };
    private readonly Button btnEntrada = new() { Text = "Registrar ENTRADA", Width = 150 };
    private readonly Button btnSaida = new() { Text = "Registrar SAÍDA", Width = 150 };
    private Produto selecionado;
    private bool preparando;

    public FrmEstoque()
    {
        Text = "Controle de Estoque";
        Size = new Size(1020, 700);
        StartPosition = FormStartPosition.CenterParent;
        Font = new Font("Segoe UI", 9.5f);

        var barra = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 44, Padding = new Padding(8, 8, 8, 0) };
        barra.Controls.Add(new Label { Text = "Pesquisar:", AutoSize = true, Margin = new Padding(0, 6, 4, 0) });
        barra.Controls.Add(txtBusca);
        barra.Controls.Add(new Label { Text = "Categoria:", AutoSize = true, Margin = new Padding(12, 6, 4, 0) });
        barra.Controls.Add(cmbCategoria);
        barra.Controls.Add(chkBaixo);
        barra.Controls.Add(btnBuscar);

        Configurar(gridProdutos);
        Coluna(gridProdutos, "Codigo", "Código", 80);
        Coluna(gridProdutos, "Nome", "Produto", 0, true);
        Coluna(gridProdutos, "CategoriaNome", "Categoria", 130);
        Coluna(gridProdutos, "Quantidade", "Saldo", 70);
        Coluna(gridProdutos, "EstoqueMinimo", "Mínimo", 70);

        Configurar(gridMov);
        Coluna(gridMov, "Data", "Data", 130, false, "dd/MM/yyyy HH:mm");
        Coluna(gridMov, "Tipo", "Tipo", 80);
        Coluna(gridMov, "Quantidade", "Qtd.", 60);
        Coluna(gridMov, "Motivo", "Motivo", 0, true);
        Coluna(gridMov, "Usuario", "Usuário", 130);
        gridMov.Height = 170;
        gridMov.Dock = DockStyle.Bottom;

        var painelMov = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 84, Padding = new Padding(8), WrapContents = true };
        painelMov.Controls.Add(lblProduto);
        painelMov.SetFlowBreak(lblProduto, true);
        painelMov.Controls.Add(new Label { Text = "Quantidade:", AutoSize = true, Margin = new Padding(0, 6, 4, 0) });
        painelMov.Controls.Add(nudQtd);
        painelMov.Controls.Add(new Label { Text = "Motivo:", AutoSize = true, Margin = new Padding(12, 6, 4, 0) });
        painelMov.Controls.Add(txtMotivo);
        painelMov.Controls.Add(btnEntrada);
        painelMov.Controls.Add(btnSaida);

        // Vendedor apenas consulta; movimentação manual é de Admin/Estoquista
        btnEntrada.Enabled = btnSaida.Enabled = Sessao.PodeGerirEstoque;

        Controls.Add(gridProdutos);
        Controls.Add(painelMov);
        Controls.Add(gridMov);
        Controls.Add(barra);
        gridProdutos.BringToFront();

        btnBuscar.Click += (_, _) => Seguro(CarregarProdutos);
        txtBusca.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; Seguro(CarregarProdutos); } };
        chkBaixo.CheckedChanged += (_, _) => { if (!preparando) Seguro(CarregarProdutos); };
        cmbCategoria.SelectedIndexChanged += (_, _) => { if (!preparando) Seguro(CarregarProdutos); };
        gridProdutos.SelectionChanged += (_, _) => Seguro(AoSelecionar);
        gridProdutos.CellFormatting += (_, e) =>
        {
            if (e.RowIndex >= 0 && gridProdutos.Rows[e.RowIndex].DataBoundItem is Produto p && p.EstoqueBaixo)
                gridProdutos.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(255, 228, 220);
        };
        btnEntrada.Click += (_, _) => Seguro(() => Movimentar("ENTRADA"));
        btnSaida.Click += (_, _) => Seguro(() => Movimentar("SAIDA"));
        Load += (_, _) => Seguro(() => { CarregarCategorias(); CarregarProdutos(); });
    }

    private static void Configurar(DataGridView g)
    {
        g.Dock = DockStyle.Fill; g.ReadOnly = true; g.AllowUserToAddRows = false; g.AutoGenerateColumns = false;
        g.RowHeadersVisible = false; g.BackgroundColor = SystemColors.Window; g.MultiSelect = false;
        g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
    }

    private static void Coluna(DataGridView g, string prop, string titulo, int largura, bool preencher = false, string formato = null)
    {
        var c = new DataGridViewTextBoxColumn { DataPropertyName = prop, HeaderText = titulo };
        if (preencher) c.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill; else c.Width = largura;
        if (formato != null) c.DefaultCellStyle.Format = formato;
        g.Columns.Add(c);
    }

    private void CarregarCategorias()
    {
        preparando = true;
        var lista = new List<Categoria> { new() { Id = 0, Nome = "(Todas)" } };
        lista.AddRange(categoriaDao.Listar());
        cmbCategoria.DataSource = lista;
        cmbCategoria.DisplayMember = "Nome"; cmbCategoria.ValueMember = "Id";
        preparando = false;
    }

    private void CarregarProdutos()
    {
        int? cat = cmbCategoria.SelectedValue is int id && id > 0 ? id : null;
        int? idAnterior = selecionado?.Id;
        gridProdutos.DataSource = produtoDao.Listar(txtBusca.Text.Trim(), cat, true, chkBaixo.Checked);

        // mantém o produto selecionado após recarregar
        foreach (DataGridViewRow row in gridProdutos.Rows)
            if (row.DataBoundItem is Produto p && p.Id == idAnterior) { row.Selected = true; gridProdutos.CurrentCell = row.Cells[1]; break; }
    }

    private void AoSelecionar()
    {
        selecionado = gridProdutos.CurrentRow?.DataBoundItem as Produto;
        if (selecionado == null) { lblProduto.Text = "Selecione um produto na grade"; gridMov.DataSource = null; return; }
        lblProduto.Text = $"{selecionado.Codigo} - {selecionado.Nome}   |   saldo atual: {selecionado.Quantidade}   |   mínimo: {selecionado.EstoqueMinimo}";
        gridMov.DataSource = estoqueDao.ListarMovimentacoes(selecionado.Id);
    }

    private void Movimentar(string tipo)
    {
        if (selecionado == null) throw new RegraNegocioException("Selecione um produto na grade.");
        if (tipo == "SAIDA" && string.IsNullOrWhiteSpace(txtMotivo.Text))
            throw new RegraNegocioException("Informe o motivo da saída (ex.: perda, avaria, uso interno).");

        estoqueDao.Movimentar(selecionado.Id, Sessao.Atual.Id, tipo, (int)nudQtd.Value, txtMotivo.Text);
        txtMotivo.Clear(); nudQtd.Value = 1;
        CarregarProdutos();
        AoSelecionar();
    }

    private void Seguro(Action a)
    {
        try { a(); }
        catch (RegraNegocioException ex) { MessageBox.Show(ex.Message, "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        catch (Exception ex) { MessageBox.Show("Erro: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }
}
