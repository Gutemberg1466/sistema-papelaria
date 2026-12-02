using MySqlConnector;
using PapelariaApp.Util;

namespace PapelariaApp.Forms;

/// <summary>
/// Formulário base dos cadastros (CRUD): busca no topo, grade no meio, campos e botões embaixo.
/// Cada cadastro herda desta classe e implementa apenas o que é específico da entidade.
/// </summary>
public abstract class FrmCrudBase : Form
{
    protected readonly TextBox txtBusca = new() { Width = 260 };
    protected readonly Button btnBuscar = new() { Text = "Buscar", Width = 80 };
    protected readonly CheckBox chkInativos = new() { Text = "Mostrar inativos", AutoSize = true };
    protected readonly DataGridView grid = new();
    protected readonly TableLayoutPanel campos = new();
    protected readonly Button btnNovo = new() { Text = "Novo", Width = 90 };
    protected readonly Button btnSalvar = new() { Text = "Salvar", Width = 90 };
    protected readonly Button btnExcluir = new() { Text = "Excluir", Width = 90 };
    protected readonly FlowLayoutPanel barraBusca = new();

    protected bool carregando;

    protected FrmCrudBase(string titulo)
    {
        Text = titulo;
        Size = new Size(980, 640);
        MinimumSize = new Size(820, 560);
        StartPosition = FormStartPosition.CenterParent;
        Font = new Font("Segoe UI", 9.5f);

        // --- barra de busca
        barraBusca.Dock = DockStyle.Top;
        barraBusca.Height = 44;
        barraBusca.Padding = new Padding(8, 8, 8, 0);
        barraBusca.Controls.Add(new Label { Text = "Pesquisar:", AutoSize = true, Margin = new Padding(0, 6, 4, 0) });
        barraBusca.Controls.Add(txtBusca);
        barraBusca.Controls.Add(btnBuscar);
        barraBusca.Controls.Add(chkInativos);

        // --- grade
        grid.Dock = DockStyle.Fill;
        grid.ReadOnly = true;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AutoGenerateColumns = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.MultiSelect = false;
        grid.RowHeadersVisible = false;
        grid.BackgroundColor = SystemColors.Window;
        grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 248, 252);

        // --- campos
        campos.Dock = DockStyle.Bottom;
        campos.AutoSize = true;
        campos.ColumnCount = 4;
        campos.Padding = new Padding(8);
        campos.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        campos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        campos.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        campos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));

        // --- botões
        var barraBotoes = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 48, Padding = new Padding(8, 8, 8, 0) };
        barraBotoes.Controls.AddRange(new Control[] { btnNovo, btnSalvar, btnExcluir });

        Controls.Add(grid);
        Controls.Add(campos);
        Controls.Add(barraBotoes);
        Controls.Add(barraBusca);

        btnBuscar.Click += (_, _) => Executar(Recarregar);
        txtBusca.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; Executar(Recarregar); } };
        chkInativos.CheckedChanged += (_, _) => Executar(Recarregar);
        btnNovo.Click += (_, _) => NovoRegistro();
        btnSalvar.Click += (_, _) => Executar(() => { Salvar(); AtualizarGrade(); NovoRegistro(); });
        btnExcluir.Click += (_, _) => Executar(ConfirmarExclusao);
        grid.SelectionChanged += (_, _) =>
        {
            if (carregando || grid.CurrentRow?.DataBoundItem == null) return;
            PreencherCampos(grid.CurrentRow.DataBoundItem);
        };

        Load += (_, _) => Executar(Recarregar);
    }

    // ---- métodos que cada cadastro implementa ----
    protected abstract object Consultar(string filtro, bool incluirInativos);
    protected abstract void PreencherCampos(object item);
    protected abstract void LimparCampos();
    protected abstract void Salvar();
    protected abstract void Remover();           // exclusão (lógica ou física)
    protected virtual string DescricaoExclusao => "Deseja realmente excluir o registro selecionado?";
    protected abstract bool TemSelecao { get; }

    // ---- utilitários ----
    protected void AddCampo(string rotulo, Control controle)
    {
        campos.Controls.Add(new Label { Text = rotulo, AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(3, 8, 6, 3) });
        controle.Dock = DockStyle.Fill;
        controle.Margin = new Padding(3, 4, 12, 4);
        campos.Controls.Add(controle);
    }

    protected void AddColuna(string propriedade, string titulo, int largura = 100, bool preencher = false, string formato = null)
    {
        var col = new DataGridViewTextBoxColumn { DataPropertyName = propriedade, HeaderText = titulo, Width = largura };
        if (preencher) col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        if (formato != null) col.DefaultCellStyle.Format = formato;
        grid.Columns.Add(col);
    }

    protected void AtualizarGrade()
    {
        carregando = true;
        try
        {
            grid.DataSource = Consultar(txtBusca.Text.Trim(), chkInativos.Checked);
            grid.CurrentCell = null;
            grid.ClearSelection();
        }
        finally { carregando = false; }
    }

    private void Recarregar() { AtualizarGrade(); NovoRegistro(); }

    protected void NovoRegistro()
    {
        grid.ClearSelection();
        grid.CurrentCell = null;
        LimparCampos();
    }

    private void ConfirmarExclusao()
    {
        if (!TemSelecao) throw new RegraNegocioException("Selecione um registro na grade.");
        var r = MessageBox.Show(DescricaoExclusao, "Confirmar exclusão", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (r != DialogResult.Yes) return;
        Remover();
        AtualizarGrade();
        NovoRegistro();
    }

    /// <summary>Executa uma ação tratando erros de validação, duplicidade, FK e falhas de banco.</summary>
    protected void Executar(Action acao)
    {
        try { acao(); }
        catch (RegraNegocioException ex)
        {
            MessageBox.Show(ex.Message, "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            MessageBox.Show("Já existe um registro com esse valor único (CPF, CNPJ, código, login ou nome).",
                "Registro duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (MySqlException ex) when (ex.Number == 1451)
        {
            MessageBox.Show("Este registro está em uso por outros dados e não pode ser excluído.",
                "Registro em uso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Erro inesperado: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
