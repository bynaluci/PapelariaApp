using System.ComponentModel;

namespace PapelariaApp.Model
{
    public class Venda
    {
        public int IdVenda { get; set; }
        public DateTime DataVenda { get; set; }
        public string NomeCliente { get; set; } = "";
        public string NomeVendedor { get; set; } = "";
        public string FormaPagamento { get; set; } = "";
        public string Status { get; set; } = "CONCLUIDA";
        public decimal ValorTotal { get; set; }

        [Browsable(false)]
        public int? IdCliente { get; set; }       // null = consumidor final

        [Browsable(false)]
        public int IdUsuario { get; set; }

        [Browsable(false)]
        public List<ItemVenda> Itens { get; set; } = new List<ItemVenda>();

        /// <summary>Soma os subtotais dos itens e atualiza o valor total da venda.</summary>
        public void CalcularTotal() => ValorTotal = Itens.Sum(i => i.Subtotal);
    }
}
