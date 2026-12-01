using Colherada.DAL.Context;
using Colherada.Models.Entidades;
using Colherada.Models.Enums;
using Colherada.Services.DTOs;
using Colherada.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Colherada.Services.Implementacoes
{
    public class FavoritoService : IFavoritoService
    {
        private readonly ApplicationDbContext _context;

        public FavoritoService(ApplicationDbContext context)
        {
            _context = context;
        }

        // Adicionar uma receita aos favoritos
        public async Task<FavoritoDTO> AdicionarAsync(
            FavoritoCriarDTO dados,
            string utilizadorId)
        {
            if (string.IsNullOrWhiteSpace(utilizadorId))
                throw new UnauthorizedAccessException(
                    "Utilizador não autenticado.");

            var receita = await _context.Receitas
                .FirstOrDefaultAsync(r =>
                    r.Id == dados.ReceitaId &&
                    r.Estado == EstadoReceita.Aprovada &&
                    !r.IsDeleted);

            if (receita == null)
                throw new KeyNotFoundException(
                    "Receita não encontrada ou ainda não aprovada.");

            var favoritoExistente = await _context.Favoritos
                .FirstOrDefaultAsync(f =>
                    f.ReceitaId == dados.ReceitaId &&
                    f.UtilizadorId == utilizadorId);

            if (favoritoExistente != null)
                throw new InvalidOperationException(
                    "Esta receita já se encontra nos seus favoritos.");

            var favorito = new Favorito
            {
                ReceitaId = dados.ReceitaId,
                UtilizadorId = utilizadorId,
                DataAdicionado = DateTimeOffset.UtcNow
            };

            _context.Favoritos.Add(favorito);

            await _context.SaveChangesAsync();

            return new FavoritoDTO
            {
                Id = favorito.Id,
                ReceitaId = favorito.ReceitaId,
                UtilizadorId = favorito.UtilizadorId,
                DataAdicionado = favorito.DataAdicionado
            };
        }

        // Consultar os favoritos de um utilizador
        public async Task<IReadOnlyList<FavoritoDTO>> ObterPorUtilizadorAsync(
            string utilizadorId)
        {
            if (string.IsNullOrWhiteSpace(utilizadorId))
                throw new UnauthorizedAccessException(
                    "Utilizador não autenticado.");

            var favoritos = await _context.Favoritos
                .AsNoTracking()
                .Where(f =>
                    f.UtilizadorId == utilizadorId &&
                    f.Receita.Estado == EstadoReceita.Aprovada &&
                    !f.Receita.IsDeleted)
                .OrderByDescending(f => f.DataAdicionado)
                .Select(f => new FavoritoDTO
                {
                    Id = f.Id,
                    ReceitaId = f.ReceitaId,
                    UtilizadorId = f.UtilizadorId,
                    DataAdicionado = f.DataAdicionado
                })
                .ToListAsync();

            return favoritos;
        }

        // Remover uma receita dos favoritos
        public async Task RemoverAsync(
            int receitaId,
            string utilizadorId)
        {
            if (string.IsNullOrWhiteSpace(utilizadorId))
                throw new UnauthorizedAccessException(
                    "Utilizador não autenticado.");

            var favorito = await _context.Favoritos
                .FirstOrDefaultAsync(f =>
                    f.ReceitaId == receitaId &&
                    f.UtilizadorId == utilizadorId);

            if (favorito == null)
                throw new KeyNotFoundException(
                    "Esta receita não se encontra nos seus favoritos.");

            _context.Favoritos.Remove(favorito);

            await _context.SaveChangesAsync();
        }
    }
}
