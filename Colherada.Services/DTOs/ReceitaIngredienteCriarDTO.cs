using Colherada.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace Colherada.Services.DTOs
{
    public class ReceitaIngredienteCriarDTO
    {
        [Required(ErrorMessage = "O ingrediente é obrigatório.")]
        [Range(1, int.MaxValue,
            ErrorMessage = "Seleccione um ingrediente válido.")]
        public int IngredienteId { get; set; }

        [Required(ErrorMessage = "A quantidade é obrigatória.")]
        [Range(typeof(decimal), "0,01", "999999",
            ErrorMessage = "A quantidade deve estar entre 0,01 e 999999.")]
        public decimal Quantidade { get; set; }

        public UnidadeMedida Unidade { get; set; }
    }
}
