using PapelariaApp.DAO;
using PapelariaApp.Util;

namespace PapelariaApp.View
{
    /// <summary>Tela principal: menu de navegação, dashboard com indicadores e controle de permissões por perfil.</summary>
    public class FrmPrincipal : Form
    {
        private readonly DashboardDAO dashboardDao = new DashboardDAO();

        private readonly Label lblVendasHoje = new Label();
        private readonly Label lblValorHoje = new Label();
        private readonly Label lblEstoqueBaixo = new Label();
        private readonly Label lblClientes = new Label();
        private readonly Label lblProdutos = new Label();
        private readonly ToolStripStatusLabel lblStatus = new ToolStripStatusLabel();

        public FrmPrincipal()
        {
            Text = "Sistema Gerenciador de Papelaria";
            ClientSize = new Size(1000, 620);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 10f);

            var menu = CriarMenu();

            var status = new StatusStrip();
            status.Items.Add(lblStatus);
            lblStatus.Text = $"Usuário: {Sessao.UsuarioLogado.Nome} ({Sessao.UsuarioLogado.Perfil})";

            var titulo = new Label
            {
                Text = "Painel de indicadores",
                Font = new Font("Segoe UI", 16f, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 50,
                Padding = new Padding(30, 14, 0, 0)
            };

            var cartoes = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(25, 10, 10, 10), WrapContents = true };
            cartoes.Controls.Add(CriarCartao("Vendas hoje", lblVendasHoje, Color.SteelBlue));
            cartoes.Controls.Add(CriarCartao("Faturamento hoje", lblValorHoje, Color.SeaGreen));
            cartoes.Controls.Add(CriarCartao("Produtos com estoque baixo", lblEstoqueBaixo, Color.Firebrick));
            cartoes.Controls.Add(CriarCartao("Clientes ativos", lblClientes, Color.DarkSlateBlue));
            cartoes.Controls.Add(CriarCartao("Produtos ativos", lblProdutos, Color.DarkCyan));

            // O controle com Dock = Fill precisa ser adicionado primeiro
            Controls.Add(cartoes);
            Controls.Add(titulo);
            Controls.Add(status);
            Controls.Add(menu);
            MainMenuStrip = menu;

            Activated += (s, e) => AtualizarIndicadores();   // atualiza ao voltar de outra tela
        }

        private MenuStrip CriarMenu()
        {
            var menu = new MenuStrip();

            var itemClientes = Item("Clientes", () => Abrir(new FrmClientes()));
            var itemProdutos = Item("Produtos", () => Abrir(new FrmProdutos()));
            var itemFornecedores = Item("Fornecedores", () => Abrir(new FrmFornecedores()));
            var itemCategorias = Item("Categorias", () => Abrir(new FrmCategorias()));
            var itemUsuarios = Item("Usuários", () => Abrir(new FrmUsuarios()));
            var itemEstoque = Item("Controle de estoque", () => Abrir(new FrmEstoque()));
            var itemNovaVenda = Item("Nova venda", () => Abrir(new FrmVenda()));
            var itemHistorico = Item("Histórico e relatório", () => Abrir(new FrmHistoricoVendas()));
            var itemSair = Item("Sair", Close);

            var mCadastros = new ToolStripMenuItem("Cadastros");
            mCadastros.DropDownItems.AddRange(new ToolStripItem[]
                { itemClientes, itemProdutos, itemFornecedores, itemCategorias, itemUsuarios });

            var mEstoque = new ToolStripMenuItem("Estoque");
            mEstoque.DropDownItems.Add(itemEstoque);

            var mVendas = new ToolStripMenuItem("Vendas");
            mVendas.DropDownItems.AddRange(new ToolStripItem[] { itemNovaVenda, itemHistorico });

            menu.Items.AddRange(new ToolStripItem[] { mCadastros, mEstoque, mVendas, itemSair });

            // Permissões por perfil
            string perfil = Sessao.UsuarioLogado.Perfil;
            bool admin = perfil == "ADMIN";
            bool vendedor = perfil == "VENDEDOR";
            bool estoquista = perfil == "ESTOQUISTA";

            itemClientes.Enabled = admin || vendedor;
            itemProdutos.Enabled = admin || estoquista;
            itemFornecedores.Enabled = admin || estoquista;
            itemCategorias.Enabled = admin || estoquista;
            itemUsuarios.Enabled = admin;
            itemEstoque.Enabled = admin || estoquista;
            itemNovaVenda.Enabled = admin || vendedor;
            itemHistorico.Enabled = admin || vendedor;

            return menu;
        }

        private static ToolStripMenuItem Item(string texto, Action acao)
        {
            var item = new ToolStripMenuItem(texto);
            item.Click += (s, e) => acao();
            return item;
        }

        private void Abrir(Form formulario)
        {
            using (formulario)
            {
                formulario.ShowDialog(this);
            }
            AtualizarIndicadores();
        }

        private void AtualizarIndicadores()
        {
            try
            {
                var resumo = dashboardDao.Obter();
                lblVendasHoje.Text = resumo.VendasHoje.ToString();
                lblValorHoje.Text = resumo.ValorHoje.ToString("C2");
                lblEstoqueBaixo.Text = resumo.EstoqueBaixo.ToString();
                lblClientes.Text = resumo.TotalClientes.ToString();
                lblProdutos.Text = resumo.TotalProdutos.ToString();
                lblStatus.Text = $"Usuário: {Sessao.UsuarioLogado.Nome} ({Sessao.UsuarioLogado.Perfil})";
            }
            catch (Exception)
            {
                lblStatus.Text = "Não foi possível carregar os indicadores (verifique a conexão com o MySQL).";
            }
        }

        private static Panel CriarCartao(string titulo, Label valor, Color cor)
        {
            var painel = new Panel { Width = 270, Height = 120, BackColor = cor, Margin = new Padding(10) };

            var lblTitulo = new Label
            {
                Text = titulo,
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(14, 12)
            };

            valor.Text = "-";
            valor.ForeColor = Color.White;
            valor.AutoSize = true;
            valor.Font = new Font("Segoe UI", 22f, FontStyle.Bold);
            valor.Location = new Point(14, 52);

            painel.Controls.Add(lblTitulo);
            painel.Controls.Add(valor);
            return painel;
        }
    }
}
