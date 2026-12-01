
using Colherada.Models.Enums;

namespace Colherada.Services.DTOs
{
    public class ReceitaDTO
    {
        public int Id { get; set; }

        public string Nome { get; set; } = string.Empty;

        public string Descricao { get; set; } = string.Empty;

        public string? ImagemUrl { get; set; }

        public int Duracao { get; set; }

        public Dificuldade Dificuldade { get; set; }

        public string ModoPreparacao { get; set; } = string.Empty;

        public EstadoReceita Estado { get; set; }

        public DateTimeOffset DataSubmissao { get; set; }

        public string? MotivoRejeicao { get; set; }

        public string AutorId { get; set; } = string.Empty;

        public int CategoriaId { get; set; }

        public string NomeCategoria { get; set; } = string.Empty;

        public List<ReceitaIngredienteDTO> Ingredientes { get; set; } = new();
    }
}

