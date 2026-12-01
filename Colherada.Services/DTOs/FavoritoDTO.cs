namespace Colherada.Services.DTOs
{
    public class FavoritoDTO
    {
        public int Id { get; set; }

        public string UtilizadorId { get; set; } = string.Empty;

        public int ReceitaId { get; set; }

        public DateTimeOffset DataAdicionado { get; set; }
    }
}
