using System.Security.Claims;
using Colherada.Services.DTOs;
using Colherada.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Colherada.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ReceitasController : ControllerBase
    {
        private readonly IReceitaService _receitaService;

        public ReceitasController(IReceitaService receitaService)
        {
            _receitaService = receitaService;
        }

        // POST: api/Receitas
        // Submeter uma nova receita
        [HttpPost]
        public async Task<IActionResult> Criar(
            [FromBody] ReceitaCriarDTO dados)
        {
            try
            {
                var autorId = User.FindFirstValue(
                    ClaimTypes.NameIdentifier);

                if (string.IsNullOrWhiteSpace(autorId))
                {
                    return Unauthorized(new
                    {
                        Mensagem = "Não foi possível identificar o utilizador autenticado."
                    });
                }

                var receita = await _receitaService.CriarAsync(
                    dados,
                    autorId);

                return StatusCode(
                    StatusCodes.Status201Created,
                    receita
                );
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    Mensagem = ex.Message
                });
            }
        }

        // GET: api/Receitas
        // Consultar todas as receitas aprovadas
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> ObterAprovadas()
        {
            var receitas = await _receitaService.ObterAprovadasAsync();

            return Ok(receitas);
        }

        // GET: api/Receitas/pesquisar
        // Pesquisar e filtrar receitas aprovadas
        [HttpGet("pesquisar")]
        [AllowAnonymous]
        public async Task<IActionResult> Pesquisar(
            [FromQuery] ReceitaPesquisaDTO filtros)
        {
            var receitas = await _receitaService.PesquisarAsync(filtros);

            return Ok(receitas);
        }

        // GET: api/Receitas/2
        // Consultar uma receita aprovada pelo seu ID
        [HttpGet("{id:int}")]
        [AllowAnonymous]
        public async Task<IActionResult> ObterAprovadaPorId(int id)
        {
            var receita = await _receitaService.ObterAprovadaPorIdAsync(id);

            if (receita == null)
            {
                return NotFound(new
                {
                    Mensagem = "Receita não encontrada ou ainda não aprovada."
                });
            }

            return Ok(receita);
        }

        // GET: api/Receitas/pendentes
        // Consultar receitas pendentes (apenas Administrador)
        [HttpGet("pendentes")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> ObterPendentes()
        {
            var receitas = await _receitaService.ObterPendentesAsync();

            return Ok(receitas);
        }

        // GET: api/Receitas/minhas/rejeitadas
        // Consultar receitas rejeitadas do próprio utilizador
        [HttpGet("minhas/rejeitadas")]
        [Authorize(Roles = "Utilizador")]
        public async Task<IActionResult> ObterMinhasRejeitadas()
        {
            var autorId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(autorId))
            {
                return Unauthorized(new
                {
                    Mensagem = "Não foi possível identificar o utilizador autenticado."
                });
            }

            var receitas = await _receitaService
                .ObterRejeitadasDoAutorAsync(autorId);

            return Ok(receitas);
        }

        // PUT: api/Receitas/3/reenviar
        // Editar e reenviar uma receita rejeitada pelo próprio autor
        [HttpPut("{id:int}/reenviar")]
        [Authorize(Roles = "Utilizador")]
        public async Task<IActionResult> EditarEReenviar(
            int id,
            [FromBody] ReceitaEditarDTO dados)
        {
            try
            {
                var autorId = User.FindFirstValue(
                    ClaimTypes.NameIdentifier);

                if (string.IsNullOrWhiteSpace(autorId))
                {
                    return Unauthorized(new
                    {
                        Mensagem = "Não foi possível identificar o utilizador autenticado."
                    });
                }

                var receita = await _receitaService.EditarEReenviarAsync(
                    id,
                    dados,
                    autorId);

                return Ok(new
                {
                    Mensagem = "Receita actualizada e reenviada para aprovação com sucesso.",
                    Receita = receita
                });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new
                {
                    Mensagem = ex.Message
                });
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new
                {
                    Mensagem = ex.Message
                });
            }
        }

        // PATCH: api/Receitas/2/aprovar
        // Aprovar uma receita pendente
        [HttpPatch("{id:int}/aprovar")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Aprovar(int id)
        {
            try
            {
                var administradorId = User.FindFirstValue(
                    ClaimTypes.NameIdentifier);

                if (string.IsNullOrWhiteSpace(administradorId))
                {
                    return Unauthorized(new
                    {
                        Mensagem = "Não foi possível identificar o administrador."
                    });
                }

                await _receitaService.AprovarAsync(
                    id,
                    administradorId);

                return Ok(new
                {
                    Mensagem = "Receita aprovada com sucesso.",
                    ReceitaId = id
                });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new
                {
                    Mensagem = ex.Message
                });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new
                {
                    Mensagem = ex.Message
                });
            }
        }

        // PATCH: api/Receitas/2/rejeitar
        // Rejeitar uma receita pendente
        [HttpPatch("{id:int}/rejeitar")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Rejeitar(
            int id,
            [FromBody] ReceitaRejeitarDTO dados)
        {
            try
            {
                var administradorId = User.FindFirstValue(
                    ClaimTypes.NameIdentifier);

                if (string.IsNullOrWhiteSpace(administradorId))
                {
                    return Unauthorized(new
                    {
                        Mensagem = "Não foi possível identificar o administrador."
                    });
                }

                await _receitaService.RejeitarAsync(
                    id,
                    administradorId,
                    dados.MotivoRejeicao);

                return Ok(new
                {
                    Mensagem = "Receita rejeitada com sucesso.",
                    ReceitaId = id,
                    MotivoRejeicao = dados.MotivoRejeicao
                });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new
                {
                    Mensagem = ex.Message
                });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new
                {
                    Mensagem = ex.Message
                });
            }
        }
    }

}