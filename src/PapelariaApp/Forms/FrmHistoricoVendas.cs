using System.Text;
using PapelariaApp.DAO;
using PapelariaApp.Models;

namespace PapelariaApp.Forms;

/// <summary>Histórico de vendas por período, itens de cada venda, totais e produtos mais vendidos. Exporta CSV.</summary>
public class FrmHistoricoVendas : Form
{
    private readonly VendaDAO dao = new();
    private readonly DateTimePicker dtpIni = new() { Format = DateTimePickerFormat.Short, Width = 110 };
    private readonly DateTimePicker dtpFim = new() { Format = DateTimePickerFormat.Short, Width = 110 };
    private readonly Button btnFiltrar = new() { Text = "Filtrar", Width = 80 };
    private readonly Button btnExportar = new() { Text = "Exportar CSV", Width = 110 };
    private readonly DataGridView gridVendas = new(), gridItens = new(), gridTop = new();
    private readonly Label lblResumo = new() { AutoSize = true, Font = new Font("Segoe UI", 10f, FontStyle.Bold) };

    public FrmHistoricoVendas()
    {
        Text = "Histórico e Relatório de Vendas";
        Size = new Size(1080, 700);
        StartPosition = FormStartPosition.CenterParent;
        Font = new Font("Segoe UI", 9.5f);

        dtpIni.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        dtpFim.Value = DateTime.Today;

        var topo = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 44, Padding = new Padding(8, 8, 8, 0) };
        topo.Controls.Add(new Label { Text = "De:", AutoSize = true, Margin = new Padding(0, 6, 4, 0) });
        topo.Controls.Add(dtpIni);
        topo.Controls.Add(new Label { Text = "Até:", AutoSize = true, Margin = new Padding(8, 6, 4, 0) });
        topo.Controls.Add(dtpFim);
        topo.Controls.Add(btnFiltrar);
        topo.Controls.Add(btnExportar);

        var resumo = new Panel { Dock = DockStyle.Bottom, Height = 34, Padding = new Padding(10, 6, 0, 0) };
        resumo.Controls.Add(lblResumo);

        Configurar(gridVendas);
        Coluna(gridVendas, "Id", "Nº", 55);
        Coluna(gridVendas, "DataVenda", "Data", 130, false, "dd/MM/yyyy HH:mm");
        Coluna(gridVendas, "Cliente", "Cliente", 0, true);
        Coluna(gridVendas, "Vendedor", "Vendedor", 130);
        Coluna(gridVendas, "FormaPagamento", "Pagamento", 110);
        Coluna(gridVendas, "QtdItens", "Itens", 50);
        Coluna(gridVendas, "ValorTotal", "Total (R$)", 100, false, "N2");

        Configurar(gridItens);
        Coluna(gridItens, "Codigo", "Código", 80);
        Coluna(gridItens, "ProdutoNome", "Produto", 0, true);
        Coluna(gridItens, "Quantidade", "Qtd.", 55);
        Coluna(gridItens, "PrecoUnitario", "Preço", 80, false, "N2");
        Coluna(gridItens, "Desconto", "Desc.", 70, false, "N2");
        Coluna(gridItens, "Subtotal", "Subtotal", 90, false, "N2");

        Configurar(gridTop);
        Coluna(gridTop, "Produto", "Mais vendidos", 0, true);
        Coluna(gridTop, "QuantidadeVendida", "Qtd.", 55);
        Coluna(gridTop, "Total", "Total (R$)", 90, false, "N2");

        // layout: vendas (em cima) | itens + mais vendidos (embaixo)
        var embaixo = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2 };
        embaixo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60));
        embaixo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
        embaixo.Controls.Add(gridItens, 0, 0);
        embaixo.Controls.Add(gridTop, 1, 0);

        var split = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Horizontal };
        split.Panel1.Controls.Add(gridVendas);
        split.Panel2.Controls.Add(embaixo);

        Controls.Add(split);
        Controls.Add(resumo);
        Controls.Add(topo);

        btnFiltrar.Click += (_, _) => Seguro(Carregar);
        btnExportar.Click += (_, _) => Seguro(ExportarCsv);
        gridVendas.SelectionChanged += (_, _) => Seguro(MostrarItens);
        Load += (_, _) =>
        {
            // define a divisão só depois que o formulário tem tamanho real
            try { split.SplitterDistance = Math.Max(120, ClientSize.Height / 2 - 40); } catch (ArgumentException) { }
            Seguro(Carregar);
        };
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

    private void Carregar()
    {
        if (dtpFim.Value.Date < dtpIni.Value.Date)
            throw new Util.RegraNegocioException("A data final não pode ser anterior à data inicial.");

        var vendas = dao.ListarResumo(dtpIni.Value, dtpFim.Value);
        gridVendas.DataSource = vendas;
        gridTop.DataSource = dao.ProdutosMaisVendidos(dtpIni.Value, dtpFim.Value, 10);

        decimal total = vendas.Sum(v => v.ValorTotal);
        decimal ticket = vendas.Count > 0 ? total / vendas.Count : 0;
        lblResumo.Text = $"Vendas no período: {vendas.Count}   |   Faturamento: {total:C2}   |   Ticket médio: {ticket:C2}";
        MostrarItens();
    }

    private void MostrarItens()
    {
        gridItens.DataSource = gridVendas.CurrentRow?.DataBoundItem is VendaResumo v ? dao.ListarItens(v.Id) : null;
    }

    private void ExportarCsv()
    {
        if (gridVendas.DataSource is not List<VendaResumo> lista || lista.Count == 0)
            throw new Util.RegraNegocioException("Não há vendas no período para exportar.");

        using var dlg = new SaveFileDialog { Filter = "CSV (*.csv)|*.csv", FileName = $"vendas_{DateTime.Now:yyyyMMdd}.csv" };
        if (dlg.ShowDialog(this) != DialogResult.OK) return;

        var sb = new StringBuilder("Numero;Data;Cliente;Vendedor;Pagamento;Itens;Total\n");
        foreach (var v in lista)
            sb.AppendLine($"{v.Id};{v.DataVenda:dd/MM/yyyy HH:mm};{v.Cliente};{v.Vendedor};{v.FormaPagamento};{v.QtdItens};{v.ValorTotal:N2}");
        File.WriteAllText(dlg.FileName, sb.ToString(), new UTF8Encoding(true));
        MessageBox.Show("Arquivo exportado com sucesso.", "Exportação", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void Seguro(Action a)
    {
        try { a(); }
        catch (Util.RegraNegocioException ex) { MessageBox.Show(ex.Message, "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        catch (Exception ex) { MessageBox.Show("Erro: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }
}
