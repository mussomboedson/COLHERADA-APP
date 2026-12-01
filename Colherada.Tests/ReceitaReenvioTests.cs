using Colherada.DAL.Context;
using Colherada.Models.Entidades;
using Colherada.Models.Enums;
using Colherada.Services.DTOs;
using Colherada.Services.Implementacoes;
using Microsoft.EntityFrameworkCore;

namespace Colherada.Tests
{
    public class ReceitaReenvioTests
    {
        // TESTE 19: Reenviar uma receita rejeitada com sucesso
        [Fact]
        public async Task EditarEReenviarAsync_DeveActualizarReceitaEAlterarEstadoParaPendente()
        {
            using var context = await CriarContextoAsync();

            var receitaOriginal = await context.Receitas
                .Include(r => r.Ingredientes)
                .SingleAsync();

            var dataSubmissaoAnterior = receitaOriginal.DataSubmissao;

            var service = new ReceitaService(context);

            var dados = CriarDadosEdicao(
                context.Ingredientes.Single(i => i.Nome == "Batata").Id);

            var resultado = await service.EditarEReenviarAsync(
                receitaOriginal.Id,
                dados,
                "utilizador-teste");

            var receitaActualizada = await context.Receitas
                .Include(r => r.Ingredientes)
                .SingleAsync();

            Assert.Equal(EstadoReceita.Pendente, receitaActualizada.Estado);

            Assert.Equal("Moamba de Galinha Actualizada", receitaActualizada.Nome);

            Assert.Equal(
                "Descrição actualizada da receita.",
                receitaActualizada.Descricao);

            Assert.Equal(45, receitaActualizada.Duracao);

            Assert.Equal(
                "Nova preparação da receita.",
                receitaActualizada.ModoPreparacao);

            Assert.NotEqual(
                dataSubmissaoAnterior,
                receitaActualizada.DataSubmissao);

            Assert.Equal(
                "Falta indicar as quantidades dos ingredientes.",
                receitaActualizada.MotivoRejeicao);

            Assert.Equal(
                EstadoReceita.Pendente,
                resultado.Estado);

            Assert.Single(receitaActualizada.Ingredientes);

            Assert.Equal(
                "Batata",
                (await context.Ingredientes.FindAsync(
                    receitaActualizada.Ingredientes.First().IngredienteId))!.Nome);
        }

        // TESTE 20: Impedir que um utilizador edite a receita de outro
        [Fact]
        public async Task EditarEReenviarAsync_ComAutorDiferente_DeveRejeitarOperacao()
        {
            using var context = await CriarContextoAsync();

            var receita = await context.Receitas.SingleAsync();

            var service = new ReceitaService(context);

            var dados = CriarDadosEdicao(
                context.Ingredientes.First().Id);

            var excecao = await Assert.ThrowsAsync<UnauthorizedAccessException>(
                () => service.EditarEReenviarAsync(
                    receita.Id,
                    dados,
                    "outro-utilizador"));

            Assert.Equal(
                "Não tem autorização para editar esta receita.",
                excecao.Message);

            Assert.Equal(
                EstadoReceita.Rejeitada,
                receita.Estado);
        }

        // TESTE 21: Impedir edição de uma receita já aprovada
        [Fact]
        public async Task EditarEReenviarAsync_ComReceitaAprovada_DeveRejeitarOperacao()
        {
            using var context = await CriarContextoAsync(
                EstadoReceita.Aprovada);

            var receita = await context.Receitas.SingleAsync();

            var service = new ReceitaService(context);

            var dados = CriarDadosEdicao(
                context.Ingredientes.First().Id);

            var excecao = await Assert.ThrowsAsync<InvalidOperationException>(
                () => service.EditarEReenviarAsync(
                    receita.Id,
                    dados,
                    "utilizador-teste"));

            Assert.Equal(
                "Só é possível editar e reenviar receitas rejeitadas.",
                excecao.Message);

            Assert.Equal(
                EstadoReceita.Aprovada,
                receita.Estado);
        }

        // TESTE 22: Impedir edição de uma receita inexistente
        [Fact]
        public async Task EditarEReenviarAsync_ComReceitaInexistente_DeveRejeitarOperacao()
        {
            using var context = await CriarContextoAsync();

            var service = new ReceitaService(context);

            var dados = CriarDadosEdicao(
                context.Ingredientes.First().Id);

            var excecao = await Assert.ThrowsAsync<KeyNotFoundException>(
                () => service.EditarEReenviarAsync(
                    9999,
                    dados,
                    "utilizador-teste"));

            Assert.Equal(
                "Receita não encontrada.",
                excecao.Message);
        }

