using System.ComponentModel;

namespace PapelariaApp.Model
{
    public class MovimentacaoEstoque
    {
        public int IdMovimentacao { get; set; }

        [Browsable(false)]
        public int IdProduto { get; set; }

        public string NomeProduto { get; set; } = "";
        public string Tipo { get; set; } = "ENTRADA";   // ENTRADA ou SAIDA
        public int Quantidade { get; set; }
        public string Motivo { get; set; } = "";

        [Browsable(false)]
        public int IdUsuario { get; set; }

        public string NomeUsuario { get; set; } = "";
        public DateTime DataMovimentacao { get; set; }
    }
}
