
using Colherada.DAL.Context;
using Colherada.Models.Entidades;
using Colherada.Models.Enums;
using Colherada.Services.DTOs;
using Colherada.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Colherada.Services.Implementacoes
{
    public class ReceitaService : IReceitaService
    {
        private readonly ApplicationDbContext _context;

        public ReceitaService(ApplicationDbContext context)
        {
            _context = context;
        }

        // Submeter uma nova receita
        public async Task<ReceitaDTO> CriarAsync(
            ReceitaCriarDTO dados,
            string autorId)
        {
            if (string.IsNullOrWhiteSpace(autorId))
            {
                throw new InvalidOperationException(
                    "Não foi possível identificar o autor da receita.");
            }

            var categoria = await _context.Categorias
                .FirstOrDefaultAsync(c =>
                    c.Id == dados.CategoriaId && c.IsActive);

            if (categoria == null)
            {
                throw new InvalidOperationException(
                    "A categoria seleccionada não existe ou está inactiva.");
            }

            if (dados.Ingredientes == null || !dados.Ingredientes.Any())
            {
                throw new InvalidOperationException(
                    "A receita deve conter pelo menos um ingrediente.");
            }

            var ingredientesIds = dados.Ingredientes
                .Select(i => i.IngredienteId)
                .ToList();

            if (ingredientesIds.Distinct().Count() != ingredientesIds.Count)
            {
                throw new InvalidOperationException(
                    "A receita não pode conter ingredientes repetidos.");
            }

            var ingredientesActivos = await _context.Ingredientes
                .Where(i => ingredientesIds.Contains(i.Id) && i.IsActive)
                .ToListAsync();

            if (ingredientesActivos.Count != ingredientesIds.Count)
            {
                throw new InvalidOperationException(
                    "Um ou mais ingredientes não existem ou estão inactivos.");
            }

            if (!Enum.IsDefined(dados.Dificuldade))
            {
                throw new InvalidOperationException(
                    "O nível de dificuldade seleccionado é inválido.");
            }

            foreach (var ingrediente in dados.Ingredientes)
            {
                if (!Enum.IsDefined(ingrediente.Unidade))
                {
                    throw new InvalidOperationException(
                        "Uma ou mais unidades de medida são inválidas.");
                }
            }

            var receita = new Receita
            {
                Nome = dados.Nome.Trim(),
                Descricao = dados.Descricao.Trim(),
                ImagemUrl = dados.ImagemUrl,
                Duracao = dados.Duracao,
                Dificuldade = dados.Dificuldade,
                ModoPreparacao = dados.ModoPreparacao.Trim(),

                Estado = EstadoReceita.Pendente,
                DataSubmissao = DateTimeOffset.UtcNow,

                AutorId = autorId,
                CategoriaId = dados.CategoriaId,

                IsDeleted = false
            };

            foreach (var item in dados.Ingredientes)
            {
                var receitaIngrediente = new ReceitaIngrediente
                {
                    IngredienteId = item.IngredienteId,
                    Quantidade = item.Quantidade,
                    Unidade = item.Unidade
                };

                receita.Ingredientes.Add(receitaIngrediente);
            }

            await _context.Receitas.AddAsync(receita);
            await _context.SaveChangesAsync();

            var resposta = new ReceitaDTO
            {
                Id = receita.Id,
                Nome = receita.Nome,
                Descricao = receita.Descricao,
                ImagemUrl = receita.ImagemUrl,
                Duracao = receita.Duracao,
                Dificuldade = receita.Dificuldade,
                ModoPreparacao = receita.ModoPreparacao,
                Estado = receita.Estado,
                DataSubmissao = receita.DataSubmissao,
                AutorId = receita.AutorId,
                CategoriaId = receita.CategoriaId,
                NomeCategoria = categoria.Nome,

                Ingredientes = dados.Ingredientes.Select(item =>
                {
                    var ingrediente = ingredientesActivos
                        .First(i => i.Id == item.IngredienteId);

                    return new ReceitaIngredienteDTO
                    {
                        IngredienteId = ingrediente.Id,
                        NomeIngrediente = ingrediente.Nome,
                        Quantidade = item.Quantidade,
                        Unidade = item.Unidade
                    };
                }).ToList()
            };

            return resposta;
        }

        // Consultar receitas aprovadas
        public async Task<IReadOnlyList<ReceitaDTO>> ObterAprovadasAsync()
        {
            var receitas = await _context.Receitas
                .AsNoTracking()
                .Where(r => r.Estado == EstadoReceita.Aprovada && !r.IsDeleted)
                .Include(r => r.Categoria)
                .Include(r => r.Ingredientes)
                    .ThenInclude(ri => ri.Ingrediente)
                .OrderByDescending(r => r.DataSubmissao)
                .ToListAsync();

            return receitas.Select(r => new ReceitaDTO
            {
                Id = r.Id,
                Nome = r.Nome,
                Descricao = r.Descricao,
                ImagemUrl = r.ImagemUrl,
                Duracao = r.Duracao,
                Dificuldade = r.Dificuldade,
                ModoPreparacao = r.ModoPreparacao,
                Estado = r.Estado,
                DataSubmissao = r.DataSubmissao,
                AutorId = r.AutorId,
                CategoriaId = r.CategoriaId,
                NomeCategoria = r.Categoria.Nome,

                Ingredientes = r.Ingredientes.Select(ri => new ReceitaIngredienteDTO
                {
                    IngredienteId = ri.IngredienteId,
                    NomeIngrediente = ri.Ingrediente.Nome,
                    Quantidade = ri.Quantidade,
                    Unidade = ri.Unidade
                }).ToList()

            }).ToList();
        }

        // Pesquisar e filtrar receitas aprovadas
        public async Task<IReadOnlyList<ReceitaDTO>> PesquisarAsync(
            ReceitaPesquisaDTO filtros)
        {
            var consulta = _context.Receitas
                .AsNoTracking()
                .Where(r =>
                    r.Estado == EstadoReceita.Aprovada &&
                    !r.IsDeleted);

            // Filtrar pelo nome
            if (!string.IsNullOrWhiteSpace(filtros.Nome))
            {
                var nome = filtros.Nome.Trim();

                consulta = consulta.Where(r =>
                    r.Nome.Contains(nome));
            }

            // Filtrar pela categoria
            if (filtros.CategoriaId.HasValue)
            {
                consulta = consulta.Where(r =>
                    r.CategoriaId == filtros.CategoriaId.Value);
            }

            // Filtrar pela dificuldade
            if (filtros.Dificuldade.HasValue)
            {
                consulta = consulta.Where(r =>
                    r.Dificuldade == filtros.Dificuldade.Value);
            }

            // Filtrar pela duração máxima
            if (filtros.DuracaoMaxima.HasValue)
            {
                consulta = consulta.Where(r =>
                    r.Duracao <= filtros.DuracaoMaxima.Value);
            }

            var receitas = await consulta
                .Include(r => r.Categoria)
                .Include(r => r.Ingredientes)
                    .ThenInclude(ri => ri.Ingrediente)
                .OrderByDescending(r => r.DataSubmissao)
                .ToListAsync();

            return receitas.Select(r => new ReceitaDTO
            {
                Id = r.Id,
                Nome = r.Nome,
                Descricao = r.Descricao,
                ImagemUrl = r.ImagemUrl,
                Duracao = r.Duracao,
                Dificuldade = r.Dificuldade,
                ModoPreparacao = r.ModoPreparacao,
                Estado = r.Estado,
                DataSubmissao = r.DataSubmissao,
                AutorId = r.AutorId,
                CategoriaId = r.CategoriaId,
                NomeCategoria = r.Categoria.Nome,

                Ingredientes = r.Ingredientes.Select(ri =>
                    new ReceitaIngredienteDTO
                    {
                        IngredienteId = ri.IngredienteId,
                        NomeIngrediente = ri.Ingrediente.Nome,
                        Quantidade = ri.Quantidade,
                        Unidade = ri.Unidade
                    }).ToList()

            }).ToList();
        }

        // Consultar uma receita aprovada pelo ID
        public async Task<ReceitaDTO?> ObterAprovadaPorIdAsync(int id)
        {
            var receita = await _context.Receitas
                .AsNoTracking()
                .Where(r =>
                    r.Id == id &&
                    r.Estado == EstadoReceita.Aprovada &&
                    !r.IsDeleted)
                .Include(r => r.Categoria)
                .Include(r => r.Ingredientes)
                    .ThenInclude(ri => ri.Ingrediente)
                .FirstOrDefaultAsync();

            if (receita == null)
            {
                return null;
            }

            return new ReceitaDTO
            {
                Id = receita.Id,
                Nome = receita.Nome,
                Descricao = receita.Descricao,
                ImagemUrl = receita.ImagemUrl,
                Duracao = receita.Duracao,
                Dificuldade = receita.Dificuldade,
                ModoPreparacao = receita.ModoPreparacao,
                Estado = receita.Estado,
                DataSubmissao = receita.DataSubmissao,
                AutorId = receita.AutorId,
                CategoriaId = receita.CategoriaId,
                NomeCategoria = receita.Categoria.Nome,

                Ingredientes = receita.Ingredientes.Select(ri =>
                    new ReceitaIngredienteDTO
                    {
                        IngredienteId = ri.IngredienteId,
                        NomeIngrediente = ri.Ingrediente.Nome,
                        Quantidade = ri.Quantidade,
                        Unidade = ri.Unidade
                    }).ToList()
            };
        }

        // Consultar todas as receitas pendentes
        public async Task<IReadOnlyList<ReceitaDTO>> ObterPendentesAsync()
        {
            var receitas = await _context.Receitas
                .AsNoTracking()
                .Where(r => r.Estado == EstadoReceita.Pendente && !r.IsDeleted)
                .Include(r => r.Categoria)
                .Include(r => r.Ingredientes)
                    .ThenInclude(ri => ri.Ingrediente)
                .OrderBy(r => r.DataSubmissao)
                .ToListAsync();

            return receitas.Select(r => new ReceitaDTO
            {
                Id = r.Id,
                Nome = r.Nome,
                Descricao = r.Descricao,
                ImagemUrl = r.ImagemUrl,
                Duracao = r.Duracao,
                Dificuldade = r.Dificuldade,
                ModoPreparacao = r.ModoPreparacao,
                Estado = r.Estado,
                DataSubmissao = r.DataSubmissao,
                AutorId = r.AutorId,
                CategoriaId = r.CategoriaId,
                NomeCategoria = r.Categoria.Nome,

                Ingredientes = r.Ingredientes.Select(ri => new ReceitaIngredienteDTO
                {
                    IngredienteId = ri.IngredienteId,
                    NomeIngrediente = ri.Ingrediente.Nome,
                    Quantidade = ri.Quantidade,
                    Unidade = ri.Unidade
                }).ToList()

            }).ToList();
        }

        // Consultar receitas rejeitadas do autor autenticado
        public async Task<IReadOnlyList<ReceitaDTO>> ObterRejeitadasDoAutorAsync(
            string autorId)
        {
            if (string.IsNullOrWhiteSpace(autorId))
            {
                throw new InvalidOperationException(
                    "Não foi possível identificar o autor da receita.");
            }

            var receitas = await _context.Receitas
                .AsNoTracking()
                .Where(r =>
                    r.AutorId == autorId &&
                    r.Estado == EstadoReceita.Rejeitada &&
                    !r.IsDeleted)
                .Include(r => r.Categoria)
                .Include(r => r.Ingredientes)
                    .ThenInclude(ri => ri.Ingrediente)
                .OrderByDescending(r => r.DataSubmissao)
                .ToListAsync();

            return receitas.Select(r => new ReceitaDTO
            {
                Id = r.Id,
                Nome = r.Nome,
                Descricao = r.Descricao,
                ImagemUrl = r.ImagemUrl,
                Duracao = r.Duracao,
                Dificuldade = r.Dificuldade,
                ModoPreparacao = r.ModoPreparacao,
                Estado = r.Estado,
                DataSubmissao = r.DataSubmissao,
                MotivoRejeicao = r.MotivoRejeicao,
                AutorId = r.AutorId,
                CategoriaId = r.CategoriaId,
                NomeCategoria = r.Categoria.Nome,

                Ingredientes = r.Ingredientes.Select(ri => new ReceitaIngredienteDTO
                {
                    IngredienteId = ri.IngredienteId,
                    NomeIngrediente = ri.Ingrediente.Nome,
                    Quantidade = ri.Quantidade,
                    Unidade = ri.Unidade
                }).ToList()

            }).ToList();
        }

        // Editar e reenviar uma receita rejeitada
        public async Task<ReceitaDTO> EditarEReenviarAsync(
            int receitaId,
            ReceitaEditarDTO dados,
            string autorId)
        {
            // 1. Validar o autor
            if (string.IsNullOrWhiteSpace(autorId))
            {
                throw new InvalidOperationException(
                    "Não foi possível identificar o autor da receita.");
            }

            // 2. Procurar a receita e carregar os ingredientes
            var receita = await _context.Receitas
                .Include(r => r.Categoria)
                .Include(r => r.Ingredientes)
                    .ThenInclude(ri => ri.Ingrediente)
                .FirstOrDefaultAsync(r =>
                    r.Id == receitaId && !r.IsDeleted);

            if (receita == null)
            {
                throw new KeyNotFoundException(
                    "Receita não encontrada.");
            }

            // 3. Confirmar que a receita pertence ao autor autenticado
            if (receita.AutorId != autorId)
            {
                throw new UnauthorizedAccessException(
                    "Não tem autorização para editar esta receita.");
            }

            // 4. Confirmar que a receita foi rejeitada
            if (receita.Estado != EstadoReceita.Rejeitada)
            {
                throw new InvalidOperationException(
                    "Só é possível editar e reenviar receitas rejeitadas.");
            }

            // 5. Validar a categoria
            var categoria = await _context.Categorias
                .FirstOrDefaultAsync(c =>
                    c.Id == dados.CategoriaId && c.IsActive);

            if (categoria == null)
            {
                throw new InvalidOperationException(
                    "A categoria seleccionada não existe ou está inactiva.");
            }

            // 6. Validar os ingredientes
            if (dados.Ingredientes == null || !dados.Ingredientes.Any())
            {
                throw new InvalidOperationException(
                    "A receita deve conter pelo menos um ingrediente.");
            }

            var ingredientesIds = dados.Ingredientes
                .Select(i => i.IngredienteId)
                .ToList();

            if (ingredientesIds.Distinct().Count() != ingredientesIds.Count)
            {
                throw new InvalidOperationException(
                    "A receita não pode conter ingredientes repetidos.");
            }

            var ingredientesActivos = await _context.Ingredientes
                .Where(i => ingredientesIds.Contains(i.Id) && i.IsActive)
                .ToListAsync();

            if (ingredientesActivos.Count != ingredientesIds.Count)
            {
                throw new InvalidOperationException(
                    "Um ou mais ingredientes não existem ou estão inactivos.");
            }

            // 7. Validar a dificuldade
            if (!Enum.IsDefined(dados.Dificuldade))
            {
                throw new InvalidOperationException(
                    "O nível de dificuldade seleccionado é inválido.");
            }

            // 8. Validar as unidades de medida
            foreach (var ingrediente in dados.Ingredientes)
            {
                if (!Enum.IsDefined(ingrediente.Unidade))
                {
                    throw new InvalidOperationException(
                        "Uma ou mais unidades de medida são inválidas.");
                }
            }

            // 9. Actualizar os dados principais da receita
            receita.Nome = dados.Nome.Trim();
            receita.Descricao = dados.Descricao.Trim();
            receita.ImagemUrl = dados.ImagemUrl;
            receita.Duracao = dados.Duracao;
            receita.Dificuldade = dados.Dificuldade;
            receita.ModoPreparacao = dados.ModoPreparacao.Trim();
            receita.CategoriaId = dados.CategoriaId;

            // 10. Remover os ingredientes anteriores
            _context.ReceitaIngredientes.RemoveRange(receita.Ingredientes);

            receita.Ingredientes.Clear();

            // 11. Adicionar os novos ingredientes
            foreach (var item in dados.Ingredientes)
            {
                receita.Ingredientes.Add(new ReceitaIngrediente
                {
                    ReceitaId = receita.Id,
                    IngredienteId = item.IngredienteId,
                    Quantidade = item.Quantidade,
                    Unidade = item.Unidade
                });
            }

            // 12. Reenviar a receita para validação
            receita.Estado = EstadoReceita.Pendente;
            receita.DataSubmissao = DateTimeOffset.UtcNow;

            // Preservar o motivo da rejeição anterior
            // até uma nova decisão do administrador.

            await _context.SaveChangesAsync();

            // 13. Preparar a resposta
            return new ReceitaDTO
            {
                Id = receita.Id,
                Nome = receita.Nome,
                Descricao = receita.Descricao,
                ImagemUrl = receita.ImagemUrl,
                Duracao = receita.Duracao,
                Dificuldade = receita.Dificuldade,
                ModoPreparacao = receita.ModoPreparacao,
                Estado = receita.Estado,
                DataSubmissao = receita.DataSubmissao,
                AutorId = receita.AutorId,
                CategoriaId = receita.CategoriaId,
                NomeCategoria = categoria.Nome,

                Ingredientes = dados.Ingredientes.Select(item =>
                {
                    var ingrediente = ingredientesActivos
                        .First(i => i.Id == item.IngredienteId);

                    return new ReceitaIngredienteDTO
                    {
                        IngredienteId = ingrediente.Id,
                        NomeIngrediente = ingrediente.Nome,
                        Quantidade = item.Quantidade,
                        Unidade = item.Unidade
                    };
                }).ToList()
            };
        }

        // Aprovar uma receita pendente
        public async Task AprovarAsync(
            int receitaId,
            string administradorId)
        {
            // 1. Validar o administrador
            if (string.IsNullOrWhiteSpace(administradorId))
            {
                throw new InvalidOperationException(
                    "Não foi possível identificar o administrador.");
            }

            // 2. Procurar a receita e carregar os ingredientes
            var receita = await _context.Receitas
                .Include(r => r.Ingredientes)
                .FirstOrDefaultAsync(r =>
                    r.Id == receitaId && !r.IsDeleted);

            if (receita == null)
            {
                throw new KeyNotFoundException(
                    "Receita não encontrada.");
            }

            // 3. Confirmar que a receita está pendente
            if (receita.Estado != EstadoReceita.Pendente)
            {
                throw new InvalidOperationException(
                    "Só é possível aprovar receitas pendentes.");
            }

            // 4. Confirmar que possui ingredientes
            if (receita.Ingredientes == null ||
                !receita.Ingredientes.Any())
            {
                throw new InvalidOperationException(
                    "Não é possível aprovar uma receita sem ingredientes.");
            }

            // 5. Registar a aprovação
            receita.Estado = EstadoReceita.Aprovada;
            receita.DataUltimaValidacao = DateTimeOffset.UtcNow;
            receita.AdministradorResponsavelId = administradorId;
            receita.MotivoRejeicao = null;

            // 6. Guardar alterações
            await _context.SaveChangesAsync();
        }

        // Rejeitar uma receita pendente
        public async Task RejeitarAsync(
            int receitaId,
            string administradorId,
            string motivoRejeicao)
        {
            // 1. Validar o administrador
            if (string.IsNullOrWhiteSpace(administradorId))
            {
                throw new InvalidOperationException(
                    "Não foi possível identificar o administrador.");
            }

            // 2. Validar o motivo da rejeição
            if (string.IsNullOrWhiteSpace(motivoRejeicao))
            {
                throw new InvalidOperationException(
                    "O motivo da rejeição é obrigatório.");
            }

            motivoRejeicao = motivoRejeicao.Trim();

            if (motivoRejeicao.Length > 500)
            {
                throw new InvalidOperationException(
                    "O motivo da rejeição não pode ultrapassar 500 caracteres.");
            }

            // 3. Procurar a receita
            var receita = await _context.Receitas
                .FirstOrDefaultAsync(r =>
                    r.Id == receitaId && !r.IsDeleted);

            if (receita == null)
            {
                throw new KeyNotFoundException(
                    "Receita não encontrada.");
            }

            // 4. Confirmar que a receita está pendente
            if (receita.Estado != EstadoReceita.Pendente)
            {
                throw new InvalidOperationException(
                    "Só é possível rejeitar receitas pendentes.");
            }

            // 5. Registar a rejeição
            receita.Estado = EstadoReceita.Rejeitada;
            receita.DataUltimaValidacao = DateTimeOffset.UtcNow;
            receita.AdministradorResponsavelId = administradorId;
            receita.MotivoRejeicao = motivoRejeicao;

            // 6. Guardar as alterações
            await _context.SaveChangesAsync();
        }
    }
}
