using System.ComponentModel.DataAnnotations;
using Colherada.Models.Enums;

namespace Colherada.Services.DTOs
{
    public class ReceitaPesquisaDTO
    {
        public string? Nome { get; set; }

        [Range(1, int.MaxValue,
            ErrorMessage = "O ID da categoria é inválido.")]
        public int? CategoriaId { get; set; }

        public Dificuldade? Dificuldade { get; set; }

        [Range(1, int.MaxValue,
            ErrorMessage = "A duração máxima deve ser superior a zero.")]
        public int? DuracaoMaxima { get; set; }
    }
}