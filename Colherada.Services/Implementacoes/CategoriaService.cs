using Colherada.DAL.Context;
using Colherada.Models.Entidades;
using Colherada.Services.DTOs;
using Colherada.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Colherada.Services.Implementacoes
{
    public class CategoriaService : ICategoriaService
    {
        private readonly ApplicationDbContext _context;

        // Construtor
        public CategoriaService(ApplicationDbContext context)
        {
            _context = context;
        }

        // Consultar todas as categorias
        public async Task<IReadOnlyList<CategoriaDTO>> ObterTodasAsync()
        {
            var categorias = await _context.Categorias
                .AsNoTracking()
                .OrderBy(c => c.Nome)
                .ToListAsync();

            return categorias.Select(c => new CategoriaDTO
            {
                Id = c.Id,
                Nome = c.Nome,
                IsActive = c.IsActive
            }).ToList();
        }

        // Consultar apenas categorias activas
        public async Task<IReadOnlyList<CategoriaDTO>> ObterActivasAsync()
        {
            var categorias = await _context.Categorias
                .AsNoTracking()
                .Where(c => c.IsActive)
                .OrderBy(c => c.Nome)
                .ToListAsync();

            return categorias.Select(c => new CategoriaDTO
            {
                Id = c.Id,
                Nome = c.Nome,
                IsActive = c.IsActive
            }).ToList();
        }


        // Consultar uma categoria pelo ID
        public async Task<CategoriaDTO?> ObterPorIdAsync(int id)
        {
            var categoria = await _context.Categorias
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == id);

            if (categoria == null)
                return null;

            return new CategoriaDTO
            {
                Id = categoria.Id,
                Nome = categoria.Nome,
                IsActive = categoria.IsActive
            };
        }

        // Criar uma nova categoria
        public async Task<CategoriaDTO> CriarAsync(CategoriaDTO dados)
        {
            var nome = dados.Nome.Trim();

            var existe = await _context.Categorias
                .AnyAsync(c => c.Nome == nome);

            if (existe)
                throw new InvalidOperationException(
                    "Já existe uma categoria com este nome.");

            var categoria = new Categoria
            {
                Nome = nome,
                IsActive = true
            };

            _context.Categorias.Add(categoria);

            await _context.SaveChangesAsync();

            return new CategoriaDTO
            {
                Id = categoria.Id,
                Nome = categoria.Nome,
                IsActive = categoria.IsActive
            };
        }

        // Actualizar uma categoria existente
        public async Task<CategoriaDTO?> AtualizarAsync(
            int id,
            CategoriaDTO dados)
        {
            var categoria = await _context.Categorias
                .FirstOrDefaultAsync(c => c.Id == id);

            if (categoria == null)
                return null;

            var nome = dados.Nome.Trim();

            var existe = await _context.Categorias
                .AnyAsync(c => c.Id != id && c.Nome == nome);

            if (existe)
                throw new InvalidOperationException(
                    "Já existe outra categoria com este nome.");

            categoria.Nome = nome;

            await _context.SaveChangesAsync();

            return new CategoriaDTO
            {
                Id = categoria.Id,
                Nome = categoria.Nome,
                IsActive = categoria.IsActive
            };
        }

        // Desactivar uma categoria
        public async Task<bool> DesactivarAsync(int id)
        {
            var categoria = await _context.Categorias
                .FirstOrDefaultAsync(c => c.Id == id);

            if (categoria == null)
                return false;

            categoria.IsActive = false;

            await _context.SaveChangesAsync();

            return true;
        }
    }
}