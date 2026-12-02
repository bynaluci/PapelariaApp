using MySql.Data.MySqlClient;
using PapelariaApp.Data;
using PapelariaApp.Model;

namespace PapelariaApp.DAO
{
    public class FornecedorDAO
    {
        public List<Fornecedor> Listar(string filtro = "")
        {
            const string sql = @"SELECT id_fornecedor, razao_social, cnpj, email, telefone, ativo
                                 FROM fornecedores
                                 WHERE razao_social LIKE @f OR cnpj LIKE @f OR email LIKE @f
                                 ORDER BY razao_social";
            var lista = new List<Fornecedor>();

            using var con = ConexaoMySQL.ObterConexao();
            con.Open();
            using var cmd = new MySqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@f", "%" + (filtro ?? "").Trim() + "%");
            using var rd = cmd.ExecuteReader();
            while (rd.Read())
            {
                lista.Add(new Fornecedor
                {
                    IdFornecedor = rd.GetInt32("id_fornecedor"),
                    RazaoSocial = rd.GetString("razao_social"),
                    Cnpj = rd.GetString("cnpj"),
                    Email = rd.TextoOuVazio("email"),
                    Telefone = rd.TextoOuVazio("telefone"),
                    Ativo = rd.GetBoolean("ativo")
                });
            }
            return lista;
        }

        public int Inserir(Fornecedor f)
        {
            const string sql = @"INSERT INTO fornecedores (razao_social, cnpj, email, telefone, ativo)
                                 VALUES (@razao, @cnpj, @email, @tel, @ativo)";
            using var con = ConexaoMySQL.ObterConexao();
            con.Open();
            using var cmd = new MySqlCommand(sql, con);
            AdicionarParametros(cmd, f);
            cmd.ExecuteNonQuery();
            return (int)cmd.LastInsertedId;
        }

        public void Atualizar(Fornecedor f)
        {
            const string sql = @"UPDATE fornecedores
                                 SET razao_social=@razao, cnpj=@cnpj, email=@email, telefone=@tel, ativo=@ativo
                                 WHERE id_fornecedor=@id";
            using var con = ConexaoMySQL.ObterConexao();
            con.Open();
            using var cmd = new MySqlCommand(sql, con);
            AdicionarParametros(cmd, f);
            cmd.Parameters.AddWithValue("@id", f.IdFornecedor);
            cmd.ExecuteNonQuery();
        }

        public void Excluir(int idFornecedor)
        {
            using var con = ConexaoMySQL.ObterConexao();
            con.Open();
            using var cmd = new MySqlCommand("DELETE FROM fornecedores WHERE id_fornecedor=@id", con);
            cmd.Parameters.AddWithValue("@id", idFornecedor);
            cmd.ExecuteNonQuery();
        }

        private static void AdicionarParametros(MySqlCommand cmd, Fornecedor f)
        {
            cmd.Parameters.AddWithValue("@razao", f.RazaoSocial);
            cmd.Parameters.AddWithValue("@cnpj", f.Cnpj);
            cmd.Parameters.AddWithValue("@email", ConexaoMySQL.ValorOuNulo(f.Email));
            cmd.Parameters.AddWithValue("@tel", ConexaoMySQL.ValorOuNulo(f.Telefone));
            cmd.Parameters.AddWithValue("@ativo", f.Ativo);
        }
    }
}
