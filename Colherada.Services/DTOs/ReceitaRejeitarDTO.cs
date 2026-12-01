using System.ComponentModel.DataAnnotations;

namespace Colherada.Services.DTOs
{
    public class ReceitaRejeitarDTO
    {
        [Required(ErrorMessage = "O motivo da rejeição é obrigatório.")]
        [StringLength(500, ErrorMessage = "O motivo não pode ultrapassar 500 caracteres.")]
        public string MotivoRejeicao { get; set; } = string.Empty;
    }
}
