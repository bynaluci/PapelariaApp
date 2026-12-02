using System.ComponentModel;

namespace PapelariaApp.Model
{
    public class Produto
    {
        public int IdProduto { get; set; }
        public string Nome { get; set; } = "";
        public string CodigoBarras { get; set; } = "";

        [Browsable(false)]
        public int IdCategoria { get; set; }

        public string NomeCategoria { get; set; } = "";
        public decimal PrecoCusto { get; set; }
        public decimal PrecoVenda { get; set; }
        public int EstoqueMinimo { get; set; }
        public bool Ativo { get; set; } = true;
        public int QuantidadeAtual { get; set; }

        /// <summary>Maior desconto (%) de uma promoção ativa hoje para este produto.</summary>
        [Browsable(false)]
        public decimal DescontoPromocional { get; set; }

        /// <summary>Preço de venda já com o desconto da promoção (se houver).</summary>
        [Browsable(false)]
        public decimal PrecoFinal => Math.Round(PrecoVenda * (1 - DescontoPromocional / 100m), 2);

        /// <summary>Texto exibido na lista de produtos da tela de venda.</summary>
        [Browsable(false)]
        public string Descricao =>
            $"{Nome} - {PrecoFinal:C2} (estoque: {QuantidadeAtual})" +
            (DescontoPromocional > 0 ? $" [promoção -{DescontoPromocional:0.##}%]" : "");
    }
}
