using MySql.Data.MySqlClient;
using PapelariaApp.Data;
using PapelariaApp.Model;

namespace PapelariaApp.DAO
{
    public class UsuarioDAO
    {
        /// <summary>
        /// Valida login e senha (já em hash SHA-256). Retorna o usuário ou null se inválido/inativo.
        /// </summary>
        public Usuario Autenticar(string login, string senhaHash)
        {
            const string sql = @"SELECT id_usuario, nome, login, perfil, ativo
                                 FROM usuarios
                                 WHERE login = @login AND senha_hash = @senha AND ativo = 1";
            using var con = ConexaoMySQL.ObterConexao();
            con.Open();
            using var cmd = new MySqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@login", login);
            cmd.Parameters.AddWithValue("@senha", senhaHash);
            using var rd = cmd.ExecuteReader();
            if (!rd.Read()) return null;

            return new Usuario
            {
                IdUsuario = rd.GetInt32("id_usuario"),
                Nome = rd.GetString("nome"),
                Login = rd.GetString("login"),
                Perfil = rd.GetString("perfil"),
                Ativo = rd.GetBoolean("ativo")
            };
        }

        public List<Usuario> Listar(string filtro = "")
        {
            const string sql = @"SELECT id_usuario, nome, login, perfil, ativo
                                 FROM usuarios
                                 WHERE nome LIKE @f OR login LIKE @f
                                 ORDER BY nome";
            var lista = new List<Usuario>();

            using var con = ConexaoMySQL.ObterConexao();
            con.Open();
            using var cmd = new MySqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@f", "%" + (filtro ?? "").Trim() + "%");
            using var rd = cmd.ExecuteReader();
            while (rd.Read())
            {
                lista.Add(new Usuario
                {
                    IdUsuario = rd.GetInt32("id_usuario"),
                    Nome = rd.GetString("nome"),
                    Login = rd.GetString("login"),
                    Perfil = rd.GetString("perfil"),
                    Ativo = rd.GetBoolean("ativo")
                });
            }
            return lista;
        }

        public int Inserir(Usuario u, string senhaHash)
        {
            const string sql = @"INSERT INTO usuarios (nome, login, senha_hash, perfil, ativo)
                                 VALUES (@nome, @login, @senha, @perfil, @ativo)";
            using var con = ConexaoMySQL.ObterConexao();
            con.Open();
            using var cmd = new MySqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@nome", u.Nome);
            cmd.Parameters.AddWithValue("@login", u.Login);
            cmd.Parameters.AddWithValue("@senha", senhaHash);
            cmd.Parameters.AddWithValue("@perfil", u.Perfil);
            cmd.Parameters.AddWithValue("@ativo", u.Ativo);
            cmd.ExecuteNonQuery();
            return (int)cmd.LastInsertedId;
        }

        /// <summary>Atualiza o usuário. Se novaSenhaHash for null/vazio, mantém a senha atual.</summary>
        public void Atualizar(Usuario u, string novaSenhaHash)
        {
            bool trocaSenha = !string.IsNullOrEmpty(novaSenhaHash);
            string sql = trocaSenha
                ? "UPDATE usuarios SET nome=@nome, login=@login, senha_hash=@senha, perfil=@perfil, ativo=@ativo WHERE id_usuario=@id"
                : "UPDATE usuarios SET nome=@nome, login=@login, perfil=@perfil, ativo=@ativo WHERE id_usuario=@id";

            using var con = ConexaoMySQL.ObterConexao();
            con.Open();
            using var cmd = new MySqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@nome", u.Nome);
            cmd.Parameters.AddWithValue("@login", u.Login);
            if (trocaSenha) cmd.Parameters.AddWithValue("@senha", novaSenhaHash);
            cmd.Parameters.AddWithValue("@perfil", u.Perfil);
            cmd.Parameters.AddWithValue("@ativo", u.Ativo);
            cmd.Parameters.AddWithValue("@id", u.IdUsuario);
            cmd.ExecuteNonQuery();
        }

        public void Excluir(int idUsuario)
        {
            using var con = ConexaoMySQL.ObterConexao();
            con.Open();
            using var cmd = new MySqlCommand("DELETE FROM usuarios WHERE id_usuario=@id", con);
            cmd.Parameters.AddWithValue("@id", idUsuario);
            cmd.ExecuteNonQuery();
        }
    }
}
