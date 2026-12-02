using PapelariaApp.Model;

namespace PapelariaApp.Util
{
    /// <summary>Guarda o usuário que fez login durante a execução do sistema.</summary>
    public static class Sessao
    {
        public static Usuario UsuarioLogado { get; set; }
    }
}
