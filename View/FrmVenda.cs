using System.ComponentModel;
using PapelariaApp.DAO;
using PapelariaApp.Model;
using PapelariaApp.Util;

namespace PapelariaApp.View
{
    /// <summary>Registro de venda: monta o carrinho, calcula o total e grava tudo em transação.</summary>
    public class FrmVenda : Form
    {
        private readonly ProdutoDAO produtoDao = new ProdutoDAO();
        private readonly ClienteDAO clienteDao = new ClienteDAO();
        private readonly VendaDAO vendaDao = new VendaDAO();
        private readonly BindingList<ItemVenda> itens = new BindingList<ItemVenda>();

        private readonly ComboBox cmbCliente = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 260 };
        private readonly ComboBox cmbPagamento = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 170 };
        private readonly TextBox txtBuscaProduto = new TextBox { Width = 160 };
        private readonly ComboBox cmbProduto = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 400 };
        private readonly NumericUpDown nudQtd = new NumericUpDown { Minimum = 1, Maximum = 10000, Value = 1, Width = 70 };
        private readonly Button btnAdicionar = new Button { Text = "Adicionar item", AutoSize = true };
        private readonly Button btnRemover = new Button { Text = "Remover item", AutoSize = true };
        private readonly Button btnLimpar = new Button { Text = "Limpar", AutoSize = true };
        private readonly Button btnFinalizar = new Button
        {
            Text = "Finalizar venda",
            AutoSize = true,
            BackColor = Color.SeaGreen,
            ForeColor = Color.White
        };
        private readonly Label lblTotal = new Label
        {
            Text = "Total: R$ 0,00",
            AutoSize = true,
            Font = new Font("Segoe UI", 16f, FontStyle.Bold),
            Margin = new Padding(0, 0, 30, 0)
        };
        private readonly DataGridView grid = Grades.Criar();

        public FrmVenda()
        {
            Text = "Nova Venda";
            ClientSize = new Size(1000, 600);
            MinimumSize = new Size(900, 500);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 9.5f);

            var linha1 = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 46, Padding = new Padding(10, 8, 10, 0) };
            linha1.Controls.Add(Rotulo("Cliente:"));
            linha1.Controls.Add(cmbCliente);
            linha1.Controls.Add(Rotulo("Pagamento:", 20));
            linha1.Controls.Add(cmbPagamento);

            var linha2 = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 46, Padding = new Padding(10, 8, 10, 0) };
            linha2.Controls.Add(Rotulo("Buscar produto:"));
            linha2.Controls.Add(txtBuscaProduto);
            linha2.Controls.Add(Rotulo("Produto:", 12));
            linha2.Controls.Add(cmbProduto);
            linha2.Controls.Add(Rotulo("Qtd:", 12));
            linha2.Controls.Add(nudQtd);
            linha2.Controls.Add(btnAdicionar);

            var rodape = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 62, Padding = new Padding(10, 10, 10, 0) };
            lblTotal.Margin = new Padding(0, 2, 30, 0);
            rodape.Controls.Add(lblTotal);
            rodape.Controls.Add(btnRemover);
            rodape.Controls.Add(btnLimpar);
            rodape.Controls.Add(btnFinalizar);

            grid.DataSource = itens;

            // O controle com Dock = Fill precisa ser adicionado primeiro
            Controls.Add(grid);
            Controls.Add(rodape);
            Controls.Add(linha2);
            Controls.Add(linha1);

            grid.DataBindingComplete += (s, e) => FormatarGrid();
            txtBuscaProduto.TextChanged += (s, e) => CarregarProdutos();
            btnAdicionar.Click += (s, e) => AdicionarItem();
            btnRemover.Click += (s, e) => RemoverItem();
            btnLimpar.Click += (s, e) => LimparCarrinho();
            btnFinalizar.Click += (s, e) => FinalizarVenda();
            cmbProduto.FormattingEnabled = true;
            cmbProduto.Format += (s, e) =>
            {
        if (e.ListItem is Produto p) e.Value = p.Descricao;
};
        }

        private static Label Rotulo(string texto, int margemEsquerda = 0) =>
            new Label { Text = texto, AutoSize = true, Margin = new Padding(margemEsquerda, 8, 6, 0) };

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (DesignMode) return;

            try
            {
                var clientes = new List<Cliente> { new Cliente { IdCliente = 0, Nome = "Consumidor final" } };
                clientes.AddRange(clienteDao.Listar().Where(c => c.Ativo));
                cmbCliente.DisplayMember = "Nome";
                cmbCliente.ValueMember = "IdCliente";
                cmbCliente.DataSource = clientes;

                cmbPagamento.DisplayMember = "Value";
                cmbPagamento.ValueMember = "Key";
                cmbPagamento.DataSource = new List<KeyValuePair<string, string>>
                {
                    new KeyValuePair<string, string>("DINHEIRO", "Dinheiro"),
                    new KeyValuePair<string, string>("CARTAO_DEBITO", "Cartão de débito"),
                    new KeyValuePair<string, string>("CARTAO_CREDITO", "Cartão de crédito"),
                    new KeyValuePair<string, string>("PIX", "PIX")
                };

                CarregarProdutos();
            }
            catch (Exception ex)
            {
                Erros.Tratar(ex, "Nova venda");
            }
        }

        private void CarregarProdutos()
        {
            try
            {
                cmbProduto.DisplayMember = "Nome";
                cmbProduto.ValueMember = "IdProduto";
                cmbProduto.DataSource = produtoDao.ListarParaVenda(txtBuscaProduto.Text.Trim());
            }
            catch (Exception ex)
            {
                Erros.Tratar(ex, "Nova venda");
            }
        }

        private void AdicionarItem()
        {
            if (cmbProduto.SelectedItem is not Produto produto)
            {
                Validacao.Aviso("Selecione um produto para adicionar.");
                return;
            }

            int quantidade = (int)nudQtd.Value;
            var existente = itens.FirstOrDefault(i => i.IdProduto == produto.IdProduto);
            int totalDesejado = quantidade + (existente?.Quantidade ?? 0);

            if (totalDesejado > produto.QuantidadeAtual)
            {
                Validacao.Aviso($"Estoque insuficiente. Disponível: {produto.QuantidadeAtual} unidade(s).");
                return;
            }

            if (existente != null)
            {
                existente.Quantidade = totalDesejado;   // mesmo produto: soma a quantidade
            }
            else
            {
                itens.Add(new ItemVenda
                {
                    IdProduto = produto.IdProduto,
                    NomeProduto = produto.Nome,
                    Quantidade = quantidade,
                    PrecoUnitario = produto.PrecoFinal
                });
            }

            itens.ResetBindings();
            AtualizarTotal();
            nudQtd.Value = 1;
        }

        private void RemoverItem()
        {
            if (grid.CurrentRow?.DataBoundItem is not ItemVenda item)
            {
                Validacao.Aviso("Selecione um item da lista para remover.");
                return;
            }

            itens.Remove(item);
            AtualizarTotal();
        }

        private void LimparCarrinho()
        {
            itens.Clear();
            AtualizarTotal();
        }

        /// <summary>Cálculo automático do valor total da venda.</summary>
        private void AtualizarTotal()
        {
            lblTotal.Text = "Total: " + itens.Sum(i => i.Subtotal).ToString("C2");
        }

        private void FinalizarVenda()
        {
            if (itens.Count == 0)
            {
                Validacao.Aviso("Adicione pelo menos um item à venda.");
                return;
            }

            var venda = new Venda
            {
                IdCliente = cmbCliente.SelectedValue is int idCliente && idCliente > 0 ? idCliente : (int?)null,
                IdUsuario = Sessao.UsuarioLogado.IdUsuario,
                FormaPagamento = cmbPagamento.SelectedValue?.ToString() ?? "DINHEIRO",
                Itens = itens.ToList()
            };
            venda.CalcularTotal();

            try
            {
                int numero = vendaDao.Registrar(venda);
                MessageBox.Show($"Venda #{numero} registrada com sucesso!\nTotal: {venda.ValorTotal:C2}",
                    "Venda", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LimparCarrinho();
                CarregarProdutos();   // estoque mudou: recarrega as quantidades
            }
            catch (Exception ex)
            {
                Erros.Tratar(ex, "Venda");
                CarregarProdutos();
            }
        }

        private void FormatarGrid()
        {
            Grades.Titulo(grid, "NomeProduto", "Produto");
            Grades.Titulo(grid, "Quantidade", "Qtd");
            Grades.Titulo(grid, "PrecoUnitario", "Preço unitário");
            Grades.Formato(grid, "PrecoUnitario", "C2");
            Grades.Formato(grid, "Subtotal", "C2");
        }
    }
}
