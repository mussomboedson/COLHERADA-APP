using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Colherada.Models.Entidades
{
    public class Categoria
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nome { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public ICollection<Receita> Receitas { get; set; } = new List<Receita>();
    }
}
