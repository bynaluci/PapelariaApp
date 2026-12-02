using MySql.Data.MySqlClient;
using PapelariaApp.Data;
using PapelariaApp.Model;

namespace PapelariaApp.DAO
{
    public class EstoqueDAO
    {
        /// <summary>
        /// Registra uma entrada ou saída: atualiza a quantidade em estoque e grava a movimentação
        /// na mesma transação. Saída maior que o saldo é recusada.
        /// </summary>
        public void RegistrarMovimentacao(MovimentacaoEstoque m)
        {
            using var con = ConexaoMySQL.ObterConexao();
            con.Open();
            using var tx = con.BeginTransaction();
            try
            {
                if (m.Tipo == "ENTRADA")
                {
                    using var cmdEntrada = new MySqlCommand(
                        @"INSERT INTO estoque (id_produto, quantidade_atual) VALUES (@p, @q)
                          ON DUPLICATE KEY UPDATE quantidade_atual = quantidade_atual + @q", con, tx);
                    cmdEntrada.Parameters.AddWithValue("@p", m.IdProduto);
                    cmdEntrada.Parameters.AddWithValue("@q", m.Quantidade);
                    cmdEntrada.ExecuteNonQuery();
                }
                else
                {
                    using var cmdSaida = new MySqlCommand(
                        @"UPDATE estoque SET quantidade_atual = quantidade_atual - @q
                          WHERE id_produto = @p AND quantidade_atual >= @q", con, tx);
                    cmdSaida.Parameters.AddWithValue("@p", m.IdProduto);
                    cmdSaida.Parameters.AddWithValue("@q", m.Quantidade);
                    if (cmdSaida.ExecuteNonQuery() == 0)
                        throw new InvalidOperationException("Estoque insuficiente para registrar esta saída.");
                }

                using (var cmdMov = new MySqlCommand(
                    @"INSERT INTO movimentacoes_estoque (id_produto, id_usuario, tipo, quantidade, motivo)
                      VALUES (@p, @u, @tipo, @q, @motivo)", con, tx))
                {
                    cmdMov.Parameters.AddWithValue("@p", m.IdProduto);
                    cmdMov.Parameters.AddWithValue("@u", m.IdUsuario);
                    cmdMov.Parameters.AddWithValue("@tipo", m.Tipo);
                    cmdMov.Parameters.AddWithValue("@q", m.Quantidade);
                    cmdMov.Parameters.AddWithValue("@motivo", ConexaoMySQL.ValorOuNulo(m.Motivo));
                    cmdMov.ExecuteNonQuery();
                }

                tx.Commit();
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        /// <summary>Últimas movimentações de estoque (mais recentes primeiro).</summary>
        public List<MovimentacaoEstoque> ListarMovimentacoes(int limite = 200)
        {
            const string sql = @"SELECT m.id_movimentacao, m.id_produto, p.nome AS produto,
                                        m.id_usuario, u.nome AS usuario,
                                        m.tipo, m.quantidade, m.motivo, m.data_movimentacao
                                 FROM movimentacoes_estoque m
                                 JOIN produtos p ON p.id_produto = m.id_produto
                                 JOIN usuarios u ON u.id_usuario = m.id_usuario
                                 ORDER BY m.data_movimentacao DESC, m.id_movimentacao DESC
                                 LIMIT @limite";
            var lista = new List<MovimentacaoEstoque>();

            using var con = ConexaoMySQL.ObterConexao();
            con.Open();
            using var cmd = new MySqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@limite", limite);
            using var rd = cmd.ExecuteReader();
            while (rd.Read())
            {
                lista.Add(new MovimentacaoEstoque
                {
                    IdMovimentacao = rd.GetInt32("id_movimentacao"),
                    IdProduto = rd.GetInt32("id_produto"),
                    NomeProduto = rd.GetString("produto"),
                    IdUsuario = rd.GetInt32("id_usuario"),
                    NomeUsuario = rd.GetString("usuario"),
                    Tipo = rd.GetString("tipo"),
                    Quantidade = rd.GetInt32("quantidade"),
                    Motivo = rd.TextoOuVazio("motivo"),
                    DataMovimentacao = rd.GetDateTime("data_movimentacao")
                });
            }
            return lista;
        }
    }
}
