using System.ComponentModel.DataAnnotations;

namespace Colherada.Services.DTOs
{
    public class RegistoUtilizadorDTO
    {
        [Required(ErrorMessage = "O nome é obrigatório.")]
        [StringLength(100, ErrorMessage = "O nome não pode ultrapassar 100 caracteres.")]
        public string Nome { get; set; } = string.Empty;


        [Required(ErrorMessage = "O email é obrigatório.")]
        [EmailAddress(ErrorMessage = "Introduza um endereço de email válido.")]
        public string Email { get; set; } = string.Empty;


        [Required(ErrorMessage = "A palavra-passe é obrigatória.")]
        [StringLength(100, MinimumLength = 8,
            ErrorMessage = "A palavra-passe deve ter entre 8 e 100 caracteres.")]
        public string PalavraPasse { get; set; } = string.Empty;


        [Required(ErrorMessage = "A confirmação da palavra-passe é obrigatória.")]
        [Compare(nameof(PalavraPasse),
            ErrorMessage = "As palavras-passe não coincidem.")]
        public string ConfirmacaoPalavraPasse { get; set; } = string.Empty;
    }
}
