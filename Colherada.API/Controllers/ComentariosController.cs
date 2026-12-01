using System.Security.Claims;
using Colherada.Services.DTOs;
using Colherada.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Colherada.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ComentariosController : ControllerBase
    {
        private readonly IComentarioService _comentarioService;

        public ComentariosController(IComentarioService comentarioService)
        {
            _comentarioService = comentarioService;
        }

        // POST: api/Comentarios
        // Publicar um comentário
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Criar(
            [FromBody] ComentarioCriarDTO dados)
        {
            try
            {
                var utilizadorId = User.FindFirstValue(
                    ClaimTypes.NameIdentifier);

                if (string.IsNullOrWhiteSpace(utilizadorId))
                    return Unauthorized();

                var comentario = await _comentarioService.CriarAsync(
                    dados,
                    utilizadorId);

                return CreatedAtAction(
                    nameof(ObterPorReceita),
                    new { receitaId = comentario.ReceitaId },
                    comentario);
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

        // GET: api/Comentarios/receita/{receitaId}
        // Consultar comentários de uma receita
        [HttpGet("receita/{receitaId:int}")]
        [AllowAnonymous]
        public async Task<IActionResult> ObterPorReceita(int receitaId)
        {
            try
            {
                var comentarios = await _comentarioService
                    .ObterPorReceitaAsync(receitaId);

                return Ok(comentarios);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { mensagem = ex.Message });
            }
        }

        // DELETE: api/Comentarios/{id}
        // Eliminar o próprio comentário
        [HttpDelete("{id:int}")]
        [Authorize]
        public async Task<IActionResult> Eliminar(int id)
        {
            try
            {
                var utilizadorId = User.FindFirstValue(
                    ClaimTypes.NameIdentifier);

                if (string.IsNullOrWhiteSpace(utilizadorId))
                    return Unauthorized();

                await _comentarioService.EliminarAsync(
                    id,
                    utilizadorId);

                return Ok(new
                {
                    mensagem = "Comentário eliminado com sucesso."
                });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { mensagem = ex.Message });
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
        }
    }
}