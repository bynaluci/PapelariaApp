using System.ComponentModel;

namespace PapelariaApp.Model
{
    public class ItemVenda
    {
        [Browsable(false)]
        public int IdProduto { get; set; }

        public string NomeProduto { get; set; } = "";
        public int Quantidade { get; set; }

        /// <summary>Preço no momento da venda (fica gravado como histórico).</summary>
        public decimal PrecoUnitario { get; set; }

        /// <summary>Cálculo automático: quantidade x preço unitário.</summary>
        public decimal Subtotal => Math.Round(Quantidade * PrecoUnitario, 2);
    }
}
