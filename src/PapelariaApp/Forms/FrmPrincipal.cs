using PapelariaApp.DAO;
using PapelariaApp.Util;

namespace PapelariaApp.Forms;

/// <summary>Tela principal: menu de navegação (conforme perfil) + dashboard com indicadores.</summary>
public class FrmPrincipal : Form
{
    public bool TrocarUsuario { get; private set; }

    private readonly Label lblVendasHoje = new(), lblFatHoje = new(), lblFatMes = new(), lblBaixo = new(), lblClientes = new();
    private readonly DataGridView gridTop = new(), gridBaixo = new();
    private readonly DashboardDAO dashboardDao = new();
    private readonly VendaDAO vendaDao = new();
    private readonly ProdutoDAO produtoDao = new();

    public FrmPrincipal()
    {
        Text = "Sistema de Papelaria";
        WindowState = FormWindowState.Maximized;
        MinimumSize = new Size(900, 600);
        Font = new Font("Segoe UI", 9.5f);
        BackColor = Color.FromArgb(240, 243, 247);

        MontarMenu();
        MontarDashboard();

        Activated += (_, _) => AtualizarDashboard();
    }

    private void MontarMenu()
    {
        var menu = new MenuStrip();

        var mCad = new ToolStripMenuItem("Cadastros");
        mCad.DropDownItems.Add(Item("Clientes", () => Abrir(new FrmClientes()), Sessao.PodeVender));
        mCad.DropDownItems.Add(Item("Produtos", () => Abrir(new FrmProdutos()), Sessao.PodeGerirEstoque));
        mCad.DropDownItems.Add(Item("Categorias", () => Abrir(new FrmCategorias()), Sessao.PodeGerirEstoque));
        mCad.DropDownItems.Add(Item("Fornecedores", () => Abrir(new FrmFornecedores()), Sessao.PodeGerirEstoque));
        mCad.DropDownItems.Add(new ToolStripSeparator());
        mCad.DropDownItems.Add(Item("Usuários", () => Abrir(new FrmUsuarios()), Sessao.EhAdmin));

        var mEst = new ToolStripMenuItem("Estoque");
        mEst.DropDownItems.Add(Item("Controle de estoque", () => Abrir(new FrmEstoque()), Sessao.PodeGerirEstoque || Sessao.PodeVender));

        var mVen = new ToolStripMenuItem("Vendas");
        mVen.DropDownItems.Add(Item("Nova venda", () => Abrir(new FrmVenda()), Sessao.PodeVender));
        mVen.DropDownItems.Add(Item("Histórico e relatório", () => Abrir(new FrmHistoricoVendas()), Sessao.PodeVender));

        var mSis = new ToolStripMenuItem("Sistema");
        mSis.DropDownItems.Add(Item("Trocar usuário", () => { TrocarUsuario = true; Close(); }, true));
        mSis.DropDownItems.Add(Item("Sair", () => Close(), true));

        menu.Items.AddRange(new ToolStripItem[] { mCad, mEst, mVen, mSis });
        menu.Items.Add(new ToolStripLabel($"   Usuário: {Sessao.Atual.Nome} ({Sessao.Atual.Perfil})")
        { Alignment = ToolStripItemAlignment.Right });
        MainMenuStrip = menu;
        Controls.Add(menu);
    }

    private static ToolStripMenuItem Item(string texto, Action acao, bool habilitado)
    {
        var i = new ToolStripMenuItem(texto) { Enabled = habilitado };
        i.Click += (_, _) => acao();
        return i;
    }

    private void Abrir(Form f)
    {
        using (f) f.ShowDialog(this);
        AtualizarDashboard();
    }

