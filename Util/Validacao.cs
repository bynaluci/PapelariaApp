using System.Net.Mail;

namespace PapelariaApp.Util
{
    public static class Validacao
    {
        public static void Aviso(string mensagem)
        {
            MessageBox.Show(mensagem, "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static bool Obrigatorio(string valor, string campo)
        {
            if (string.IsNullOrWhiteSpace(valor))
            {
                Aviso($"O campo \"{campo}\" é obrigatório.");
                return false;
            }
            return true;
        }

        /// <summary>Mantém somente os dígitos de um texto (útil para CPF/CNPJ).</summary>
        public static string Digitos(string valor) =>
            new string((valor ?? "").Where(char.IsDigit).ToArray());

        public static bool TamanhoDigitos(string valor, int tamanho, string campo)
        {
            if (Digitos(valor).Length != tamanho)
            {
                Aviso($"O campo \"{campo}\" deve ter {tamanho} dígitos.");
                return false;
            }
            return true;
        }

        /// <summary>E-mail é opcional: vazio é aceito; preenchido precisa ser válido.</summary>
        public static bool Email(string valor)
        {
            if (string.IsNullOrWhiteSpace(valor)) return true;
            if (MailAddress.TryCreate(valor.Trim(), out _)) return true;
            Aviso("O e-mail informado é inválido.");
            return false;
        }
    }
}
