using Colherada.Services.DTOs;
using Microsoft.AspNetCore.Identity;

namespace Colherada.Services.Interfaces
{
    public interface IAutenticacaoService
    {
        // Registar um novo utilizador
        Task<IdentityResult> RegistarAsync(RegistoUtilizadorDTO dados);

        // Autenticar um utilizador
        Task<RespostaAutenticacaoDTO?> AutenticarAsync(LoginUtilizadorDTO dados);
    }
}
