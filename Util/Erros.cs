using MySql.Data.MySqlClient;

namespace PapelariaApp.Util
{
    /// <summary>Tratamento central de exceções, com mensagens amigáveis para o usuário.</summary>
    public static class Erros
    {
        public static void Tratar(Exception ex, string contexto = "Erro")
        {
            string mensagem;

            if (ex is MySqlException erroMySql)
            {
                mensagem = erroMySql.Number switch
                {
                    1062 => "Já existe um registro com esse valor (campo único repetido, como CPF, CNPJ, login ou código de barras).",
                    1451 => "Este registro já está em uso em outras tabelas (por exemplo, vendas) e não pode ser excluído.\nSe for um produto, desmarque \"ativo\" em vez de excluir.",
                    1452 => "Referência inválida: o registro relacionado não existe.",
                    1042 or 1045 or 1049 => "Não foi possível conectar ao MySQL.\nConfira servidor, usuário e senha em Data/ConexaoMySQL.cs e se o script papelaria.sql foi executado.",
                    _ => "Erro de banco de dados: " + erroMySql.Message
                };
            }
            else if (ex is InvalidOperationException)
            {
                mensagem = ex.Message;
            }
            else
            {
                mensagem = "Erro inesperado: " + ex.Message;
            }

            MessageBox.Show(mensagem, contexto, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
