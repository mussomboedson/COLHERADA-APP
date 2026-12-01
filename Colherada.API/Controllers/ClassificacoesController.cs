using System.Security.Claims;
using Colherada.Services.DTOs;
using Colherada.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Colherada.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClassificacoesController : ControllerBase
    {
        private readonly IClassificacaoService _classificacaoService;

        public ClassificacoesController(
            IClassificacaoService classificacaoService)
        {
            _classificacaoService = classificacaoService;
        }

        // POST: api/Classificacoes
        // Registar ou actualizar uma classificação
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Classificar(
            [FromBody] ClassificacaoCriarDTO dados)
        {
            try
            {
                var utilizadorId = User.FindFirstValue(
                    ClaimTypes.NameIdentifier);

                if (string.IsNullOrWhiteSpace(utilizadorId))
                    return Unauthorized();

                var classificacao = await _classificacaoService
                    .ClassificarAsync(dados, utilizadorId);

                return Ok(classificacao);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { mensagem = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
        }

        // GET: api/Classificacoes/receita/{receitaId}
        // Consultar a média e o total de classificações
        [HttpGet("receita/{receitaId:int}")]
        [AllowAnonymous]
        public async Task<IActionResult> ObterResumo(int receitaId)
        {
            try
            {
                var resumo = await _classificacaoService
                    .ObterResumoPorReceitaAsync(receitaId);

                return Ok(resumo);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { mensagem = ex.Message });
            }
        }
    }
}
