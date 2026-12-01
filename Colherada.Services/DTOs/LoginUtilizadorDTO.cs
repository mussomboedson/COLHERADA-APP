using System.ComponentModel.DataAnnotations;

namespace Colherada.Services.DTOs
{
    public class LoginUtilizadorDTO
    {
        [Required(ErrorMessage = "O email é obrigatório.")]
        [EmailAddress(ErrorMessage = "Introduza um email válido.")]
        public string Email { get; set; } = string.Empty;


        [Required(ErrorMessage = "A palavra-passe é obrigatória.")]
        public string PalavraPasse { get; set; } = string.Empty;
    }
}
