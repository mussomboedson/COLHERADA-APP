using Colherada.Services.DTOs;

namespace Colherada.Services.Interfaces
{
    public interface IIngredienteService
    {
        // Consultar todos os ingredientes
        Task<IReadOnlyList<IngredienteDTO>> ObterTodosAsync();

        // Consultar apenas ingredientes activos
        Task<IReadOnlyList<IngredienteDTO>> ObterActivosAsync();

        // Consultar um ingrediente pelo ID
        Task<IngredienteDTO?> ObterPorIdAsync(int id);

        // Criar um novo ingrediente
        Task<IngredienteDTO> CriarAsync(IngredienteDTO dados);

        // Actualizar um ingrediente existente
        Task<IngredienteDTO?> AtualizarAsync(int id, IngredienteDTO dados);

        // Desactivar um ingrediente
        Task<bool> DesactivarAsync(int id);
    }
}
