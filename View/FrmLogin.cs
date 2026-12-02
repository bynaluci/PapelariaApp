using PapelariaApp.DAO;
using PapelariaApp.Util;

namespace PapelariaApp.View
{
    public class FrmLogin : Form
    {
        private readonly TextBox txtLogin = new TextBox { Width = 240, MaxLength = 50 };
        private readonly TextBox txtSenha = new TextBox { Width = 240, MaxLength = 50, UseSystemPasswordChar = true };
        private readonly Button btnEntrar = new Button { Text = "Entrar", Width = 115, Height = 32 };
        private readonly Button btnSair = new Button { Text = "Sair", Width = 115, Height = 32 };

        public FrmLogin()
        {
            Text = "Papelaria - Login";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(300, 250);
            Font = new Font("Segoe UI", 10f);

            var lblTitulo = new Label
            {
                Text = "Sistema de Papelaria",
                Font = new Font("Segoe UI", 15f, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(30, 18)
            };
            var lblLogin = new Label { Text = "Usuário", AutoSize = true, Location = new Point(30, 68) };
            txtLogin.Location = new Point(30, 90);
            var lblSenha = new Label { Text = "Senha", AutoSize = true, Location = new Point(30, 125) };
            txtSenha.Location = new Point(30, 147);
            btnEntrar.Location = new Point(30, 195);
            btnSair.Location = new Point(155, 195);
            btnSair.DialogResult = DialogResult.Cancel;

            Controls.AddRange(new Control[] { lblTitulo, lblLogin, txtLogin, lblSenha, txtSenha, btnEntrar, btnSair });

            AcceptButton = btnEntrar;   // Enter = Entrar
            CancelButton = btnSair;     // Esc = Sair
            btnEntrar.Click += (s, e) => Entrar();
        }

        private void Entrar()
        {
            if (!Validacao.Obrigatorio(txtLogin.Text, "Usuário")) return;
            if (!Validacao.Obrigatorio(txtSenha.Text, "Senha")) return;

            try
            {
                var usuario = new UsuarioDAO().Autenticar(txtLogin.Text.Trim(), Seguranca.Sha256(txtSenha.Text));
                if (usuario == null)
                {
                    MessageBox.Show("Usuário ou senha inválidos.", "Login", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtSenha.Clear();
                    txtSenha.Focus();
                    return;
                }

                Sessao.UsuarioLogado = usuario;
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                Erros.Tratar(ex, "Login");
            }
        }
    }
}
