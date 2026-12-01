namespace Colherada.Services.DTOs
{
    public class RespostaAutenticacaoDTO
    {
        public string Token { get; set; } = string.Empty;

        public DateTimeOffset DataExpiracao { get; set; }

        public string UtilizadorId { get; set; } = string.Empty;

        public string Nome { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public IList<string> Perfis { get; set; } = new List<string>();
    }
}
