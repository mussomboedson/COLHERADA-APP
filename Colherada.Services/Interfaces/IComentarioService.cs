using Colherada.Services.DTOs;

namespace Colherada.Services.Interfaces
{
    public interface IComentarioService
    {
        Task<ComentarioDTO> CriarAsync(
            ComentarioCriarDTO dados,
            string utilizadorId);

        Task<IReadOnlyList<ComentarioDTO>> ObterPorReceitaAsync(
            int receitaId);

        Task EliminarAsync(
            int comentarioId,
            string utilizadorId);
    }
}
