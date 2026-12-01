using Microsoft.AspNetCore.Identity;
using Colherada.Models.Entidades;

namespace Colherada.DAL.Identity
{
    public class ApplicationUser : IdentityUser
    {
        public string Nome { get; set; } = string.Empty;

        // Receitas publicadas pelo utilizador
        public ICollection<Receita> ReceitasPublicadas { get; set; }
            = new List<Receita>();

        // Receitas validadas pelo administrador
        public ICollection<Receita> ReceitasValidadas { get; set; }
            = new List<Receita>();
    }
}