using PapelariaApp.View;

namespace PapelariaApp
{
    internal static class Program
    {
        /// <summary>
        /// Ponto de entrada: abre o login e, se autenticado, abre a tela principal.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            using (var login = new FrmLogin())
            {
                if (login.ShowDialog() != DialogResult.OK)
                    return;
            }

            Application.Run(new FrmPrincipal());
        }
    }
}
