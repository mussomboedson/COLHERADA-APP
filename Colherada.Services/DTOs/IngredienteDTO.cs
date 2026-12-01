using System.ComponentModel.DataAnnotations;

namespace Colherada.Services.DTOs
{
    public class IngredienteDTO
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome do ingrediente é obrigatório.")]
        [StringLength(100, ErrorMessage = "O nome do ingrediente não pode ultrapassar 100 caracteres.")]
        public string Nome { get; set; } = string.Empty;

        public bool IsActive { get; set; }
    }
}