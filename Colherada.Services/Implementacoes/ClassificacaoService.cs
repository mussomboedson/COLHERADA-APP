using Colherada.DAL.Context;
using Colherada.Models.Entidades;
using Colherada.Models.Enums;
using Colherada.Services.DTOs;
using Colherada.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Colherada.Services.Implementacoes
{
    public class ClassificacaoService : IClassificacaoService
    {
        private readonly ApplicationDbContext _context;

        public ClassificacaoService(ApplicationDbContext context)
        {
            _context = context;
        }

        // Registar ou actualizar a classificação de um utilizador
        public async Task<ClassificacaoDTO> ClassificarAsync(
            ClassificacaoCriarDTO dados,
            string utilizadorId)
        {
            if (string.IsNullOrWhiteSpace(utilizadorId))
                throw new UnauthorizedAccessException(
                    "Utilizador não autenticado.");

            if (dados.Valor < 1 || dados.Valor > 5)
                throw new InvalidOperationException(
                    "A classificação deve estar entre 1 e 5.");

            var receita = await _context.Receitas
                .FirstOrDefaultAsync(r =>
                    r.Id == dados.ReceitaId &&
                    r.Estado == EstadoReceita.Aprovada &&
                    !r.IsDeleted);

            if (receita == null)
                throw new KeyNotFoundException(
                    "Receita não encontrada ou ainda não aprovada.");

            var classificacao = await _context.Classificacoes
                .FirstOrDefaultAsync(c =>
                    c.ReceitaId == dados.ReceitaId &&
                    c.UtilizadorId == utilizadorId);

            if (classificacao == null)
            {
                classificacao = new Classificacao
                {
                    Valor = dados.Valor,
                    ReceitaId = dados.ReceitaId,
                    UtilizadorId = utilizadorId,
                    DataClassificacao = DateTimeOffset.UtcNow
                };

                _context.Classificacoes.Add(classificacao);
            }
            else
            {
                classificacao.Valor = dados.Valor;
                classificacao.DataClassificacao = DateTimeOffset.UtcNow;
            }

            await _context.SaveChangesAsync();

            return new ClassificacaoDTO
            {
                Id = classificacao.Id,
                Valor = classificacao.Valor,
                DataClassificacao = classificacao.DataClassificacao,
                UtilizadorId = classificacao.UtilizadorId,
                ReceitaId = classificacao.ReceitaId
            };
        }

        // Consultar a média e o número de classificações de uma receita
        public async Task<object> ObterResumoPorReceitaAsync(int receitaId)
        {
            var receitaExiste = await _context.Receitas
                .AnyAsync(r =>
                    r.Id == receitaId &&
                    r.Estado == EstadoReceita.Aprovada &&
                    !r.IsDeleted);

            if (!receitaExiste)
                throw new KeyNotFoundException(
                    "Receita não encontrada ou ainda não aprovada.");

            var classificacoes = await _context.Classificacoes
                .Where(c => c.ReceitaId == receitaId)
                .ToListAsync();

            var quantidade = classificacoes.Count;

            var media = quantidade > 0
                ? classificacoes.Average(c => c.Valor)
                : 0;

            return new
            {
                ReceitaId = receitaId,
                Media = Math.Round(media, 2),
                TotalClassificacoes = quantidade
            };
        }
    }
}
