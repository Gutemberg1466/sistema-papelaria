using PapelariaApp.Forms;

namespace PapelariaApp;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        // Loop permite "Trocar usuário": volta para o login ao fechar a tela principal.
        while (true)
        {
            using var login = new FrmLogin();
            if (login.ShowDialog() != DialogResult.OK) break;

            using var principal = new FrmPrincipal();
            Application.Run(principal);
            if (!principal.TrocarUsuario) break;
        }
    }
}
