using PapelariaApp.DAO;
using PapelariaApp.Model;
using PapelariaApp.Util;

namespace PapelariaApp.View
{
    public class FrmClientes : FrmCadastroBase
    {
        private readonly ClienteDAO dao = new ClienteDAO();
        private int idAtual;

        private readonly TextBox txtNome = new TextBox { MaxLength = 100 };
        private readonly TextBox txtCpf = new TextBox { MaxLength = 14 };
        private readonly TextBox txtEmail = new TextBox { MaxLength = 100 };
        private readonly TextBox txtTelefone = new TextBox { MaxLength = 20 };
        private readonly TextBox txtEndereco = new TextBox { MaxLength = 200 };
        private readonly CheckBox chkAtivo = new CheckBox { Text = "Cliente ativo", Checked = true, AutoSize = true };

        public FrmClientes() : base("Cadastro de Clientes")
        {
            AdicionarCampo("Nome *", txtNome);
            AdicionarCampo("CPF * (11 dígitos)", txtCpf);
            AdicionarCampo("E-mail", txtEmail);
            AdicionarCampo("Telefone", txtTelefone);
            AdicionarCampo("Endereço", txtEndereco);
            AdicionarSimples(chkAtivo);
        }

        protected override void Pesquisar(string filtro) => Exibir(dao.Listar(filtro));

        protected override void ConfigurarColunas()
        {
            Grades.Titulo(grid, "IdCliente", "Código");
            Grades.Titulo(grid, "Cpf", "CPF");
            Grades.Titulo(grid, "Email", "E-mail");
            Grades.Titulo(grid, "Endereco", "Endereço");
        }

        protected override void PreencherCampos(object item)
        {
            var c = (Cliente)item;
            idAtual = c.IdCliente;
            txtNome.Text = c.Nome;
            txtCpf.Text = c.Cpf;
            txtEmail.Text = c.Email;
            txtTelefone.Text = c.Telefone;
            txtEndereco.Text = c.Endereco;
            chkAtivo.Checked = c.Ativo;
        }

        protected override void LimparCampos()
        {
            idAtual = 0;
            txtNome.Clear();
            txtCpf.Clear();
            txtEmail.Clear();
            txtTelefone.Clear();
            txtEndereco.Clear();
            chkAtivo.Checked = true;
        }

        protected override bool Salvar()
        {
            if (!Validacao.Obrigatorio(txtNome.Text, "Nome")) return false;
            if (!Validacao.TamanhoDigitos(txtCpf.Text, 11, "CPF")) return false;
            if (!Validacao.Email(txtEmail.Text)) return false;

            var c = new Cliente
            {
                IdCliente = idAtual,
                Nome = txtNome.Text.Trim(),
                Cpf = Validacao.Digitos(txtCpf.Text),
                Email = txtEmail.Text.Trim(),
                Telefone = txtTelefone.Text.Trim(),
                Endereco = txtEndereco.Text.Trim(),
                Ativo = chkAtivo.Checked
            };

            if (idAtual == 0) dao.Inserir(c);
            else dao.Atualizar(c);
            return true;
        }

        protected override void Excluir(object item) => dao.Excluir(((Cliente)item).IdCliente);
    }
}
