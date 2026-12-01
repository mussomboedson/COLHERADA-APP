using Colherada.Services.DTOs;
using Colherada.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Colherada.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriasController : ControllerBase
    {
        private readonly ICategoriaService _categoriaService;

        public CategoriasController(ICategoriaService categoriaService)
        {
            _categoriaService = categoriaService;
        }

        // GET: api/categorias
        // Consultar todas as categorias - Administrador
        [HttpGet]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> ObterTodas()
        {
            var categorias = await _categoriaService.ObterTodasAsync();

            return Ok(categorias);
        }

        // GET: api/categorias/activas
        // Consultar categorias activas - Público
        [HttpGet("activas")]
        [AllowAnonymous]
        public async Task<IActionResult> ObterActivas()
        {
            var categorias = await _categoriaService.ObterActivasAsync();

            return Ok(categorias);
        }

        // GET: api/categorias/5
        // Consultar categoria por ID - Administrador
        [HttpGet("{id:int}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> ObterPorId(int id)
        {
            var categoria = await _categoriaService.ObterPorIdAsync(id);

            if (categoria == null)
            {
                return NotFound(new
                {
                    Mensagem = "Categoria não encontrada."
                });
            }

            return Ok(categoria);
        }

        // POST: api/categorias
        // Criar categoria - Administrador
        [HttpPost]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Criar([FromBody] CategoriaDTO dados)
        {
            try
            {
                var categoria = await _categoriaService.CriarAsync(dados);

                return CreatedAtAction(
                    nameof(ObterPorId),
                    new { id = categoria.Id },
                    categoria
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

        // PUT: api/categorias/5
        // Actualizar categoria - Administrador
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Atualizar(
            int id,
            [FromBody] CategoriaDTO dados)
        {
            try
            {
                var categoria = await _categoriaService.AtualizarAsync(id, dados);

                if (categoria == null)
                {
                    return NotFound(new
                    {
                        Mensagem = "Categoria não encontrada."
                    });
                }

                return Ok(categoria);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new
                {
                    Mensagem = ex.Message
                });
            }
        }

        // PATCH: api/categorias/5/desactivar
        // Desactivar categoria - Administrador
        [HttpPatch("{id:int}/desactivar")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Desactivar(int id)
        {
            var resultado = await _categoriaService.DesactivarAsync(id);

            if (!resultado)
            {
                return NotFound(new
                {
                    Mensagem = "Categoria não encontrada."
                });
            }

            return Ok(new
            {
                Mensagem = "Categoria desactivada com sucesso."
            });
        }
    }

}