using System.ComponentModel.DataAnnotations;

namespace Colherada.Services.DTOs
{
    public class FavoritoCriarDTO
    {
        [Range(1, int.MaxValue,
            ErrorMessage = "O ID da receita é inválido.")]
        public int ReceitaId { get; set; }
    }
}
