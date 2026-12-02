using MySql.Data.MySqlClient;
using PapelariaApp.Data;
using PapelariaApp.Model;

namespace PapelariaApp.DAO
{
    public class ProdutoDAO
    {
        // Consulta base: produto + categoria + quantidade em estoque + maior desconto de promoção ativa hoje
        private const string SelectBase = @"
            SELECT p.id_produto, p.nome, p.codigo_barras, p.id_categoria, c.nome AS categoria,
                   p.preco_custo, p.preco_venda, p.estoque_minimo, p.ativo,
                   COALESCE(e.quantidade_atual, 0) AS quantidade_atual,
                   COALESCE((SELECT MAX(pr.desconto_percentual)
                             FROM promocao_produto pp
                             JOIN promocoes pr ON pr.id_promocao = pp.id_promocao
                             WHERE pp.id_produto = p.id_produto
                               AND pr.ativa = 1
                               AND CURDATE() BETWEEN pr.data_inicio AND pr.data_fim), 0) AS desconto
            FROM produtos p
            JOIN categorias c ON c.id_categoria = p.id_categoria
            LEFT JOIN estoque e ON e.id_produto = p.id_produto ";

        /// <summary>Pesquisa de produtos por nome/código de barras, com filtro opcional por categoria (0 = todas).</summary>
        public List<Produto> Listar(string filtro = "", int idCategoria = 0)
        {
            string sql = SelectBase +
                @"WHERE (p.nome LIKE @f OR p.codigo_barras LIKE @f)
                    AND (@cat = 0 OR p.id_categoria = @cat)
                  ORDER BY p.nome";
            return Consultar(sql, filtro, idCategoria);
        }

        /// <summary>Produtos ativos e com estoque disponível, para a tela de venda.</summary>
        public List<Produto> ListarParaVenda(string filtro = "")
        {
            string sql = SelectBase +
                @"WHERE p.ativo = 1
                    AND COALESCE(e.quantidade_atual, 0) > 0
                    AND (p.nome LIKE @f OR p.codigo_barras LIKE @f)
                    AND (@cat = 0 OR p.id_categoria = @cat)
                  ORDER BY p.nome";
            return Consultar(sql, filtro, 0);
        }

        /// <summary>Posição de estoque dos produtos ativos; opcionalmente só os que estão com estoque baixo.</summary>
        public List<Produto> ListarPosicaoEstoque(bool somenteBaixo)
        {
            string sql = SelectBase +
                @"WHERE p.ativo = 1
                    AND (p.nome LIKE @f OR p.codigo_barras LIKE @f)
                    AND (@cat = 0 OR p.id_categoria = @cat)" +
                (somenteBaixo ? " AND COALESCE(e.quantidade_atual, 0) <= p.estoque_minimo" : "") +
                " ORDER BY p.nome";
            return Consultar(sql, "", 0);
        }

        /// <summary>Insere o produto e cria a linha de estoque zerada, tudo na mesma transação.</summary>
        public int Inserir(Produto p)
        {
            const string sqlProduto = @"INSERT INTO produtos
                    (nome, codigo_barras, id_categoria, preco_custo, preco_venda, estoque_minimo, ativo)
                    VALUES (@nome, @codigo, @cat, @custo, @venda, @minimo, @ativo)";

            using var con = ConexaoMySQL.ObterConexao();
            con.Open();
            using var tx = con.BeginTransaction();
            try
            {
                int id;
                using (var cmd = new MySqlCommand(sqlProduto, con, tx))
                {
                    AdicionarParametros(cmd, p);
                    cmd.ExecuteNonQuery();
                    id = (int)cmd.LastInsertedId;
                }

                using (var cmdEstoque = new MySqlCommand(
                    "INSERT INTO estoque (id_produto, quantidade_atual) VALUES (@id, 0)", con, tx))
                {
                    cmdEstoque.Parameters.AddWithValue("@id", id);
                    cmdEstoque.ExecuteNonQuery();
                }

                tx.Commit();
                return id;
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        public void Atualizar(Produto p)
        {
            const string sql = @"UPDATE produtos
                                 SET nome=@nome, codigo_barras=@codigo, id_categoria=@cat,
                                     preco_custo=@custo, preco_venda=@venda,
                                     estoque_minimo=@minimo, ativo=@ativo
                                 WHERE id_produto=@id";
            using var con = ConexaoMySQL.ObterConexao();
            con.Open();
            using var cmd = new MySqlCommand(sql, con);
            AdicionarParametros(cmd, p);
            cmd.Parameters.AddWithValue("@id", p.IdProduto);
            cmd.ExecuteNonQuery();
        }

        public void Excluir(int idProduto)
        {
            using var con = ConexaoMySQL.ObterConexao();
            con.Open();
            using var cmd = new MySqlCommand("DELETE FROM produtos WHERE id_produto=@id", con);
            cmd.Parameters.AddWithValue("@id", idProduto);
            cmd.ExecuteNonQuery();
        }

        private static List<Produto> Consultar(string sql, string filtro, int idCategoria)
        {
            var lista = new List<Produto>();

            using var con = ConexaoMySQL.ObterConexao();
            con.Open();
            using var cmd = new MySqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@f", "%" + (filtro ?? "").Trim() + "%");
            cmd.Parameters.AddWithValue("@cat", idCategoria);
            using var rd = cmd.ExecuteReader();
            while (rd.Read())
            {
                lista.Add(new Produto
                {
                    IdProduto = rd.GetInt32("id_produto"),
                    Nome = rd.GetString("nome"),
                    CodigoBarras = rd.GetString("codigo_barras"),
                    IdCategoria = rd.GetInt32("id_categoria"),
                    NomeCategoria = rd.GetString("categoria"),
                    PrecoCusto = rd.GetDecimal("preco_custo"),
                    PrecoVenda = rd.GetDecimal("preco_venda"),
                    EstoqueMinimo = rd.GetInt32("estoque_minimo"),
                    Ativo = rd.GetBoolean("ativo"),
                    QuantidadeAtual = rd.GetInt32("quantidade_atual"),
                    DescontoPromocional = rd.GetDecimal("desconto")
                });
            }
            return lista;
        }

        private static void AdicionarParametros(MySqlCommand cmd, Produto p)
        {
            cmd.Parameters.AddWithValue("@nome", p.Nome);
            cmd.Parameters.AddWithValue("@codigo", p.CodigoBarras);
            cmd.Parameters.AddWithValue("@cat", p.IdCategoria);
            cmd.Parameters.AddWithValue("@custo", p.PrecoCusto);
            cmd.Parameters.AddWithValue("@venda", p.PrecoVenda);
            cmd.Parameters.AddWithValue("@minimo", p.EstoqueMinimo);
            cmd.Parameters.AddWithValue("@ativo", p.Ativo);
        }
    }
}
