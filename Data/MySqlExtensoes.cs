using MySql.Data.MySqlClient;

namespace PapelariaApp.Data
{
    public static class MySqlExtensoes
    {
        /// <summary>Lê uma coluna de texto que pode ser NULL, devolvendo "" quando for nula.</summary>
        public static string TextoOuVazio(this MySqlDataReader leitor, string coluna)
        {
            int posicao = leitor.GetOrdinal(coluna);
            return leitor.IsDBNull(posicao) ? "" : leitor.GetString(posicao);
        }
    }
}
