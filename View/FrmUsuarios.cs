using PapelariaApp.DAO;
using PapelariaApp.Model;
using PapelariaApp.Util;

namespace PapelariaApp.View
{
    public class FrmUsuarios : FrmCadastroBase
    {
        private readonly UsuarioDAO dao = new UsuarioDAO();
        private int idAtual;

        private readonly TextBox txtNome = new TextBox { MaxLength = 100 };
        private readonly TextBox txtLogin = new TextBox { MaxLength = 50 };
        private readonly TextBox txtSenha = new TextBox { UseSystemPasswordChar = true, MaxLength = 50 };
        private readonly ComboBox cmbPerfil = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly CheckBox chkAtivo = new CheckBox { Text = "Usuário ativo", Checked = true, AutoSize = true };

        public FrmUsuarios() : base("Cadastro de Usuários")
        {
            cmbPerfil.Items.AddRange(new object[] { "ADMIN", "VENDEDOR", "ESTOQUISTA" });

            AdicionarCampo("Nome *", txtNome);
            AdicionarCampo("Login *", txtLogin);
            AdicionarCampo("Senha (ao editar, deixe em branco para manter)", txtSenha);
            AdicionarCampo("Perfil", cmbPerfil);
            AdicionarSimples(chkAtivo);
        }

        protected override void Pesquisar(string filtro) => Exibir(dao.Listar(filtro));

        protected override void ConfigurarColunas()
        {
            Grades.Titulo(grid, "IdUsuario", "Código");
        }

        protected override void PreencherCampos(object item)
        {
            var u = (Usuario)item;
            idAtual = u.IdUsuario;
            txtNome.Text = u.Nome;
            txtLogin.Text = u.Login;
            txtSenha.Clear();
            cmbPerfil.SelectedItem = u.Perfil;
            chkAtivo.Checked = u.Ativo;
        }

        protected override void LimparCampos()
        {
            idAtual = 0;
            txtNome.Clear();
            txtLogin.Clear();
            txtSenha.Clear();
            cmbPerfil.SelectedItem = "VENDEDOR";
            chkAtivo.Checked = true;
        }

        protected override bool Salvar()
        {
            if (!Validacao.Obrigatorio(txtNome.Text, "Nome")) return false;
            if (!Validacao.Obrigatorio(txtLogin.Text, "Login")) return false;
            if (idAtual == 0 && !Validacao.Obrigatorio(txtSenha.Text, "Senha")) return false;

            if (txtSenha.Text.Length > 0 && txtSenha.Text.Length < 4)
            {
                Validacao.Aviso("A senha deve ter pelo menos 4 caracteres.");
                return false;
            }

            var u = new Usuario
            {
                IdUsuario = idAtual,
                Nome = txtNome.Text.Trim(),
                Login = txtLogin.Text.Trim(),
                Perfil = cmbPerfil.SelectedItem?.ToString() ?? "VENDEDOR",
                Ativo = chkAtivo.Checked
            };

            string hash = txtSenha.Text.Length == 0 ? null : Seguranca.Sha256(txtSenha.Text);

            if (idAtual == 0) dao.Inserir(u, hash);
            else dao.Atualizar(u, hash);
            return true;
        }

        protected override void Excluir(object item)
        {
            var u = (Usuario)item;
            if (Sessao.UsuarioLogado != null && u.IdUsuario == Sessao.UsuarioLogado.IdUsuario)
                throw new InvalidOperationException("Você não pode excluir o usuário que está logado.");

            dao.Excluir(u.IdUsuario);
        }
    }
}
