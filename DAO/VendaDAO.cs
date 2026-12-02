using MySql.Data.MySqlClient;
using PapelariaApp.Data;
using PapelariaApp.Model;

namespace PapelariaApp.DAO
{
    public class VendaDAO
    {
        /// <summary>
        /// Registra a venda em uma única transação: cabeçalho, itens, baixa automática no estoque
        /// e movimentação de saída. Se qualquer passo falhar, tudo é desfeito (rollback).
        /// Retorna o número da venda.
        /// </summary>
        public int Registrar(Venda venda)
        {
            if (venda.Itens == null || venda.Itens.Count == 0)
                throw new InvalidOperationException("A venda precisa ter pelo menos um item.");

            venda.CalcularTotal();

            using var con = ConexaoMySQL.ObterConexao();
            con.Open();
            using var tx = con.BeginTransaction();
            try
            {
                long idVenda;

                // 1) Cabeçalho da venda
                using (var cmd = new MySqlCommand(
                    @"INSERT INTO vendas (id_cliente, id_usuario, forma_pagamento, valor_total)
                      VALUES (@cli, @usu, @pag, @total)", con, tx))
                {
                    cmd.Parameters.AddWithValue("@cli", (object)venda.IdCliente ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@usu", venda.IdUsuario);
                    cmd.Parameters.AddWithValue("@pag", venda.FormaPagamento);
                    cmd.Parameters.AddWithValue("@total", venda.ValorTotal);
                    cmd.ExecuteNonQuery();
                    idVenda = cmd.LastInsertedId;
                }

                foreach (var item in venda.Itens)
                {
                    // 2) Item da venda (N:N venda <-> produto)
                    using (var cmdItem = new MySqlCommand(
                        @"INSERT INTO itens_venda (id_venda, id_produto, quantidade, preco_unitario, subtotal)
                          VALUES (@v, @p, @q, @preco, @sub)", con, tx))
                    {
                        cmdItem.Parameters.AddWithValue("@v", idVenda);
                        cmdItem.Parameters.AddWithValue("@p", item.IdProduto);
                        cmdItem.Parameters.AddWithValue("@q", item.Quantidade);
                        cmdItem.Parameters.AddWithValue("@preco", item.PrecoUnitario);
                        cmdItem.Parameters.AddWithValue("@sub", item.Subtotal);
                        cmdItem.ExecuteNonQuery();
                    }

                    // 3) Baixa automática no estoque (só se houver saldo suficiente)
                    using (var cmdBaixa = new MySqlCommand(
                        @"UPDATE estoque SET quantidade_atual = quantidade_atual - @q
                          WHERE id_produto = @p AND quantidade_atual >= @q", con, tx))
                    {
                        cmdBaixa.Parameters.AddWithValue("@p", item.IdProduto);
                        cmdBaixa.Parameters.AddWithValue("@q", item.Quantidade);
                        if (cmdBaixa.ExecuteNonQuery() == 0)
                            throw new InvalidOperationException(
                                $"Estoque insuficiente para o produto \"{item.NomeProduto}\".");
                    }

                    // 4) Registro da movimentação de saída
                    using (var cmdMov = new MySqlCommand(
                        @"INSERT INTO movimentacoes_estoque (id_produto, id_usuario, tipo, quantidade, motivo)
                          VALUES (@p, @u, 'SAIDA', @q, @motivo)", con, tx))
                    {
                        cmdMov.Parameters.AddWithValue("@p", item.IdProduto);
                        cmdMov.Parameters.AddWithValue("@u", venda.IdUsuario);
                        cmdMov.Parameters.AddWithValue("@q", item.Quantidade);
                        cmdMov.Parameters.AddWithValue("@motivo", "Venda #" + idVenda);
                        cmdMov.ExecuteNonQuery();
                    }
                }

                tx.Commit();
                return (int)idVenda;
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        /// <summary>Histórico de vendas no período (usa a view vw_historico_vendas). "fim" é exclusivo.</summary>
        public List<Venda> ListarHistorico(DateTime inicio, DateTime fim)
        {
            const string sql = @"SELECT id_venda, data_venda, cliente, vendedor, forma_pagamento, status, valor_total
                                 FROM vw_historico_vendas
                                 WHERE data_venda >= @ini AND data_venda < @fim
                                 ORDER BY data_venda DESC";
            var lista = new List<Venda>();

            using var con = ConexaoMySQL.ObterConexao();
            con.Open();
            using var cmd = new MySqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@ini", inicio);
            cmd.Parameters.AddWithValue("@fim", fim);
            using var rd = cmd.ExecuteReader();
            while (rd.Read())
            {
                lista.Add(new Venda
                {
                    IdVenda = rd.GetInt32("id_venda"),
                    DataVenda = rd.GetDateTime("data_venda"),
                    NomeCliente = rd.GetString("cliente"),
                    NomeVendedor = rd.GetString("vendedor"),
                    FormaPagamento = rd.GetString("forma_pagamento"),
                    Status = rd.GetString("status"),
                    ValorTotal = rd.GetDecimal("valor_total")
                });
            }
            return lista;
        }

        public List<ItemVenda> ListarItens(int idVenda)
        {
            const string sql = @"SELECT iv.id_produto, p.nome, iv.quantidade, iv.preco_unitario
                                 FROM itens_venda iv
                                 JOIN produtos p ON p.id_produto = iv.id_produto
                                 WHERE iv.id_venda = @v
                                 ORDER BY p.nome";
            var lista = new List<ItemVenda>();

            using var con = ConexaoMySQL.ObterConexao();
            con.Open();
            using var cmd = new MySqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@v", idVenda);
            using var rd = cmd.ExecuteReader();
            while (rd.Read())
            {
                lista.Add(new ItemVenda
                {
                    IdProduto = rd.GetInt32("id_produto"),
                    NomeProduto = rd.GetString("nome"),
                    Quantidade = rd.GetInt32("quantidade"),
                    PrecoUnitario = rd.GetDecimal("preco_unitario")
                });
            }
            return lista;
        }
    }
}
