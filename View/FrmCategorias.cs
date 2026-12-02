using PapelariaApp.DAO;
using PapelariaApp.Model;
using PapelariaApp.Util;

namespace PapelariaApp.View
{
    public class FrmCategorias : FrmCadastroBase
    {
        private readonly CategoriaDAO dao = new CategoriaDAO();
        private int idAtual;

        private readonly TextBox txtNome = new TextBox { MaxLength = 60 };
        private readonly TextBox txtDescricao = new TextBox { MaxLength = 200 };

        public FrmCategorias() : base("Cadastro de Categorias")
        {
            AdicionarCampo("Nome *", txtNome);
            AdicionarCampo("Descrição", txtDescricao);
        }

        protected override void Pesquisar(string filtro) => Exibir(dao.Listar(filtro));

        protected override void ConfigurarColunas()
        {
            Grades.Titulo(grid, "IdCategoria", "Código");
            Grades.Titulo(grid, "Descricao", "Descrição");
        }

        protected override void PreencherCampos(object item)
        {
            var c = (Categoria)item;
            idAtual = c.IdCategoria;
            txtNome.Text = c.Nome;
            txtDescricao.Text = c.Descricao;
        }

        protected override void LimparCampos()
        {
            idAtual = 0;
            txtNome.Clear();
            txtDescricao.Clear();
        }

        protected override bool Salvar()
        {
            if (!Validacao.Obrigatorio(txtNome.Text, "Nome")) return false;

            var c = new Categoria
            {
                IdCategoria = idAtual,
                Nome = txtNome.Text.Trim(),
                Descricao = txtDescricao.Text.Trim()
            };

            if (idAtual == 0) dao.Inserir(c);
            else dao.Atualizar(c);
            return true;
        }

        protected override void Excluir(object item) => dao.Excluir(((Categoria)item).IdCategoria);
    }
}
