namespace Colherada.Services.DTOs
{
    public class ComentarioDTO
    {
        public int Id { get; set; }

        public string Texto { get; set; } = string.Empty;

        public DateTimeOffset DataPublicacao { get; set; }

        public string UtilizadorId { get; set; } = string.Empty;

        public int ReceitaId { get; set; }
    }
}
