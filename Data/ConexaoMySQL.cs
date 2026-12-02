using MySql.Data.MySqlClient;

namespace PapelariaApp.Data
{
    /// <summary>
    /// Classe de conexão com o MySQL. Ajuste os dados abaixo conforme o seu ambiente.
    /// </summary>
    public static class ConexaoMySQL
    {
        private const string Servidor = "localhost";
        private const string Porta = "3306";
        private const string Banco = "papelaria";
        private const string UsuarioBanco = "root";
        private const string SenhaBanco = "SUA-SENHA-AQUI"; // Substitua pela sua senha do MySQL
        public static string StringConexao =>
            $"Server={Servidor};Port={Porta};Database={Banco};Uid={UsuarioBanco};Pwd={SenhaBanco};" +
            "CharSet=utf8mb4;SslMode=Disabled;AllowPublicKeyRetrieval=True;";

        public static MySqlConnection ObterConexao() => new MySqlConnection(StringConexao);

        /// <summary>Converte texto vazio em NULL para gravar no banco.</summary>
        public static object ValorOuNulo(string texto) =>
            string.IsNullOrWhiteSpace(texto) ? DBNull.Value : texto.Trim();
    }
}
