using Colherada.DAL.Context;
using Colherada.Models.Entidades;
using Colherada.Services.DTOs;
using Colherada.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Colherada.Services.Implementacoes
{
    public class IngredienteService : IIngredienteService
    {
        private readonly ApplicationDbContext _context;

        public IngredienteService(ApplicationDbContext context)
        {
            _context = context;
        }

        // Consultar todos os ingredientes
        public async Task<IReadOnlyList<IngredienteDTO>> ObterTodosAsync()
        {
            var ingredientes = await _context.Ingredientes
                .AsNoTracking()
                .OrderBy(i => i.Nome)
                .ToListAsync();

            return ingredientes.Select(i => new IngredienteDTO
            {
                Id = i.Id,
                Nome = i.Nome,
                IsActive = i.IsActive
            }).ToList();
        }

        // Consultar apenas ingredientes activos
        public async Task<IReadOnlyList<IngredienteDTO>> ObterActivosAsync()
        {
            var ingredientes = await _context.Ingredientes
                .AsNoTracking()
                .Where(i => i.IsActive)
                .OrderBy(i => i.Nome)
                .ToListAsync();

            return ingredientes.Select(i => new IngredienteDTO
            {
                Id = i.Id,
                Nome = i.Nome,
                IsActive = i.IsActive
            }).ToList();
        }

        // Consultar um ingrediente pelo ID
        public async Task<IngredienteDTO?> ObterPorIdAsync(int id)
        {
            var ingrediente = await _context.Ingredientes
                .AsNoTracking()
                .FirstOrDefaultAsync(i => i.Id == id);

            if (ingrediente == null)
                return null;

            return new IngredienteDTO
            {
                Id = ingrediente.Id,
                Nome = ingrediente.Nome,
                IsActive = ingrediente.IsActive
            };
        }

        // Criar um novo ingrediente
        public async Task<IngredienteDTO> CriarAsync(IngredienteDTO dados)
        {
            var nome = dados.Nome.Trim();

            var existe = await _context.Ingredientes
                .AnyAsync(i => i.Nome == nome);

            if (existe)
                throw new InvalidOperationException(
                    "Já existe um ingrediente com este nome.");

            var ingrediente = new Ingrediente
            {
                Nome = nome,
                IsActive = true
            };

            _context.Ingredientes.Add(ingrediente);
            await _context.SaveChangesAsync();

            return new IngredienteDTO
            {
                Id = ingrediente.Id,
                Nome = ingrediente.Nome,
                IsActive = ingrediente.IsActive
            };
        }

        // Actualizar um ingrediente existente
        public async Task<IngredienteDTO?> AtualizarAsync(int id, IngredienteDTO dados)
        {
            var ingrediente = await _context.Ingredientes
                .FirstOrDefaultAsync(i => i.Id == id);

            if (ingrediente == null)
                return null;

            var nome = dados.Nome.Trim();

            var existe = await _context.Ingredientes
                .AnyAsync(i => i.Id != id && i.Nome == nome);

            if (existe)
                throw new InvalidOperationException(
                    "Já existe outro ingrediente com este nome.");

            ingrediente.Nome = nome;

            await _context.SaveChangesAsync();

            return new IngredienteDTO
            {
                Id = ingrediente.Id,
                Nome = ingrediente.Nome,
                IsActive = ingrediente.IsActive
            };
        }

        // Desactivar um ingrediente
        public async Task<bool> DesactivarAsync(int id)
        {
            var ingrediente = await _context.Ingredientes
                .FirstOrDefaultAsync(i => i.Id == id);

            if (ingrediente == null)
                return false;

            ingrediente.IsActive = false;

            await _context.SaveChangesAsync();

            return true;
        }
    }

}