        // TESTE 23: Impedir reenvio sem ingredientes
        [Fact]
        public async Task EditarEReenviarAsync_SemIngredientes_DeveRejeitarOperacao()
        {
            using var context = await CriarContextoAsync();

            var receita = await context.Receitas.SingleAsync();

            var service = new ReceitaService(context);

            var dados = CriarDadosEdicao(
                context.Ingredientes.First().Id);

            dados.Ingredientes = new List<ReceitaIngredienteCriarDTO>();

            var excecao = await Assert.ThrowsAsync<InvalidOperationException>(
                () => service.EditarEReenviarAsync(
                    receita.Id,
                    dados,
                    "utilizador-teste"));

            Assert.Equal(
                "A receita deve conter pelo menos um ingrediente.",
                excecao.Message);

            Assert.Equal(
                EstadoReceita.Rejeitada,
                receita.Estado);
        }

        // TESTE 24: Impedir reenvio com categoria inactiva
        [Fact]
        public async Task EditarEReenviarAsync_ComCategoriaInactiva_DeveRejeitarOperacao()
        {
            using var context = await CriarContextoAsync();

            var receita = await context.Receitas.SingleAsync();

            var categoriaInactiva = new Categoria
            {
                Nome = "Categoria Inactiva",
                IsActive = false
            };

            context.Categorias.Add(categoriaInactiva);
            await context.SaveChangesAsync();

            var service = new ReceitaService(context);

            var dados = CriarDadosEdicao(
                context.Ingredientes.First().Id);

            dados.CategoriaId = categoriaInactiva.Id;

            var excecao = await Assert.ThrowsAsync<InvalidOperationException>(
                () => service.EditarEReenviarAsync(
                    receita.Id,
                    dados,
                    "utilizador-teste"));

            Assert.Equal(
                "A categoria seleccionada não existe ou está inactiva.",
                excecao.Message);

            Assert.Equal(
                EstadoReceita.Rejeitada,
                receita.Estado);
        }

        // MÉTODO AUXILIAR: Criar contexto de teste
        private static async Task<ApplicationDbContext> CriarContextoAsync(
            EstadoReceita estado = EstadoReceita.Rejeitada)
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            var context = new ApplicationDbContext(options);

            var categoria = new Categoria
            {
                Nome = "Pratos Tradicionais"
            };

            var ingredienteOriginal = new Ingrediente
            {
                Nome = "Galinha"
            };

            var ingredienteNovo = new Ingrediente
            {
                Nome = "Batata"
            };

            context.Categorias.Add(categoria);

            context.Ingredientes.AddRange(
                ingredienteOriginal,
                ingredienteNovo);

            await context.SaveChangesAsync();

            var receita = new Receita
            {
                Nome = "Moamba de Galinha",
                Descricao = "Receita tradicional angolana.",
                Duracao = 60,
                Dificuldade = Enum.GetValues<Dificuldade>()[0],
                ModoPreparacao = "Preparação original.",
                Estado = estado,
                DataSubmissao = DateTimeOffset.UtcNow.AddDays(-2),
                AutorId = "utilizador-teste",
                CategoriaId = categoria.Id,
                Categoria = categoria,
                MotivoRejeicao = "Falta indicar as quantidades dos ingredientes.",
                IsDeleted = false,

                Ingredientes = new List<ReceitaIngrediente>
                {
                    new ReceitaIngrediente
                    {
                        IngredienteId = ingredienteOriginal.Id,
                        Ingrediente = ingredienteOriginal,
                        Quantidade = 1,
                        Unidade = Enum.GetValues<UnidadeMedida>()[0]
                    }
                }
            };

            context.Receitas.Add(receita);

            await context.SaveChangesAsync();

            return context;
        }

        // MÉTODO AUXILIAR: Criar dados para edição
        private static ReceitaEditarDTO CriarDadosEdicao(int ingredienteId)
        {
            return new ReceitaEditarDTO
            {
                Nome = "Moamba de Galinha Actualizada",
                Descricao = "Descrição actualizada da receita.",
                Duracao = 45,
                Dificuldade = Enum.GetValues<Dificuldade>()[0],
                ModoPreparacao = "Nova preparação da receita.",
                CategoriaId = 1,

                Ingredientes = new List<ReceitaIngredienteCriarDTO>
                {
                    new ReceitaIngredienteCriarDTO
                    {
                        IngredienteId = ingredienteId,
                        Quantidade = 2,
                        Unidade = Enum.GetValues<UnidadeMedida>()[0]
                    }
                }
            };
        }
    }
}
