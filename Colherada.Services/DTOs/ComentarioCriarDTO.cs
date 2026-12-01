using System.ComponentModel.DataAnnotations;

namespace Colherada.Services.DTOs
{
    public class ComentarioCriarDTO
    {
        [Required(ErrorMessage = "O comentário é obrigatório.")]
        [StringLength(500, MinimumLength = 2,
            ErrorMessage = "O comentário deve ter entre 2 e 500 caracteres.")]
        public string Texto { get; set; } = string.Empty;

        [Range(1, int.MaxValue,
            ErrorMessage = "O ID da receita é inválido.")]
        public int ReceitaId { get; set; }
    }
}
