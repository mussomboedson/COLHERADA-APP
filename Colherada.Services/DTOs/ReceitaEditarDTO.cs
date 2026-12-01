using System.ComponentModel.DataAnnotations;
using Colherada.Models.Enums;

namespace Colherada.Services.DTOs
{
    public class ReceitaEditarDTO
    {
        [Required(ErrorMessage = "O nome da receita é obrigatório.")]
        [StringLength(100, ErrorMessage = "O nome não pode ultrapassar 100 caracteres.")]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "A descrição é obrigatória.")]
        [StringLength(500, ErrorMessage = "A descrição não pode ultrapassar 500 caracteres.")]
        public string Descricao { get; set; } = string.Empty;

        [Url(ErrorMessage = "Introduza um endereço de imagem válido.")]
        public string? ImagemUrl { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "A duração deve ser superior a zero.")]
        public int Duracao { get; set; }

        public Dificuldade Dificuldade { get; set; }

        [Required(ErrorMessage = "O modo de preparação é obrigatório.")]
        [StringLength(3000, ErrorMessage = "O modo de preparação não pode ultrapassar 3000 caracteres.")]
        public string ModoPreparacao { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "Seleccione uma categoria válida.")]
        public int CategoriaId { get; set; }

        [Required(ErrorMessage = "A receita deve conter pelo menos um ingrediente.")]
        [MinLength(1, ErrorMessage = "Adicione pelo menos um ingrediente.")]
        public List<ReceitaIngredienteCriarDTO> Ingredientes { get; set; } = new();
    }
}
