using Colherada.Services.DTOs;

namespace Colherada.Services.Interfaces
{
    public interface IFavoritoService
    {
        Task<FavoritoDTO> AdicionarAsync(
            FavoritoCriarDTO dados,
            string utilizadorId);

        Task<IReadOnlyList<FavoritoDTO>> ObterPorUtilizadorAsync(
            string utilizadorId);

        Task RemoverAsync(
            int receitaId,
            string utilizadorId);
    }
}
