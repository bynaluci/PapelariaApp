using System.Globalization;
using System.Text;
using PapelariaApp.DAO;
using PapelariaApp.Model;
using PapelariaApp.Util;

namespace PapelariaApp.View
{
    /// <summary>Histórico e relatório de vendas por período, com itens da venda e exportação para CSV (Excel).</summary>
    public class FrmHistoricoVendas : Form
    {
        private readonly VendaDAO dao = new VendaDAO();
        private readonly DataGridView gridVendas = Grades.Criar();
        private readonly DataGridView gridItens = Grades.Criar();

        private readonly DateTimePicker dtpInicio = new DateTimePicker { Format = DateTimePickerFormat.Short, Width = 110 };
        private readonly DateTimePicker dtpFim = new DateTimePicker { Format = DateTimePickerFormat.Short, Width = 110 };
        private readonly Button btnFiltrar = new Button { Text = "Filtrar", AutoSize = true };
        private readonly Button btnExportar = new Button { Text = "Exportar CSV", AutoSize = true };
        private readonly Label lblResumo = new Label
        {
            AutoSize = true,
            Font = new Font("Segoe UI", 10f, FontStyle.Bold),
            Margin = new Padding(20, 8, 0, 0)
        };

        private List<Venda> vendas = new List<Venda>();

        public FrmHistoricoVendas()
        {
            Text = "Histórico e Relatório de Vendas";
            ClientSize = new Size(980, 620);
            MinimumSize = new Size(860, 500);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 9.5f);

            var hoje = DateTime.Today;
            dtpInicio.Value = new DateTime(hoje.Year, hoje.Month, 1);
            dtpFim.Value = hoje;

            var topo = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 48, Padding = new Padding(10, 8, 10, 0) };
            topo.Controls.Add(new Label { Text = "De:", AutoSize = true, Margin = new Padding(0, 8, 6, 0) });
            topo.Controls.Add(dtpInicio);
            topo.Controls.Add(new Label { Text = "Até:", AutoSize = true, Margin = new Padding(12, 8, 6, 0) });
            topo.Controls.Add(dtpFim);
            topo.Controls.Add(btnFiltrar);
            topo.Controls.Add(btnExportar);
            topo.Controls.Add(lblResumo);

            var divisao = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Horizontal };
            divisao.Panel1.Controls.Add(gridVendas);
            divisao.Panel2.Controls.Add(gridItens);   // Fill primeiro
            divisao.Panel2.Controls.Add(new Label
            {
                Text = "Itens da venda selecionada",
                Dock = DockStyle.Top,
                Height = 24,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Padding = new Padding(6, 4, 0, 0)
            });

            Controls.Add(divisao);   // Fill primeiro
            Controls.Add(topo);

            btnFiltrar.Click += (s, e) => Filtrar();
            btnExportar.Click += (s, e) => ExportarCsv();
            gridVendas.SelectionChanged += (s, e) => CarregarItens();
            gridVendas.DataBindingComplete += (s, e) => FormatarVendas();
            gridItens.DataBindingComplete += (s, e) => FormatarItens();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (DesignMode) return;
            Filtrar();
        }

        private void Filtrar()
        {
            if (dtpFim.Value.Date < dtpInicio.Value.Date)
            {
                Validacao.Aviso("A data final não pode ser anterior à data inicial.");
                return;
            }

            try
            {
                vendas = dao.ListarHistorico(dtpInicio.Value.Date, dtpFim.Value.Date.AddDays(1));
                gridVendas.DataSource = vendas;

                var concluidas = vendas.Where(v => v.Status == "CONCLUIDA").ToList();
                lblResumo.Text = $"{concluidas.Count} venda(s) no período  |  Total: {concluidas.Sum(v => v.ValorTotal):C2}";

                CarregarItens();
            }
            catch (Exception ex)
            {
                Erros.Tratar(ex, "Histórico de vendas");
            }
        }

        private void CarregarItens()
        {
            try
            {
                if (gridVendas.CurrentRow?.DataBoundItem is Venda venda)
                    gridItens.DataSource = dao.ListarItens(venda.IdVenda);
                else
                    gridItens.DataSource = new List<ItemVenda>();
            }
            catch (Exception ex)
            {
                Erros.Tratar(ex, "Itens da venda");
            }
        }

        private void ExportarCsv()
        {
            if (vendas.Count == 0)
            {
                Validacao.Aviso("Não há vendas no período para exportar.");
                return;
            }

            using var dialogo = new SaveFileDialog
            {
                Filter = "Arquivo CSV (*.csv)|*.csv",
                FileName = $"relatorio_vendas_{DateTime.Now:yyyyMMdd_HHmm}.csv"
            };
            if (dialogo.ShowDialog() != DialogResult.OK) return;

            try
            {
                var ptBr = CultureInfo.GetCultureInfo("pt-BR");
                var sb = new StringBuilder();
                sb.AppendLine("Numero;Data;Cliente;Vendedor;Pagamento;Status;Total");
                foreach (var v in vendas)
                {
                    sb.AppendLine(string.Join(";",
                        v.IdVenda,
                        v.DataVenda.ToString("dd/MM/yyyy HH:mm"),
                        Campo(v.NomeCliente),
                        Campo(v.NomeVendedor),
                        v.FormaPagamento,
                        v.Status,
                        v.ValorTotal.ToString("F2", ptBr)));
                }

                File.WriteAllText(dialogo.FileName, sb.ToString(), new UTF8Encoding(true));
                MessageBox.Show("Relatório exportado com sucesso. Você pode abrir o arquivo no Excel.",
                    "Exportação", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                Erros.Tratar(ex, "Exportação");
            }
        }

        private static string Campo(string texto) => "\"" + (texto ?? "").Replace("\"", "\"\"") + "\"";

        private void FormatarVendas()
        {
            Grades.Titulo(gridVendas, "IdVenda", "Nº");
            Grades.Titulo(gridVendas, "DataVenda", "Data");
            Grades.Titulo(gridVendas, "NomeCliente", "Cliente");
            Grades.Titulo(gridVendas, "NomeVendedor", "Vendedor");
            Grades.Titulo(gridVendas, "FormaPagamento", "Pagamento");
            Grades.Titulo(gridVendas, "ValorTotal", "Total");
            Grades.Formato(gridVendas, "DataVenda", "dd/MM/yyyy HH:mm");
            Grades.Formato(gridVendas, "ValorTotal", "C2");
        }

        private void FormatarItens()
        {
            Grades.Titulo(gridItens, "NomeProduto", "Produto");
            Grades.Titulo(gridItens, "Quantidade", "Qtd");
            Grades.Titulo(gridItens, "PrecoUnitario", "Preço unitário");
            Grades.Formato(gridItens, "PrecoUnitario", "C2");
            Grades.Formato(gridItens, "Subtotal", "C2");
        }
    }
}
