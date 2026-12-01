namespace Colherada.Services.DTOs
{
    public class ClassificacaoDTO
    {
        public int Id { get; set; }

        public int Valor { get; set; }

        public DateTimeOffset DataClassificacao { get; set; }

        public string UtilizadorId { get; set; } = string.Empty;

        public int ReceitaId { get; set; }
    }
}
