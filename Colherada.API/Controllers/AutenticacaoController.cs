using Colherada.Services.DTOs;
using Colherada.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Colherada.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AutenticacaoController : ControllerBase
    {
        private readonly IAutenticacaoService _autenticacaoService;

        public AutenticacaoController(
            IAutenticacaoService autenticacaoService)
        {
            _autenticacaoService = autenticacaoService;
        }

        // POST: api/autenticacao/registar
        [HttpPost("registar")]
        public async Task<IActionResult> Registar(
            [FromBody] RegistoUtilizadorDTO dados)
        {
            var resultado = await _autenticacaoService.RegistarAsync(dados);

            if (!resultado.Succeeded)
            {
                return BadRequest(new
                {
                    Erros = resultado.Errors.Select(e => e.Description)
                });
            }

            return Ok(new
            {
                Mensagem = "Utilizador registado com sucesso."
            });
        }

        // POST: api/autenticacao/login
        [HttpPost("login")]
        public async Task<IActionResult> Login(
            [FromBody] LoginUtilizadorDTO dados)
        {
            var resposta = await _autenticacaoService.AutenticarAsync(dados);

            if (resposta == null)
            {
                return Unauthorized(new
                {
                    Mensagem = "Email ou palavra-passe incorrectos."
                });
            }

            return Ok(resposta);
        }
    }
}