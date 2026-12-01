using Colherada.Services.DTOs;

namespace Colherada.Services.Interfaces
{
    public interface IClassificacaoService
    {
        Task<ClassificacaoDTO> ClassificarAsync(
            ClassificacaoCriarDTO dados,
            string utilizadorId);

        Task<object> ObterResumoPorReceitaAsync(int receitaId);
    }
}
