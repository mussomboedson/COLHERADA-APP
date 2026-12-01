using Colherada.Services.DTOs;

namespace Colherada.Services.Interfaces
{
    public interface IReceitaService
    {
        // Criar uma nova receita
        Task<ReceitaDTO> CriarAsync(
            ReceitaCriarDTO dados,
            string autorId);

        // Consultar receitas aprovadas
        Task<IReadOnlyList<ReceitaDTO>> ObterAprovadasAsync();

        // Pesquisar e filtrar receitas aprovadas
        Task<IReadOnlyList<ReceitaDTO>> PesquisarAsync(
            ReceitaPesquisaDTO filtros);

        // Consultar uma receita aprovada pelo ID
        Task<ReceitaDTO?> ObterAprovadaPorIdAsync(int id);

        // Consultar todas as receitas pendentes
        Task<IReadOnlyList<ReceitaDTO>> ObterPendentesAsync();

        // Consultar receitas rejeitadas de um determinado autor
        Task<IReadOnlyList<ReceitaDTO>> ObterRejeitadasDoAutorAsync(
            string autorId);

        // Editar e reenviar uma receita rejeitada
        Task<ReceitaDTO> EditarEReenviarAsync(
            int receitaId,
            ReceitaEditarDTO dados,
            string autorId);

        // Aprovar uma receita pendente
        Task AprovarAsync(
            int receitaId,
            string administradorId);

        // Rejeitar uma receita pendente
        Task RejeitarAsync(
            int receitaId,
            string administradorId,
            string motivoRejeicao);
    }
}