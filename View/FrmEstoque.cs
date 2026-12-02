using PapelariaApp.DAO;
using PapelariaApp.Model;
using PapelariaApp.Util;

namespace PapelariaApp.View
{
    /// <summary>Controle de estoque: posição atual, consulta de estoque baixo e movimentações (entrada/saída).</summary>
    public class FrmEstoque : Form
    {
        private readonly ProdutoDAO produtoDao = new ProdutoDAO();
        private readonly EstoqueDAO estoqueDao = new EstoqueDAO();

        private readonly DataGridView gridPosicao = Grades.Criar();
        private readonly DataGridView gridMov = Grades.Criar();

        private readonly CheckBox chkBaixo = new CheckBox
        {
            Text = "Mostrar somente produtos com estoque baixo",
            AutoSize = true,
            Margin = new Padding(0, 8, 14, 0)
        };
        private readonly Button btnAtualizar = new Button { Text = "Atualizar", AutoSize = true };

        private readonly ComboBox cmbProduto = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly RadioButton rdbEntrada = new RadioButton { Text = "Entrada", Checked = true, AutoSize = true };
        private readonly RadioButton rdbSaida = new RadioButton { Text = "Saída", AutoSize = true };
        private readonly NumericUpDown nudQtd = new NumericUpDown { Minimum = 1, Maximum = 100000, Value = 1 };
        private readonly TextBox txtMotivo = new TextBox { MaxLength = 100 };
        private readonly Button btnRegistrar = new Button { Text = "Registrar movimentação", AutoSize = true };

        public FrmEstoque()
        {
            Text = "Controle de Estoque";
            ClientSize = new Size(980, 580);
            MinimumSize = new Size(860, 480);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 9.5f);

            var abas = new TabControl { Dock = DockStyle.Fill };
            var abaPosicao = new TabPage("Posição do estoque");
            var abaMov = new TabPage("Movimentação");
            abas.TabPages.Add(abaPosicao);
            abas.TabPages.Add(abaMov);
            Controls.Add(abas);

            // ---- Aba 1: posição do estoque ----
            var topo = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 44, Padding = new Padding(8, 6, 8, 0) };
            topo.Controls.Add(chkBaixo);
            topo.Controls.Add(btnAtualizar);
            abaPosicao.Controls.Add(gridPosicao);   // Fill primeiro
            abaPosicao.Controls.Add(topo);

            // ---- Aba 2: movimentação ----
            var painelMov = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                Width = 330,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Padding = new Padding(12, 4, 12, 4)
            };
            var tipo = new FlowLayoutPanel { AutoSize = true, Margin = new Padding(0, 4, 0, 0) };
            tipo.Controls.Add(rdbEntrada);
            tipo.Controls.Add(rdbSaida);

            AdicionarCampo(painelMov, "Produto", cmbProduto, 290);
            AdicionarCampo(painelMov, "Tipo de movimentação", tipo, 290);
            AdicionarCampo(painelMov, "Quantidade", nudQtd, 120);
            AdicionarCampo(painelMov, "Motivo (opcional)", txtMotivo, 290);
            btnRegistrar.Margin = new Padding(0, 16, 0, 0);
            painelMov.Controls.Add(btnRegistrar);

            abaMov.Controls.Add(gridMov);   // Fill primeiro
            abaMov.Controls.Add(painelMov);

            // ---- Eventos ----
            chkBaixo.CheckedChanged += (s, e) => CarregarPosicao();
            btnAtualizar.Click += (s, e) => CarregarTudo();
            btnRegistrar.Click += (s, e) => Registrar();

            gridPosicao.DataBindingComplete += (s, e) => FormatarPosicao();
            gridMov.DataBindingComplete += (s, e) => FormatarMovimentacoes();
        }

        private static void AdicionarCampo(FlowLayoutPanel painel, string rotulo, Control controle, int largura)
        {
            painel.Controls.Add(new Label { Text = rotulo, AutoSize = true, Margin = new Padding(0, 10, 0, 2) });
            if (controle is not FlowLayoutPanel) controle.Width = largura;
            painel.Controls.Add(controle);
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (DesignMode) return;
            CarregarTudo();
        }

        private void CarregarTudo()
        {
            try
            {
                CarregarPosicao();

                var ativos = produtoDao.Listar().Where(p => p.Ativo).ToList();
                cmbProduto.DisplayMember = "Nome";
                cmbProduto.ValueMember = "IdProduto";
                cmbProduto.DataSource = ativos;

                gridMov.DataSource = estoqueDao.ListarMovimentacoes();
            }
            catch (Exception ex)
            {
                Erros.Tratar(ex, "Controle de estoque");
            }
        }

        private void CarregarPosicao()
        {
            try
            {
                gridPosicao.DataSource = produtoDao.ListarPosicaoEstoque(chkBaixo.Checked);
            }
            catch (Exception ex)
            {
                Erros.Tratar(ex, "Controle de estoque");
            }
        }

        private void Registrar()
        {
            if (cmbProduto.SelectedValue == null)
            {
                Validacao.Aviso("Selecione um produto.");
                return;
            }

            var movimentacao = new MovimentacaoEstoque
            {
                IdProduto = (int)cmbProduto.SelectedValue,
                IdUsuario = Sessao.UsuarioLogado.IdUsuario,
                Tipo = rdbEntrada.Checked ? "ENTRADA" : "SAIDA",
                Quantidade = (int)nudQtd.Value,
                Motivo = string.IsNullOrWhiteSpace(txtMotivo.Text) ? "Ajuste manual" : txtMotivo.Text.Trim()
            };

            try
            {
                estoqueDao.RegistrarMovimentacao(movimentacao);
                MessageBox.Show("Movimentação registrada com sucesso.", Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                nudQtd.Value = 1;
                txtMotivo.Clear();
                CarregarPosicao();
                gridMov.DataSource = estoqueDao.ListarMovimentacoes();
            }
            catch (Exception ex)
            {
                Erros.Tratar(ex, "Movimentação de estoque");
            }
        }

        private void FormatarPosicao()
        {
            Grades.Titulo(gridPosicao, "IdProduto", "Código");
            Grades.Titulo(gridPosicao, "CodigoBarras", "Cód. barras");
            Grades.Titulo(gridPosicao, "NomeCategoria", "Categoria");
            Grades.Titulo(gridPosicao, "PrecoCusto", "Custo");
            Grades.Titulo(gridPosicao, "PrecoVenda", "Venda");
            Grades.Titulo(gridPosicao, "EstoqueMinimo", "Est. mínimo");
            Grades.Titulo(gridPosicao, "QuantidadeAtual", "Em estoque");
            Grades.Formato(gridPosicao, "PrecoCusto", "C2");
            Grades.Formato(gridPosicao, "PrecoVenda", "C2");

            // Destaca em vermelho claro os produtos com estoque baixo
            foreach (DataGridViewRow linha in gridPosicao.Rows)
            {
                if (linha.DataBoundItem is Produto p && p.QuantidadeAtual <= p.EstoqueMinimo)
                    linha.DefaultCellStyle.BackColor = Color.MistyRose;
            }
        }

        private void FormatarMovimentacoes()
        {
            Grades.Titulo(gridMov, "IdMovimentacao", "Nº");
            Grades.Titulo(gridMov, "NomeProduto", "Produto");
            Grades.Titulo(gridMov, "NomeUsuario", "Usuário");
            Grades.Titulo(gridMov, "DataMovimentacao", "Data");
            Grades.Formato(gridMov, "DataMovimentacao", "dd/MM/yyyy HH:mm");
        }
    }
}
