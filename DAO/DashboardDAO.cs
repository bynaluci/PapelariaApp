using MySql.Data.MySqlClient;
using PapelariaApp.Data;
using PapelariaApp.Model;

namespace PapelariaApp.DAO
{
    public class DashboardDAO
    {
        /// <summary>Indicadores exibidos na tela principal.</summary>
        public ResumoDashboard Obter()
        {
            using var con = ConexaoMySQL.ObterConexao();
            con.Open();

            return new ResumoDashboard
            {
                VendasHoje = Convert.ToInt32(Escalar(con,
                    "SELECT COUNT(*) FROM vendas WHERE DATE(data_venda) = CURDATE() AND status = 'CONCLUIDA'")),
                ValorHoje = Convert.ToDecimal(Escalar(con,
                    "SELECT COALESCE(SUM(valor_total), 0) FROM vendas WHERE DATE(data_venda) = CURDATE() AND status = 'CONCLUIDA'")),
                EstoqueBaixo = Convert.ToInt32(Escalar(con, "SELECT COUNT(*) FROM vw_estoque_baixo")),
                TotalClientes = Convert.ToInt32(Escalar(con, "SELECT COUNT(*) FROM clientes WHERE ativo = 1")),
                TotalProdutos = Convert.ToInt32(Escalar(con, "SELECT COUNT(*) FROM produtos WHERE ativo = 1"))
            };
        }

        private static object Escalar(MySqlConnection con, string sql)
        {
            using var cmd = new MySqlCommand(sql, con);
            return cmd.ExecuteScalar();
        }
    }
}
