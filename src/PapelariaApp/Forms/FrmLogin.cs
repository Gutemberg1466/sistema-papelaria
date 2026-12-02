using PapelariaApp.Data;
using PapelariaApp.DAO;
using PapelariaApp.Util;

namespace PapelariaApp.Forms;

public class FrmLogin : Form
{
    private readonly TextBox txtLogin = new() { Width = 220 };
    private readonly TextBox txtSenha = new() { Width = 220, UseSystemPasswordChar = true };
    private readonly Button btnEntrar = new() { Text = "Entrar", Width = 100, Height = 32 };
    private readonly Button btnSair = new() { Text = "Sair", Width = 100, Height = 32 };
    private readonly Label lblStatus = new() { AutoSize = true, ForeColor = Color.Firebrick };
    private int tentativas;

    public FrmLogin()
    {
        Text = "Papelaria - Login";
        ClientSize = new Size(360, 290);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        Font = new Font("Segoe UI", 9.5f);
        AcceptButton = btnEntrar;
        CancelButton = btnSair;

        var titulo = new Label
        {
            Text = "Sistema de Papelaria", Font = new Font("Segoe UI", 16f, FontStyle.Bold),
            ForeColor = Color.FromArgb(24, 62, 99), AutoSize = true, Location = new Point(70, 20)
        };
        var subtitulo = new Label { Text = "Informe suas credenciais", AutoSize = true, Location = new Point(118, 56), ForeColor = Color.Gray };

        var lblLogin = new Label { Text = "Usuário", AutoSize = true, Location = new Point(70, 95) };
        txtLogin.Location = new Point(70, 115);
        var lblSenha = new Label { Text = "Senha", AutoSize = true, Location = new Point(70, 150) };
        txtSenha.Location = new Point(70, 170);
        btnEntrar.Location = new Point(70, 210);
        btnSair.Location = new Point(190, 210);
        lblStatus.Location = new Point(70, 252);

        Controls.AddRange(new Control[] { titulo, subtitulo, lblLogin, txtLogin, lblSenha, txtSenha, btnEntrar, btnSair, lblStatus });

        btnEntrar.Click += (_, _) => Entrar();
        btnSair.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
        Shown += (_, _) =>
        {
            if (!Conexao.Testar(out string erro))
                MessageBox.Show("Não foi possível conectar ao MySQL.\nConfira o appsettings.json e se o banco foi criado.\n\n" + erro,
                    "Falha de conexão", MessageBoxButtons.OK, MessageBoxIcon.Error);
            txtLogin.Focus();
        };
    }

    private void Entrar()
    {
        try
        {
            if (string.IsNullOrWhiteSpace(txtLogin.Text) || string.IsNullOrEmpty(txtSenha.Text))
            {
                lblStatus.Text = "Informe usuário e senha.";
                return;
            }

            var usuario = new UsuarioDAO().Autenticar(txtLogin.Text.Trim(), txtSenha.Text);
            if (usuario == null)
            {
                tentativas++;
                lblStatus.Text = "Usuário ou senha inválidos.";
                txtSenha.Clear(); txtSenha.Focus();
                if (tentativas >= 5)
                {
                    MessageBox.Show("Número máximo de tentativas excedido.", "Login", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    DialogResult = DialogResult.Cancel;
                }
                return;
            }

            Sessao.Atual = usuario;
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Erro ao autenticar: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
