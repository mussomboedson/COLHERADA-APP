using System.ComponentModel.DataAnnotations;

namespace Colherada.Services.DTOs
{
    public class ClassificacaoCriarDTO
    {
        [Range(1, 5, ErrorMessage = "A classificação deve estar entre 1 e 5.")]
        public int Valor { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "O ID da receita é inválido.")]
        public int ReceitaId { get; set; }
    }
}
