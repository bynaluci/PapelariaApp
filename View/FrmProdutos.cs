using PapelariaApp.DAO;
using PapelariaApp.Model;
using PapelariaApp.Util;

namespace PapelariaApp.View
{
    public class FrmProdutos : FrmCadastroBase
    {
        private readonly ProdutoDAO dao = new ProdutoDAO();
        private readonly CategoriaDAO categoriaDao = new CategoriaDAO();
        private int idAtual;

        private readonly ComboBox cmbFiltroCategoria = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 200 };

        private readonly TextBox txtNome = new TextBox { MaxLength = 120 };
        private readonly TextBox txtCodigo = new TextBox { MaxLength = 20 };
        private readonly ComboBox cmbCategoria = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly NumericUpDown nudCusto = new NumericUpDown { DecimalPlaces = 2, Maximum = 1000000 };
        private readonly NumericUpDown nudVenda = new NumericUpDown { DecimalPlaces = 2, Maximum = 1000000 };
        private readonly NumericUpDown nudMinimo = new NumericUpDown { Maximum = 100000, Value = 5 };
        private readonly CheckBox chkAtivo = new CheckBox { Text = "Produto ativo", Checked = true, AutoSize = true };

        public FrmProdutos() : base("Cadastro de Produtos")
        {
            // Filtro por categoria na barra superior
            pnlTopo.Controls.Add(new Label { Text = "Categoria:", AutoSize = true, Margin = new Padding(14, 8, 6, 0) });
            pnlTopo.Controls.Add(cmbFiltroCategoria);

            AdicionarCampo("Nome *", txtNome);
            AdicionarCampo("Código de barras *", txtCodigo);
            AdicionarCampo("Categoria *", cmbCategoria);
            AdicionarCampo("Preço de custo (R$)", nudCusto);
            AdicionarCampo("Preço de venda (R$) *", nudVenda);
            AdicionarCampo("Estoque mínimo", nudMinimo);
            AdicionarSimples(chkAtivo);
        }

        protected override void AoAbrir()
        {
            var categorias = categoriaDao.Listar();

            cmbCategoria.DisplayMember = "Nome";
            cmbCategoria.ValueMember = "IdCategoria";
            cmbCategoria.DataSource = new List<Categoria>(categorias);

            var comTodas = new List<Categoria> { new Categoria { IdCategoria = 0, Nome = "Todas as categorias" } };
            comTodas.AddRange(categorias);

            cmbFiltroCategoria.DisplayMember = "Nome";
            cmbFiltroCategoria.ValueMember = "IdCategoria";
            cmbFiltroCategoria.DataSource = comTodas;
            cmbFiltroCategoria.SelectedIndexChanged += (s, e) => ExecutarPesquisa();
        }

        protected override void Pesquisar(string filtro)
        {
            int categoria = cmbFiltroCategoria.SelectedValue is int id ? id : 0;
            Exibir(dao.Listar(filtro, categoria));
        }

        protected override void ConfigurarColunas()
        {
            Grades.Titulo(grid, "IdProduto", "Código");
            Grades.Titulo(grid, "CodigoBarras", "Cód. barras");
            Grades.Titulo(grid, "NomeCategoria", "Categoria");
            Grades.Titulo(grid, "PrecoCusto", "Custo");
            Grades.Titulo(grid, "PrecoVenda", "Venda");
            Grades.Titulo(grid, "EstoqueMinimo", "Est. mínimo");
            Grades.Titulo(grid, "QuantidadeAtual", "Em estoque");
            Grades.Formato(grid, "PrecoCusto", "C2");
            Grades.Formato(grid, "PrecoVenda", "C2");
        }

        protected override void PreencherCampos(object item)
        {
            var p = (Produto)item;
            idAtual = p.IdProduto;
            txtNome.Text = p.Nome;
            txtCodigo.Text = p.CodigoBarras;
            cmbCategoria.SelectedValue = p.IdCategoria;
            nudCusto.Value = p.PrecoCusto;
            nudVenda.Value = p.PrecoVenda;
            nudMinimo.Value = p.EstoqueMinimo;
            chkAtivo.Checked = p.Ativo;
        }

        protected override void LimparCampos()
        {
            idAtual = 0;
            txtNome.Clear();
            txtCodigo.Clear();
            if (cmbCategoria.Items.Count > 0) cmbCategoria.SelectedIndex = 0;
            nudCusto.Value = 0;
            nudVenda.Value = 0;
            nudMinimo.Value = 5;
            chkAtivo.Checked = true;
        }

        protected override bool Salvar()
        {
            if (!Validacao.Obrigatorio(txtNome.Text, "Nome")) return false;
            if (!Validacao.Obrigatorio(txtCodigo.Text, "Código de barras")) return false;

            if (cmbCategoria.SelectedValue == null)
            {
                Validacao.Aviso("Selecione uma categoria.");
                return false;
            }

            if (nudVenda.Value <= 0)
            {
                Validacao.Aviso("O preço de venda deve ser maior que zero.");
                return false;
            }

            var p = new Produto
            {
                IdProduto = idAtual,
                Nome = txtNome.Text.Trim(),
                CodigoBarras = txtCodigo.Text.Trim(),
                IdCategoria = (int)cmbCategoria.SelectedValue,
                PrecoCusto = nudCusto.Value,
                PrecoVenda = nudVenda.Value,
                EstoqueMinimo = (int)nudMinimo.Value,
                Ativo = chkAtivo.Checked
            };

            if (idAtual == 0) dao.Inserir(p);
            else dao.Atualizar(p);
            return true;
        }

        protected override void Excluir(object item) => dao.Excluir(((Produto)item).IdProduto);
    }
}
