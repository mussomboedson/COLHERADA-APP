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
    public class FavoritosController : ControllerBase
    {
        private readonly IFavoritoService _favoritoService;

        public FavoritosController(IFavoritoService favoritoService)
        {
            _favoritoService = favoritoService;
        }

        // POST: api/Favoritos
        // Adicionar uma receita aos favoritos
        [HttpPost]
        public async Task<IActionResult> Adicionar(
            [FromBody] FavoritoCriarDTO dados)
        {
            try
            {
                var utilizadorId = User.FindFirstValue(
                    ClaimTypes.NameIdentifier);

                if (string.IsNullOrWhiteSpace(utilizadorId))
                    return Unauthorized();

                var favorito = await _favoritoService.AdicionarAsync(
                    dados,
                    utilizadorId);

                return Ok(favorito);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { mensagem = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { mensagem = ex.Message });
            }
        }

        // GET: api/Favoritos
        // Consultar os favoritos do utilizador autenticado
        [HttpGet]
        public async Task<IActionResult> ObterMeusFavoritos()
        {
            var utilizadorId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(utilizadorId))
                return Unauthorized();

            var favoritos = await _favoritoService
                .ObterPorUtilizadorAsync(utilizadorId);

            return Ok(favoritos);
        }

        // DELETE: api/Favoritos/{receitaId}
        // Remover uma receita dos favoritos
        [HttpDelete("{receitaId:int}")]
        public async Task<IActionResult> Remover(int receitaId)
        {
            try
            {
                var utilizadorId = User.FindFirstValue(
                    ClaimTypes.NameIdentifier);

                if (string.IsNullOrWhiteSpace(utilizadorId))
                    return Unauthorized();

                await _favoritoService.RemoverAsync(
                    receitaId,
                    utilizadorId);

                return Ok(new
                {
                    mensagem = "Receita removida dos favoritos com sucesso."
                });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { mensagem = ex.Message });
            }
        }
    }
}