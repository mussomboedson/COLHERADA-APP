using Colherada.Models.Enums;

namespace Colherada.Services.DTOs
{
    public class ReceitaIngredienteDTO
    {
        public int IngredienteId { get; set; }

        public string NomeIngrediente { get; set; } = string.Empty;

        public decimal Quantidade { get; set; }

        public UnidadeMedida Unidade { get; set; }
    }
}
