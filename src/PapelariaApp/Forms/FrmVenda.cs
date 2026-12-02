using System.ComponentModel;
using PapelariaApp.DAO;
using PapelariaApp.Models;
using PapelariaApp.Util;

namespace PapelariaApp.Forms;

/// <summary>Registro de venda: monta o carrinho, aplica promoções vigentes e grava tudo em transação.</summary>
public class FrmVenda : Form
{
    private readonly ClienteDAO clienteDao = new();
    private readonly ProdutoDAO produtoDao = new();
    private readonly VendaDAO vendaDao = new();

    private readonly ComboBox cmbCliente = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 300 };
    private readonly ComboBox cmbPagamento = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 180 };
    private readonly TextBox txtBuscaProduto = new() { Width = 200 };
    private readonly ComboBox cmbProduto = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 480 };
    private readonly NumericUpDown nudQtd = new() { Minimum = 1, Maximum = 10000, Value = 1, Width = 80 };
    private readonly Button btnAdicionar = new() { Text = "Adicionar item", Width = 120 };
    private readonly Button btnRemover = new() { Text = "Remover item", Width = 120 };
    private readonly Button btnFinalizar = new() { Text = "Finalizar venda", Width = 140, Height = 36 };
    private readonly Button btnCancelar = new() { Text = "Cancelar", Width = 100, Height = 36 };
    private readonly DataGridView gridItens = new();
    private readonly Label lblTotal = new() { Text = "Total: R$ 0,00", AutoSize = true, Font = new Font("Segoe UI", 16f, FontStyle.Bold), ForeColor = Color.FromArgb(24, 62, 99) };

    private readonly BindingList<ItemVenda> itens = new();
    private List<Produto> todosProdutos = new();

    public FrmVenda()
    {
        Text = "Nova Venda";
        Size = new Size(960, 680);
        MinimumSize = new Size(900, 600);
        StartPosition = FormStartPosition.CenterParent;
        Font = new Font("Segoe UI", 9.5f);

        var topo = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 84, Padding = new Padding(8), WrapContents = true };
        topo.Controls.Add(new Label { Text = "Cliente:", AutoSize = true, Margin = new Padding(0, 6, 4, 0) });
        topo.Controls.Add(cmbCliente);
        topo.Controls.Add(new Label { Text = "Pagamento:", AutoSize = true, Margin = new Padding(16, 6, 4, 0) });
        topo.Controls.Add(cmbPagamento);
        topo.SetFlowBreak(cmbPagamento, true);
        topo.Controls.Add(new Label { Text = "Filtrar produto:", AutoSize = true, Margin = new Padding(0, 6, 4, 0) });
        topo.Controls.Add(txtBuscaProduto);
        topo.Controls.Add(new Label { Text = "Produto:", AutoSize = true, Margin = new Padding(12, 6, 4, 0) });
        topo.Controls.Add(cmbProduto);

        var linhaAdd = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 44, Padding = new Padding(8, 6, 8, 0) };
        linhaAdd.Controls.Add(new Label { Text = "Quantidade:", AutoSize = true, Margin = new Padding(0, 6, 4, 0) });
        linhaAdd.Controls.Add(nudQtd);
        linhaAdd.Controls.Add(btnAdicionar);
        linhaAdd.Controls.Add(btnRemover);

        gridItens.Dock = DockStyle.Fill;
        gridItens.ReadOnly = true; gridItens.AllowUserToAddRows = false; gridItens.AutoGenerateColumns = false;
        gridItens.RowHeadersVisible = false; gridItens.MultiSelect = false; gridItens.BackgroundColor = SystemColors.Window;
        gridItens.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        AddColuna("Codigo", "Código", 80);
        AddColuna("ProdutoNome", "Produto", 0, true);
        AddColuna("Quantidade", "Qtd.", 60);
        AddColuna("PrecoUnitario", "Preço unit.", 90, "N2");
        AddColuna("Desconto", "Desconto", 90, "N2");
        AddColuna("Subtotal", "Subtotal", 100, "N2");
        gridItens.DataSource = itens;

        var rodape = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 60, Padding = new Padding(8), FlowDirection = FlowDirection.RightToLeft };
        rodape.Controls.Add(btnCancelar);
        rodape.Controls.Add(btnFinalizar);
        rodape.Controls.Add(lblTotal);
        lblTotal.Margin = new Padding(0, 4, 30, 0);

        Controls.Add(gridItens);
        Controls.Add(rodape);
        Controls.Add(linhaAdd);
        Controls.Add(topo);

        cmbPagamento.Items.AddRange(new object[] { "DINHEIRO", "CARTAO_DEBITO", "CARTAO_CREDITO", "PIX" });
        cmbPagamento.SelectedIndex = 0;

        txtBuscaProduto.TextChanged += (_, _) => FiltrarProdutos();
        btnAdicionar.Click += (_, _) => Seguro(AdicionarItem);
        btnRemover.Click += (_, _) => Seguro(RemoverItem);
        btnFinalizar.Click += (_, _) => Seguro(Finalizar);
        btnCancelar.Click += (_, _) => Close();
        itens.ListChanged += (_, _) => AtualizarTotal();
        Load += (_, _) => Seguro(CarregarDados);
    }

    private void AddColuna(string prop, string titulo, int largura, string formato = null) => AddColuna(prop, titulo, largura, false, formato);

    private void AddColuna(string prop, string titulo, int largura, bool preencher, string formato = null)
    {
        var c = new DataGridViewTextBoxColumn { DataPropertyName = prop, HeaderText = titulo };
        if (preencher) c.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill; else c.Width = largura;
        if (formato != null) c.DefaultCellStyle.Format = formato;
        gridItens.Columns.Add(c);
    }

    private void CarregarDados()
    {
        var clientes = new List<Cliente> { new() { Id = 0, Nome = "Consumidor final" } };
        clientes.AddRange(clienteDao.Listar());
        cmbCliente.DataSource = clientes;
        cmbCliente.DisplayMember = "Nome"; cmbCliente.ValueMember = "Id";

        todosProdutos = produtoDao.Listar("", null, true);
        FiltrarProdutos();
    }

    private void FiltrarProdutos()
    {
        string f = txtBuscaProduto.Text.Trim().ToLower();
        var lista = todosProdutos.Where(p => f == "" || p.Nome.ToLower().Contains(f) || p.Codigo.ToLower().Contains(f)).ToList();
        cmbProduto.DataSource = lista;
        cmbProduto.DisplayMember = "Resumo";
    }

    private void AdicionarItem()
    {
        if (cmbProduto.SelectedItem is not Produto p) throw new RegraNegocioException("Selecione um produto.");
        int qtd = (int)nudQtd.Value;

        var existente = itens.FirstOrDefault(i => i.ProdutoId == p.Id);
        int total = qtd + (existente?.Quantidade ?? 0);

        // confere o saldo atual no banco (a lista em memória pode estar desatualizada)
        var atual = produtoDao.Listar(p.Codigo, null, true).FirstOrDefault(x => x.Id == p.Id);
        int saldo = atual?.Quantidade ?? 0;
        if (total > saldo)
            throw new RegraNegocioException($"Estoque insuficiente para \"{p.Nome}\". Disponível: {saldo}, no carrinho: {existente?.Quantidade ?? 0}.");

        decimal pct = produtoDao.PercentualPromocao(p.Id);
        if (existente != null)
        {
            existente.Quantidade = total;
            existente.Desconto = Math.Round(total * existente.PrecoUnitario * pct / 100m, 2);
            itens.ResetBindings();
        }
        else
        {
            itens.Add(new ItemVenda
            {
                ProdutoId = p.Id, Codigo = p.Codigo, ProdutoNome = p.Nome, Quantidade = qtd, PrecoUnitario = p.PrecoVenda,
                Desconto = Math.Round(qtd * p.PrecoVenda * pct / 100m, 2)
            });
        }
        nudQtd.Value = 1;
        AtualizarTotal();
    }

    private void RemoverItem()
    {
        if (gridItens.CurrentRow?.DataBoundItem is not ItemVenda item) throw new RegraNegocioException("Selecione um item para remover.");
        itens.Remove(item);
    }

    private void AtualizarTotal() => lblTotal.Text = "Total: " + itens.Sum(i => i.Subtotal).ToString("C2");

    private void Finalizar()
    {
        if (itens.Count == 0) throw new RegraNegocioException("Adicione ao menos um item à venda.");

        var venda = new Venda
        {
            ClienteId = cmbCliente.SelectedValue is int id && id > 0 ? id : null,
            UsuarioId = Sessao.Atual.Id,
            FormaPagamento = (string)cmbPagamento.SelectedItem,
            Itens = itens.ToList()
        };

        int numero = vendaDao.Registrar(venda);
        MessageBox.Show($"Venda #{numero} registrada com sucesso!\nTotal: {venda.ValorTotal:C2}", "Venda", MessageBoxButtons.OK, MessageBoxIcon.Information);

        itens.Clear();
        CarregarDados();   // atualiza saldos exibidos
    }

    private void Seguro(Action a)
    {
        try { a(); }
        catch (RegraNegocioException ex) { MessageBox.Show(ex.Message, "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        catch (Exception ex) { MessageBox.Show("Erro: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }
}
