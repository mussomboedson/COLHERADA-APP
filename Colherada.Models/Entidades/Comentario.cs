using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Colherada.Models.Entidades
{
    public class Comentario
    {
        public int Id { get; set; }

        [Required]
        [StringLength(500)]
        public string Texto { get; set; } = string.Empty;

        public DateTimeOffset DataPublicacao { get; set; }

        public string UtilizadorId { get; set; } = string.Empty;

        public int ReceitaId { get; set; }

        public Receita Receita { get; set; } = null!;

        public bool IsDeleted { get; set; } = false;
    }
}
