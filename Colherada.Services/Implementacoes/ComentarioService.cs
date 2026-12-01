using Colherada.DAL.Context;
using Colherada.Models.Entidades;
using Colherada.Models.Enums;
using Colherada.Services.DTOs;
using Colherada.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Colherada.Services.Implementacoes
{
    public class ComentarioService : IComentarioService
    {
        private readonly ApplicationDbContext _context;

        public ComentarioService(ApplicationDbContext context)
        {
            _context = context;
        }

        // Criar um comentário
        public async Task<ComentarioDTO> CriarAsync(
            ComentarioCriarDTO dados,
            string utilizadorId)
        {
            if (string.IsNullOrWhiteSpace(utilizadorId))
                throw new UnauthorizedAccessException(
                    "Utilizador não autenticado.");

            if (string.IsNullOrWhiteSpace(dados.Texto))
                throw new InvalidOperationException(
                    "O comentário é obrigatório.");

            string texto = dados.Texto.Trim();

            if (texto.Length < 2 || texto.Length > 500)
                throw new InvalidOperationException(
                    "O comentário deve ter entre 2 e 500 caracteres.");

            var receita = await _context.Receitas
                .FirstOrDefaultAsync(r =>
                    r.Id == dados.ReceitaId &&
                    r.Estado == EstadoReceita.Aprovada &&
                    !r.IsDeleted);

            if (receita == null)
                throw new KeyNotFoundException(
                    "Receita não encontrada ou ainda não aprovada.");

            var comentario = new Comentario
            {
                Texto = texto,
                ReceitaId = dados.ReceitaId,
                UtilizadorId = utilizadorId,
                DataPublicacao = DateTimeOffset.UtcNow,
                IsDeleted = false
            };

            _context.Comentarios.Add(comentario);

            await _context.SaveChangesAsync();

            return new ComentarioDTO
            {
                Id = comentario.Id,
                Texto = comentario.Texto,
                DataPublicacao = comentario.DataPublicacao,
                UtilizadorId = comentario.UtilizadorId,
                ReceitaId = comentario.ReceitaId
            };
        }

        // Consultar comentários de uma receita aprovada
        public async Task<IReadOnlyList<ComentarioDTO>> ObterPorReceitaAsync(
            int receitaId)
        {
            var receitaExiste = await _context.Receitas
                .AnyAsync(r =>
                    r.Id == receitaId &&
                    r.Estado == EstadoReceita.Aprovada &&
                    !r.IsDeleted);

            if (!receitaExiste)
                throw new KeyNotFoundException(
                    "Receita não encontrada ou ainda não aprovada.");

            var comentarios = await _context.Comentarios
                .AsNoTracking()
                .Where(c =>
                    c.ReceitaId == receitaId &&
                    !c.IsDeleted)
                .OrderByDescending(c => c.DataPublicacao)
                .Select(c => new ComentarioDTO
                {
                    Id = c.Id,
                    Texto = c.Texto,
                    DataPublicacao = c.DataPublicacao,
                    UtilizadorId = c.UtilizadorId,
                    ReceitaId = c.ReceitaId
                })
                .ToListAsync();

            return comentarios;
        }

        // Eliminar logicamente um comentário
        public async Task EliminarAsync(
            int comentarioId,
            string utilizadorId)
        {
            if (string.IsNullOrWhiteSpace(utilizadorId))
                throw new UnauthorizedAccessException(
                    "Utilizador não autenticado.");

            var comentario = await _context.Comentarios
                .FirstOrDefaultAsync(c =>
                    c.Id == comentarioId &&
                    !c.IsDeleted);

            if (comentario == null)
                throw new KeyNotFoundException(
                    "Comentário não encontrado.");

            if (comentario.UtilizadorId != utilizadorId)
                throw new UnauthorizedAccessException(
                    "Não tem autorização para eliminar este comentário.");

            comentario.IsDeleted = true;

            await _context.SaveChangesAsync();
        }
    }
}
