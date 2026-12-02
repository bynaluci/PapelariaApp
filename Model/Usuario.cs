namespace PapelariaApp.Model
{
    public class Usuario
    {
        public int IdUsuario { get; set; }
        public string Nome { get; set; } = "";
        public string Login { get; set; } = "";
        public string Perfil { get; set; } = "VENDEDOR";   // ADMIN, VENDEDOR ou ESTOQUISTA
        public bool Ativo { get; set; } = true;
    }
}
