using Colherada.Services.DTOs;

namespace Colherada.Services.Interfaces
{
    public interface ICategoriaService
    {
        // Consultar todas as categorias
        Task<IReadOnlyList<CategoriaDTO>> ObterTodasAsync();

        // Consultar apenas categorias activas
        Task<IReadOnlyList<CategoriaDTO>> ObterActivasAsync();

        // Consultar uma categoria pelo ID
        Task<CategoriaDTO?> ObterPorIdAsync(int id);

        // Criar uma nova categoria
        Task<CategoriaDTO> CriarAsync(CategoriaDTO dados);

        // Actualizar uma categoria existente
        Task<CategoriaDTO?> AtualizarAsync(int id, CategoriaDTO dados);

        // Desactivar uma categoria
        Task<bool> DesactivarAsync(int id);
    }
}