using PapelariaApp.Util;

namespace PapelariaApp.View
{
    /// <summary>
    /// Formulário base dos cadastros (CRUD): barra de pesquisa, lista (DataGridView),
    /// painel de campos à direita e botões Novo / Salvar / Excluir.
    /// Cada cadastro herda desta classe e implementa só o que é específico dele.
    /// </summary>
    public abstract class FrmCadastroBase : Form
    {
        protected readonly TextBox txtBusca = new TextBox { Width = 240 };
        protected readonly DataGridView grid = Grades.Criar();
        protected readonly FlowLayoutPanel pnlTopo = new FlowLayoutPanel();
        protected readonly FlowLayoutPanel pnlCampos = new FlowLayoutPanel();

        private readonly FlowLayoutPanel pnlBotoes = new FlowLayoutPanel();
        private readonly Button btnBuscar = new Button { Text = "Buscar", AutoSize = true };
        private readonly Button btnNovo = new Button { Text = "Novo", AutoSize = true };
        private readonly Button btnSalvar = new Button { Text = "Salvar", AutoSize = true };
        private readonly Button btnExcluir = new Button { Text = "Excluir", AutoSize = true };

        protected FrmCadastroBase(string titulo)
        {
            Text = titulo;
            ClientSize = new Size(980, 560);
            MinimumSize = new Size(860, 480);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 9.5f);

            // Barra superior (pesquisa)
            pnlTopo.Dock = DockStyle.Top;
            pnlTopo.Height = 48;
            pnlTopo.Padding = new Padding(10, 8, 10, 0);
            pnlTopo.Controls.Add(new Label { Text = "Pesquisar:", AutoSize = true, Margin = new Padding(0, 8, 6, 0) });
            pnlTopo.Controls.Add(txtBusca);
            pnlTopo.Controls.Add(btnBuscar);

            // Painel de campos (direita)
            pnlCampos.Dock = DockStyle.Right;
            pnlCampos.Width = 330;
            pnlCampos.FlowDirection = FlowDirection.TopDown;
            pnlCampos.WrapContents = false;
            pnlCampos.AutoScroll = true;
            pnlCampos.Padding = new Padding(12, 4, 12, 4);

            // Botões (rodapé)
            pnlBotoes.Dock = DockStyle.Bottom;
            pnlBotoes.Height = 54;
            pnlBotoes.Padding = new Padding(10, 10, 10, 0);
            pnlBotoes.Controls.AddRange(new Control[] { btnNovo, btnSalvar, btnExcluir });

            // O controle com Dock = Fill precisa ser adicionado primeiro
            Controls.Add(grid);
            Controls.Add(pnlCampos);
            Controls.Add(pnlBotoes);
            Controls.Add(pnlTopo);

            btnBuscar.Click += (s, e) => ExecutarPesquisa();
            txtBusca.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    ExecutarPesquisa();
                }
            };
            btnNovo.Click += (s, e) => NovoRegistro();
            btnSalvar.Click += (s, e) => ClicouSalvar();
            btnExcluir.Click += (s, e) => ClicouExcluir();
            grid.SelectionChanged += (s, e) => AoSelecionar();
            grid.DataBindingComplete += (s, e) => AoVincular();
        }

        // ---- O que cada cadastro precisa implementar ----
        protected abstract void Pesquisar(string filtro);
        protected abstract void PreencherCampos(object item);
        protected abstract void LimparCampos();
        protected abstract bool Salvar();
        protected abstract void Excluir(object item);

        // ---- Opcionais ----
        protected virtual void AoAbrir() { }
        protected virtual void ConfigurarColunas() { }

        // ---- Apoio para as classes filhas ----
        protected void Exibir(object lista)
        {
            grid.DataSource = lista;
        }

        protected void ExecutarPesquisa()
        {
            try
            {
                Pesquisar(txtBusca.Text.Trim());
            }
            catch (Exception ex)
            {
                Erros.Tratar(ex, Text);
            }
        }

        protected void AdicionarCampo(string rotulo, Control controle)
        {
            pnlCampos.Controls.Add(new Label { Text = rotulo, AutoSize = true, Margin = new Padding(0, 8, 0, 2) });
            controle.Width = 290;
            pnlCampos.Controls.Add(controle);
        }

        protected void AdicionarSimples(Control controle)
        {
            controle.Margin = new Padding(0, 12, 0, 0);
            pnlCampos.Controls.Add(controle);
        }

        // ---- Eventos internos ----
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (DesignMode) return;

            try
            {
                AoAbrir();
                Pesquisar("");
            }
            catch (Exception ex)
            {
                Erros.Tratar(ex, Text);
            }
        }

        private void AoVincular()
        {
            ConfigurarColunas();
            grid.CurrentCell = null;
            grid.ClearSelection();
            LimparCampos();   // lista recarregada: volta para o modo "novo registro"
        }

        private void AoSelecionar()
        {
            if (grid.CurrentRow == null || !grid.CurrentRow.Selected) return;

            object item = grid.CurrentRow.DataBoundItem;
            if (item != null) PreencherCampos(item);
        }

        private void NovoRegistro()
        {
            grid.CurrentCell = null;
            grid.ClearSelection();
            LimparCampos();
        }

        private void ClicouSalvar()
        {
            try
            {
                if (!Salvar()) return;

                MessageBox.Show("Registro salvo com sucesso.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                Pesquisar(txtBusca.Text.Trim());
            }
            catch (Exception ex)
            {
                Erros.Tratar(ex, Text);
            }
        }

        private void ClicouExcluir()
        {
            object item = grid.CurrentRow?.DataBoundItem;
            if (item == null)
            {
                MessageBox.Show("Selecione um registro na lista para excluir.", Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var resposta = MessageBox.Show("Deseja realmente excluir o registro selecionado?", "Confirmação",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (resposta != DialogResult.Yes) return;

            try
            {
                Excluir(item);
                Pesquisar(txtBusca.Text.Trim());
            }
            catch (Exception ex)
            {
                Erros.Tratar(ex, Text);
            }
        }
    }
}
