namespace PapelariaApp.Model
{
    public class Cliente
    {
        public int IdCliente { get; set; }
        public string Nome { get; set; } = "";
        public string Cpf { get; set; } = "";
        public string Email { get; set; } = "";
        public string Telefone { get; set; } = "";
        public string Endereco { get; set; } = "";
        public bool Ativo { get; set; } = true;

        public override string ToString() => Nome;
    }
}
