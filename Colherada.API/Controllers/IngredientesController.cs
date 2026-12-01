using Colherada.Services.DTOs;
using Colherada.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Colherada.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class IngredientesController : ControllerBase
    {
        private readonly IIngredienteService _ingredienteService;

        public IngredientesController(IIngredienteService ingredienteService)
        {
            _ingredienteService = ingredienteService;
        }

        // GET: api/ingredientes
        // Consultar todos - Administrador
        [HttpGet]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> ObterTodos()
        {
            var ingredientes = await _ingredienteService.ObterTodosAsync();

            return Ok(ingredientes);
        }

        // GET: api/ingredientes/activos
        // Consultar ingredientes activos - Público
        [HttpGet("activos")]
        [AllowAnonymous]
        public async Task<IActionResult> ObterActivos()
        {
            var ingredientes = await _ingredienteService.ObterActivosAsync();

            return Ok(ingredientes);
        }

        // GET: api/ingredientes/5
        // Consultar por ID - Administrador
        [HttpGet("{id:int}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> ObterPorId(int id)
        {
            var ingrediente = await _ingredienteService.ObterPorIdAsync(id);

            if (ingrediente == null)
            {
                return NotFound(new
                {
                    Mensagem = "Ingrediente não encontrado."
                });
            }

            return Ok(ingrediente);
        }

        // POST: api/ingredientes
        // Criar - Administrador
        [HttpPost]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Criar([FromBody] IngredienteDTO dados)
        {
            try
            {
                var ingrediente = await _ingredienteService.CriarAsync(dados);

                return CreatedAtAction(
                    nameof(ObterPorId),
                    new { id = ingrediente.Id },
                    ingrediente
                );
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new
                {
                    Mensagem = ex.Message
                });
            }
        }

        // PUT: api/ingredientes/5
        // Actualizar - Administrador
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Atualizar(int id, [FromBody] IngredienteDTO dados)
        {
            try
            {
                var ingrediente = await _ingredienteService.AtualizarAsync(id, dados);

                if (ingrediente == null)
                {
                    return NotFound(new
                    {
                        Mensagem = "Ingrediente não encontrado."
                    });
                }

                return Ok(ingrediente);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new
                {
                    Mensagem = ex.Message
                });
            }
        }

        // PATCH: api/ingredientes/5/desactivar
        // Desactivar - Administrador
        [HttpPatch("{id:int}/desactivar")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Desactivar(int id)
        {
            var resultado = await _ingredienteService.DesactivarAsync(id);

            if (!resultado)
            {
                return NotFound(new
                {
                    Mensagem = "Ingrediente não encontrado."
                });
            }

            return Ok(new
            {
                Mensagem = "Ingrediente desactivado com sucesso."
            });
        }
    }

}