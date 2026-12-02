using MySql.Data.MySqlClient;
using PapelariaApp.Data;
using PapelariaApp.Model;

namespace PapelariaApp.DAO
{
    public class ClienteDAO
    {
        /// <summary>Lista clientes filtrando por nome, CPF ou e-mail (pesquisa de clientes).</summary>
        public List<Cliente> Listar(string filtro = "")
        {
            const string sql = @"SELECT id_cliente, nome, cpf, email, telefone, endereco, ativo
                                 FROM clientes
                                 WHERE nome LIKE @f OR cpf LIKE @f OR email LIKE @f
                                 ORDER BY nome";
            var lista = new List<Cliente>();

            using var con = ConexaoMySQL.ObterConexao();
            con.Open();
            using var cmd = new MySqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@f", "%" + (filtro ?? "").Trim() + "%");
            using var rd = cmd.ExecuteReader();
            while (rd.Read())
            {
                lista.Add(new Cliente
                {
                    IdCliente = rd.GetInt32("id_cliente"),
                    Nome = rd.GetString("nome"),
                    Cpf = rd.GetString("cpf"),
                    Email = rd.TextoOuVazio("email"),
                    Telefone = rd.TextoOuVazio("telefone"),
                    Endereco = rd.TextoOuVazio("endereco"),
                    Ativo = rd.GetBoolean("ativo")
                });
            }
            return lista;
        }

        public int Inserir(Cliente c)
        {
            const string sql = @"INSERT INTO clientes (nome, cpf, email, telefone, endereco, ativo)
                                 VALUES (@nome, @cpf, @email, @tel, @end, @ativo)";
            using var con = ConexaoMySQL.ObterConexao();
            con.Open();
            using var cmd = new MySqlCommand(sql, con);
            AdicionarParametros(cmd, c);
            cmd.ExecuteNonQuery();
            return (int)cmd.LastInsertedId;
        }

        public void Atualizar(Cliente c)
        {
            const string sql = @"UPDATE clientes
                                 SET nome=@nome, cpf=@cpf, email=@email, telefone=@tel, endereco=@end, ativo=@ativo
                                 WHERE id_cliente=@id";
            using var con = ConexaoMySQL.ObterConexao();
            con.Open();
            using var cmd = new MySqlCommand(sql, con);
            AdicionarParametros(cmd, c);
            cmd.Parameters.AddWithValue("@id", c.IdCliente);
            cmd.ExecuteNonQuery();
        }

        public void Excluir(int idCliente)
        {
            using var con = ConexaoMySQL.ObterConexao();
            con.Open();
            using var cmd = new MySqlCommand("DELETE FROM clientes WHERE id_cliente=@id", con);
            cmd.Parameters.AddWithValue("@id", idCliente);
            cmd.ExecuteNonQuery();
        }

        private static void AdicionarParametros(MySqlCommand cmd, Cliente c)
        {
            cmd.Parameters.AddWithValue("@nome", c.Nome);
            cmd.Parameters.AddWithValue("@cpf", c.Cpf);
            cmd.Parameters.AddWithValue("@email", ConexaoMySQL.ValorOuNulo(c.Email));
            cmd.Parameters.AddWithValue("@tel", ConexaoMySQL.ValorOuNulo(c.Telefone));
            cmd.Parameters.AddWithValue("@end", ConexaoMySQL.ValorOuNulo(c.Endereco));
            cmd.Parameters.AddWithValue("@ativo", c.Ativo);
        }
    }
}
