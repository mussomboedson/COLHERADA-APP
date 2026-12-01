using Colherada.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace Colherada.Models.Entidades
{
    public class ReceitaIngrediente
    {
        public int Id { get; set; }

        // Relação com Receita
        public int ReceitaId { get; set; }

        public Receita Receita { get; set; } = null!;

        // Relação com Ingrediente
        public int IngredienteId { get; set; }

        public Ingrediente Ingrediente { get; set; } = null!;

        // Quantidade do ingrediente utilizada na receita
        [Range(typeof(decimal), "0.01", "999999")]
        public decimal Quantidade { get; set; }

        // Unidade de medida utilizada
        public UnidadeMedida Unidade { get; set; }
    }

}
