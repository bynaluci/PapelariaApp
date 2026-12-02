using PapelariaApp.DAO;
using PapelariaApp.Model;
using PapelariaApp.Util;

namespace PapelariaApp.View
{
    public class FrmFornecedores : FrmCadastroBase
    {
        private readonly FornecedorDAO dao = new FornecedorDAO();
        private int idAtual;

        private readonly TextBox txtRazao = new TextBox { MaxLength = 120 };
        private readonly TextBox txtCnpj = new TextBox { MaxLength = 18 };
        private readonly TextBox txtEmail = new TextBox { MaxLength = 100 };
        private readonly TextBox txtTelefone = new TextBox { MaxLength = 20 };
        private readonly CheckBox chkAtivo = new CheckBox { Text = "Fornecedor ativo", Checked = true, AutoSize = true };

        public FrmFornecedores() : base("Cadastro de Fornecedores")
        {
            AdicionarCampo("Razão social *", txtRazao);
            AdicionarCampo("CNPJ * (14 dígitos)", txtCnpj);
            AdicionarCampo("E-mail", txtEmail);
            AdicionarCampo("Telefone", txtTelefone);
            AdicionarSimples(chkAtivo);
        }

        protected override void Pesquisar(string filtro) => Exibir(dao.Listar(filtro));

        protected override void ConfigurarColunas()
        {
            Grades.Titulo(grid, "IdFornecedor", "Código");
            Grades.Titulo(grid, "RazaoSocial", "Razão social");
            Grades.Titulo(grid, "Cnpj", "CNPJ");
            Grades.Titulo(grid, "Email", "E-mail");
        }

        protected override void PreencherCampos(object item)
        {
            var f = (Fornecedor)item;
            idAtual = f.IdFornecedor;
            txtRazao.Text = f.RazaoSocial;
            txtCnpj.Text = f.Cnpj;
            txtEmail.Text = f.Email;
            txtTelefone.Text = f.Telefone;
            chkAtivo.Checked = f.Ativo;
        }

        protected override void LimparCampos()
        {
            idAtual = 0;
            txtRazao.Clear();
            txtCnpj.Clear();
            txtEmail.Clear();
            txtTelefone.Clear();
            chkAtivo.Checked = true;
        }

        protected override bool Salvar()
        {
            if (!Validacao.Obrigatorio(txtRazao.Text, "Razão social")) return false;
            if (!Validacao.TamanhoDigitos(txtCnpj.Text, 14, "CNPJ")) return false;
            if (!Validacao.Email(txtEmail.Text)) return false;

            var f = new Fornecedor
            {
                IdFornecedor = idAtual,
                RazaoSocial = txtRazao.Text.Trim(),
                Cnpj = Validacao.Digitos(txtCnpj.Text),
                Email = txtEmail.Text.Trim(),
                Telefone = txtTelefone.Text.Trim(),
                Ativo = chkAtivo.Checked
            };

            if (idAtual == 0) dao.Inserir(f);
            else dao.Atualizar(f);
            return true;
        }

        protected override void Excluir(object item) => dao.Excluir(((Fornecedor)item).IdFornecedor);
    }
}
