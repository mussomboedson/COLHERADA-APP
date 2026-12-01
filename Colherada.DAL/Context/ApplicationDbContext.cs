using Colherada.DAL.Identity;
using Colherada.Models.Entidades;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Colherada.DAL.Context
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        // Construtor do ApplicationDbContext
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
        {
        }

        // =====================================================
        // 1. TABELAS DAS ENTIDADES DO COLHERADA
        // =====================================================

        public DbSet<Receita> Receitas { get; set; }

        public DbSet<Categoria> Categorias { get; set; }

        public DbSet<Ingrediente> Ingredientes { get; set; }

        public DbSet<ReceitaIngrediente> ReceitaIngredientes { get; set; }

        public DbSet<Comentario> Comentarios { get; set; }

        public DbSet<Classificacao> Classificacoes { get; set; }

        public DbSet<Favorito> Favoritos { get; set; }


        // =====================================================
        // 2. CONFIGURAÇÃO DAS RELAÇÕES E REGRAS DO MODELO
        // =====================================================

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);


            // -------------------------------------------------
            // 2.1. Categoria (1) -> (N) Receita
            // -------------------------------------------------

            modelBuilder.Entity<Categoria>()
                .HasMany(c => c.Receitas)
                .WithOne(r => r.Categoria)
                .HasForeignKey(r => r.CategoriaId)
                .OnDelete(DeleteBehavior.Restrict);


            // -------------------------------------------------
            // 2.2. Receita (1) -> (N) ReceitaIngrediente
            // -------------------------------------------------

            modelBuilder.Entity<Receita>()
                .HasMany(r => r.Ingredientes)
                .WithOne(ri => ri.Receita)
                .HasForeignKey(ri => ri.ReceitaId)
                .OnDelete(DeleteBehavior.Cascade);


            // -------------------------------------------------
            // 2.3. Ingrediente (1) -> (N) ReceitaIngrediente
            // -------------------------------------------------

            modelBuilder.Entity<Ingrediente>()
                .HasMany(i => i.ReceitaIngredientes)
                .WithOne(ri => ri.Ingrediente)
                .HasForeignKey(ri => ri.IngredienteId)
                .OnDelete(DeleteBehavior.Restrict);


            // -------------------------------------------------
            // 2.4. Índice único: ReceitaId + IngredienteId
            // -------------------------------------------------

            modelBuilder.Entity<ReceitaIngrediente>()
                .HasIndex(ri => new { ri.ReceitaId, ri.IngredienteId })
                .IsUnique();


            // -------------------------------------------------
            // 2.5. Precisão decimal da Quantidade
            // -------------------------------------------------

            modelBuilder.Entity<ReceitaIngrediente>()
                .Property(ri => ri.Quantidade)
                .HasPrecision(18, 2);


            // -------------------------------------------------
            // 2.6. Receita (1) -> (N) Comentario
            // -------------------------------------------------

            modelBuilder.Entity<Receita>()
                .HasMany(r => r.Comentarios)
                .WithOne(c => c.Receita)
                .HasForeignKey(c => c.ReceitaId)
                .OnDelete(DeleteBehavior.Cascade);


            // -------------------------------------------------
            // 2.7. Receita (1) -> (N) Classificacao
            // -------------------------------------------------

            modelBuilder.Entity<Receita>()
                .HasMany(r => r.Classificacoes)
                .WithOne(c => c.Receita)
                .HasForeignKey(c => c.ReceitaId)
                .OnDelete(DeleteBehavior.Cascade);


            // -------------------------------------------------
            // 2.8. Receita (1) -> (N) Favorito
            // -------------------------------------------------

            modelBuilder.Entity<Receita>()
                .HasMany(r => r.Favoritos)
                .WithOne(f => f.Receita)
                .HasForeignKey(f => f.ReceitaId)
                .OnDelete(DeleteBehavior.Cascade);


            // -------------------------------------------------
            // 2.9. Índice único: UtilizadorId + ReceitaId
            // Classificacao
            // -------------------------------------------------

            modelBuilder.Entity<Classificacao>()
                .HasIndex(c => new { c.UtilizadorId, c.ReceitaId })
                .IsUnique();


            // -------------------------------------------------
            // 2.10. Índice único: UtilizadorId + ReceitaId
            // Favorito
            // -------------------------------------------------

            modelBuilder.Entity<Favorito>()
                .HasIndex(f => new { f.UtilizadorId, f.ReceitaId })
                .IsUnique();


            // -------------------------------------------------
            // 2.11. ApplicationUser (1) -> (N) Receita como autor
            // -------------------------------------------------

            modelBuilder.Entity<Receita>()
                .HasOne<ApplicationUser>()
                .WithMany(u => u.ReceitasPublicadas)
                .HasForeignKey(r => r.AutorId)
                .OnDelete(DeleteBehavior.Restrict);


            // -------------------------------------------------
            // 2.12. ApplicationUser (1) -> (N) Receita como
            // administrador responsável
            // -------------------------------------------------

            modelBuilder.Entity<Receita>()
                .HasOne<ApplicationUser>()
                .WithMany(u => u.ReceitasValidadas)
                .HasForeignKey(r => r.AdministradorResponsavelId)
                .OnDelete(DeleteBehavior.Restrict);


            // -------------------------------------------------
            // 2.13. ApplicationUser (1) -> (N) Comentario
            // -------------------------------------------------

            modelBuilder.Entity<Comentario>()
                .HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(c => c.UtilizadorId)
                .OnDelete(DeleteBehavior.Restrict);


            // -------------------------------------------------
            // 2.14. ApplicationUser (1) -> (N) Classificacao
            // -------------------------------------------------

            modelBuilder.Entity<Classificacao>()
                .HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(c => c.UtilizadorId)
                .OnDelete(DeleteBehavior.Restrict);


            // -------------------------------------------------
            // 2.15. ApplicationUser (1) -> (N) Favorito
            // -------------------------------------------------

            modelBuilder.Entity<Favorito>()
                .HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(f => f.UtilizadorId)
                .OnDelete(DeleteBehavior.Restrict);


            // -------------------------------------------------
            // 2.16. Índice único: Nome da Categoria
            // -------------------------------------------------

            modelBuilder.Entity<Categoria>()
                .HasIndex(c => c.Nome)
                .IsUnique();


            // -------------------------------------------------
            // 2.17. Índice único: Nome do Ingrediente
            // -------------------------------------------------

            modelBuilder.Entity<Ingrediente>()
                .HasIndex(i => i.Nome)
                .IsUnique();


            // =================================================
            // 3. FILTROS GLOBAIS (GLOBAL QUERY FILTERS)
            // =================================================


            // -------------------------------------------------
            // 3.1. Ocultar receitas eliminadas logicamente
            // -------------------------------------------------

            modelBuilder.Entity<Receita>()
                .HasQueryFilter(r => !r.IsDeleted);


            // -------------------------------------------------
            // 3.2. Ocultar comentários eliminados logicamente
            // -------------------------------------------------

            modelBuilder.Entity<Comentario>()
                .HasQueryFilter(c => !c.IsDeleted);

        }
    }

}