using MySql.Data.MySqlClient;
using PapelariaApp.Data;
using PapelariaApp.Model;

namespace PapelariaApp.DAO
{
    public class CategoriaDAO
    {
        public List<Categoria> Listar(string filtro = "")
        {
            const string sql = @"SELECT id_categoria, nome, descricao
                                 FROM categorias
                                 WHERE nome LIKE @f OR descricao LIKE @f
                                 ORDER BY nome";
            var lista = new List<Categoria>();

            using var con = ConexaoMySQL.ObterConexao();
            con.Open();
            using var cmd = new MySqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@f", "%" + (filtro ?? "").Trim() + "%");
            using var rd = cmd.ExecuteReader();
            while (rd.Read())
            {
                lista.Add(new Categoria
                {
                    IdCategoria = rd.GetInt32("id_categoria"),
                    Nome = rd.GetString("nome"),
                    Descricao = rd.TextoOuVazio("descricao")
                });
            }
            return lista;
        }

        public int Inserir(Categoria c)
        {
            const string sql = "INSERT INTO categorias (nome, descricao) VALUES (@nome, @desc)";
            using var con = ConexaoMySQL.ObterConexao();
            con.Open();
            using var cmd = new MySqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@nome", c.Nome);
            cmd.Parameters.AddWithValue("@desc", ConexaoMySQL.ValorOuNulo(c.Descricao));
            cmd.ExecuteNonQuery();
            return (int)cmd.LastInsertedId;
        }

        public void Atualizar(Categoria c)
        {
            const string sql = "UPDATE categorias SET nome=@nome, descricao=@desc WHERE id_categoria=@id";
            using var con = ConexaoMySQL.ObterConexao();
            con.Open();
            using var cmd = new MySqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@nome", c.Nome);
            cmd.Parameters.AddWithValue("@desc", ConexaoMySQL.ValorOuNulo(c.Descricao));
            cmd.Parameters.AddWithValue("@id", c.IdCategoria);
            cmd.ExecuteNonQuery();
        }

        public void Excluir(int idCategoria)
        {
            using var con = ConexaoMySQL.ObterConexao();
            con.Open();
            using var cmd = new MySqlCommand("DELETE FROM categorias WHERE id_categoria=@id", con);
            cmd.Parameters.AddWithValue("@id", idCategoria);
            cmd.ExecuteNonQuery();
        }
    }
}
