using System.ComponentModel.DataAnnotations;

namespace Colherada.Services.DTOs
{
    public class CategoriaDTO
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome da categoria é obrigatório.")]
        [StringLength(100, ErrorMessage = "O nome da categoria não pode ultrapassar 100 caracteres.")]
        public string Nome { get; set; } = string.Empty;

        public bool IsActive { get; set; }
    }
}