    private void MontarDashboard()
    {
        var raiz = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, Padding = new Padding(16) };
        raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
        raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 110));
        raiz.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        raiz.Controls.Add(new Label
        {
            Text = "Painel de Indicadores", Font = new Font("Segoe UI", 15f, FontStyle.Bold),
            ForeColor = Color.FromArgb(24, 62, 99), AutoSize = true
        }, 0, 0);

        var cards = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false };
        cards.Controls.Add(Card("Vendas hoje", lblVendasHoje, Color.FromArgb(33, 115, 190)));
        cards.Controls.Add(Card("Faturamento hoje", lblFatHoje, Color.FromArgb(39, 150, 90)));
        cards.Controls.Add(Card("Faturamento do mês", lblFatMes, Color.FromArgb(120, 80, 170)));
        cards.Controls.Add(Card("Estoque baixo", lblBaixo, Color.FromArgb(205, 90, 40)));
        cards.Controls.Add(Card("Clientes ativos", lblClientes, Color.FromArgb(70, 110, 130)));
        raiz.Controls.Add(cards, 0, 1);

        var listas = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 2 };
        listas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        listas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        listas.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
        listas.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        listas.Controls.Add(new Label { Text = "Produtos mais vendidos (30 dias)", AutoSize = true, Font = new Font("Segoe UI", 10f, FontStyle.Bold) }, 0, 0);
        listas.Controls.Add(new Label { Text = "Produtos com estoque baixo", AutoSize = true, Font = new Font("Segoe UI", 10f, FontStyle.Bold) }, 1, 0);

        ConfigurarGrade(gridTop);
        gridTop.Columns.Add(Coluna("Produto", "Produto", 0, true));
        gridTop.Columns.Add(Coluna("QuantidadeVendida", "Qtd.", 70));
        gridTop.Columns.Add(Coluna("Total", "Total (R$)", 100, false, "N2"));

        ConfigurarGrade(gridBaixo);
        gridBaixo.Columns.Add(Coluna("Nome", "Produto", 0, true));
        gridBaixo.Columns.Add(Coluna("Quantidade", "Estoque", 70));
        gridBaixo.Columns.Add(Coluna("EstoqueMinimo", "Mínimo", 70));

        listas.Controls.Add(gridTop, 0, 1);
        listas.Controls.Add(gridBaixo, 1, 1);
        raiz.Controls.Add(listas, 0, 2);

        Controls.Add(raiz);
        raiz.BringToFront();
    }

    private static Panel Card(string titulo, Label valor, Color cor)
    {
        var p = new Panel { Width = 210, Height = 90, BackColor = cor, Margin = new Padding(0, 0, 12, 0) };
        p.Controls.Add(new Label { Text = titulo, ForeColor = Color.White, AutoSize = true, Location = new Point(12, 10) });
        valor.ForeColor = Color.White; valor.AutoSize = true; valor.Font = new Font("Segoe UI", 18f, FontStyle.Bold);
        valor.Location = new Point(12, 38); valor.Text = "-";
        p.Controls.Add(valor);
        return p;
    }

    private static void ConfigurarGrade(DataGridView g)
    {
        g.Dock = DockStyle.Fill; g.ReadOnly = true; g.AllowUserToAddRows = false; g.AutoGenerateColumns = false;
        g.RowHeadersVisible = false; g.BackgroundColor = Color.White; g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        g.Margin = new Padding(0, 0, 10, 0);
    }

    private static DataGridViewTextBoxColumn Coluna(string prop, string titulo, int largura, bool preencher = false, string formato = null)
    {
        var c = new DataGridViewTextBoxColumn { DataPropertyName = prop, HeaderText = titulo };
        if (preencher) c.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill; else c.Width = largura;
        if (formato != null) c.DefaultCellStyle.Format = formato;
        return c;
    }

    private void AtualizarDashboard()
    {
        try
        {
            var ind = dashboardDao.Indicadores();
            lblVendasHoje.Text = ind.vendasHoje.ToString();
            lblFatHoje.Text = ind.faturamentoHoje.ToString("C2");
            lblFatMes.Text = ind.faturamentoMes.ToString("C2");
            lblBaixo.Text = ind.estoqueBaixo.ToString();
            lblClientes.Text = ind.clientes.ToString();

            gridTop.DataSource = vendaDao.ProdutosMaisVendidos(DateTime.Today.AddDays(-30), DateTime.Today, 5);
            gridBaixo.DataSource = produtoDao.Listar("", null, true, true);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Não foi possível atualizar o painel: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
