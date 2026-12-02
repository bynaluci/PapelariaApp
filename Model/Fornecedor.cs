namespace PapelariaApp.Model
{
    public class Fornecedor
    {
        public int IdFornecedor { get; set; }
        public string RazaoSocial { get; set; } = "";
        public string Cnpj { get; set; } = "";
        public string Email { get; set; } = "";
        public string Telefone { get; set; } = "";
        public bool Ativo { get; set; } = true;

        public override string ToString() => RazaoSocial;
    }
}
