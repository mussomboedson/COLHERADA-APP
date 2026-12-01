

using Colherada.DAL.Context;
using Colherada.DAL.Identity;
using Colherada.Models.Entidades;
using Colherada.Models.Enums;
using Colherada.Services.DTOs;
using Colherada.Services.Implementacoes;
using Microsoft.EntityFrameworkCore;

namespace Colherada.Tests
{
    public class UnitTest1
    {
        // TESTE 1: Criar receita com sucesso
        [Fact]
        public async Task CriarAsync_DeveCriarReceitaComEstadoPendente()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            using var context = new ApplicationDbContext(options);

            var utilizador = new ApplicationUser
            {
                Id = "utilizador-teste",
                UserName = "teste",
                NormalizedUserName = "TESTE",
                Nome = "Utilizador de Teste"
            };

            var categoria = new Categoria { Nome = "Pratos Tradicionais" };
            var ingrediente = new Ingrediente { Nome = "Galinha" };

            context.Users.Add(utilizador);
            context.Categorias.Add(categoria);
            context.Ingredientes.Add(ingrediente);

            await context.SaveChangesAsync();

            var service = new ReceitaService(context);

            var dados = new ReceitaCriarDTO
            {
                Nome = "Moamba de Galinha",
                Descricao = "Receita tradicional angolana.",
                Duracao = 60,
                Dificuldade = Enum.GetValues<Dificuldade>()[0],
                ModoPreparacao = "Preparar os ingredientes e cozinhar.",
                CategoriaId = categoria.Id,
                Ingredientes = new List<ReceitaIngredienteCriarDTO>
                {
                    new ReceitaIngredienteCriarDTO
                    {
                        IngredienteId = ingrediente.Id,
                        Quantidade = 1,
                        Unidade = Enum.GetValues<UnidadeMedida>()[0]
                    }
                }
            };

            await service.CriarAsync(dados, utilizador.Id);

            var receitaGuardada = await context.Receitas
                .Include(r => r.Ingredientes)
                .SingleAsync();

            Assert.Equal(EstadoReceita.Pendente, receitaGuardada.Estado);
            Assert.Equal("Moamba de Galinha", receitaGuardada.Nome);
            Assert.Equal(utilizador.Id, receitaGuardada.AutorId);
            Assert.Single(receitaGuardada.Ingredientes);
        }

        // TESTE 2: Impedir criação de receita sem ingredientes
        [Fact]
        public async Task CriarAsync_SemIngredientes_DeveRejeitarCriacao()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            using var context = new ApplicationDbContext(options);

            var utilizador = new ApplicationUser
            {
                Id = "utilizador-teste",
                UserName = "teste",
                NormalizedUserName = "TESTE",
                Nome = "Utilizador de Teste"
            };

            var categoria = new Categoria { Nome = "Pratos Tradicionais" };

            context.Users.Add(utilizador);
            context.Categorias.Add(categoria);

            await context.SaveChangesAsync();

            var service = new ReceitaService(context);

            var dados = new ReceitaCriarDTO
            {
                Nome = "Receita sem Ingredientes",
                Descricao = "Teste de validação.",
                Duracao = 30,
                Dificuldade = Enum.GetValues<Dificuldade>()[0],
                ModoPreparacao = "Preparação de teste.",
                CategoriaId = categoria.Id,
                Ingredientes = new List<ReceitaIngredienteCriarDTO>()
            };

            var excecao = await Assert.ThrowsAsync<InvalidOperationException>(
                () => service.CriarAsync(dados, utilizador.Id));

            Assert.Equal(
                "A receita deve conter pelo menos um ingrediente.",
                excecao.Message);

            Assert.Empty(await context.Receitas.ToListAsync());
        }

        // TESTE 3: Impedir criação com categoria inactiva
        [Fact]
        public async Task CriarAsync_ComCategoriaInactiva_DeveRejeitarCriacao()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            using var context = new ApplicationDbContext(options);

            var categoria = new Categoria
            {
                Nome = "Categoria Inactiva",
                IsActive = false
            };

            context.Categorias.Add(categoria);

            await context.SaveChangesAsync();

            var service = new ReceitaService(context);

            var dados = new ReceitaCriarDTO
            {
                Nome = "Receita de Teste",
                Descricao = "Descrição de teste.",
                Duracao = 30,
                Dificuldade = Enum.GetValues<Dificuldade>()[0],
                ModoPreparacao = "Preparação de teste.",
                CategoriaId = categoria.Id,
                Ingredientes = new List<ReceitaIngredienteCriarDTO>()
            };

            var excecao = await Assert.ThrowsAsync<InvalidOperationException>(
                () => service.CriarAsync(dados, "utilizador-teste"));

            Assert.Equal(
                "A categoria seleccionada não existe ou está inactiva.",
                excecao.Message);

            Assert.Empty(await context.Receitas.ToListAsync());
        }

        // TESTE 4: Impedir ingredientes repetidos
        [Fact]
        public async Task CriarAsync_ComIngredientesRepetidos_DeveRejeitarCriacao()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            using var context = new ApplicationDbContext(options);

            var utilizador = new ApplicationUser
            {
                Id = "utilizador-teste",
                UserName = "teste",
                NormalizedUserName = "TESTE",
                Nome = "Utilizador de Teste"
            };

            var categoria = new Categoria { Nome = "Pratos Tradicionais" };
            var ingrediente = new Ingrediente { Nome = "Galinha" };

            context.Users.Add(utilizador);
            context.Categorias.Add(categoria);
            context.Ingredientes.Add(ingrediente);

            await context.SaveChangesAsync();

            var service = new ReceitaService(context);
            var unidade = Enum.GetValues<UnidadeMedida>()[0];

            var dados = new ReceitaCriarDTO
            {
                Nome = "Moamba de Galinha",
                Descricao = "Receita tradicional angolana.",
                Duracao = 60,
                Dificuldade = Enum.GetValues<Dificuldade>()[0],
                ModoPreparacao = "Preparar os ingredientes e cozinhar.",
                CategoriaId = categoria.Id,
                Ingredientes = new List<ReceitaIngredienteCriarDTO>
                {
                    new ReceitaIngredienteCriarDTO
                    {
                        IngredienteId = ingrediente.Id,
                        Quantidade = 1,
                        Unidade = unidade
                    },
                    new ReceitaIngredienteCriarDTO
                    {
                        IngredienteId = ingrediente.Id,
                        Quantidade = 2,
                        Unidade = unidade
                    }
                }
            };

            var excecao = await Assert.ThrowsAsync<InvalidOperationException>(
                () => service.CriarAsync(dados, utilizador.Id));

            Assert.Equal(
                "A receita não pode conter ingredientes repetidos.",
                excecao.Message);

            Assert.Empty(await context.Receitas.ToListAsync());
        }

        // TESTE 5: Impedir criação com ingrediente inactivo
        [Fact]
        public async Task CriarAsync_ComIngredienteInactivo_DeveRejeitarCriacao()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            using var context = new ApplicationDbContext(options);

            var utilizador = new ApplicationUser
            {
                Id = "utilizador-teste",
                UserName = "teste",
                NormalizedUserName = "TESTE",
                Nome = "Utilizador de Teste"
            };

            var categoria = new Categoria { Nome = "Pratos Tradicionais" };
            var ingrediente = new Ingrediente
            {
                Nome = "Galinha",
                IsActive = false
            };

            context.Users.Add(utilizador);
            context.Categorias.Add(categoria);
            context.Ingredientes.Add(ingrediente);

            await context.SaveChangesAsync();

            var service = new ReceitaService(context);

            var dados = new ReceitaCriarDTO
            {
                Nome = "Moamba de Galinha",
                Descricao = "Receita tradicional angolana.",
                Duracao = 60,
                Dificuldade = Enum.GetValues<Dificuldade>()[0],
                ModoPreparacao = "Preparar os ingredientes e cozinhar.",
                CategoriaId = categoria.Id,
                Ingredientes = new List<ReceitaIngredienteCriarDTO>
                {
                    new ReceitaIngredienteCriarDTO
                    {
                        IngredienteId = ingrediente.Id,
                        Quantidade = 1,
                        Unidade = Enum.GetValues<UnidadeMedida>()[0]
                    }
                }
            };

            var excecao = await Assert.ThrowsAsync<InvalidOperationException>(
                () => service.CriarAsync(dados, utilizador.Id));

            Assert.Equal(
                "Um ou mais ingredientes não existem ou estão inactivos.",
                excecao.Message);

            Assert.Empty(await context.Receitas.ToListAsync());
        }

        // TESTE 6: Impedir criação com ingrediente inexistente
        [Fact]
        public async Task CriarAsync_ComIngredienteInexistente_DeveRejeitarCriacao()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            using var context = new ApplicationDbContext(options);

            var utilizador = new ApplicationUser
            {
                Id = "utilizador-teste",
                UserName = "teste",
                NormalizedUserName = "TESTE",
                Nome = "Utilizador de Teste"
            };

            var categoria = new Categoria { Nome = "Pratos Tradicionais" };

            context.Users.Add(utilizador);
            context.Categorias.Add(categoria);

            await context.SaveChangesAsync();

            var service = new ReceitaService(context);

            var dados = new ReceitaCriarDTO
            {
                Nome = "Moamba de Galinha",
                Descricao = "Receita tradicional angolana.",
                Duracao = 60,
                Dificuldade = Enum.GetValues<Dificuldade>()[0],
                ModoPreparacao = "Preparar os ingredientes e cozinhar.",
                CategoriaId = categoria.Id,
                Ingredientes = new List<ReceitaIngredienteCriarDTO>
                {
                    new ReceitaIngredienteCriarDTO
                    {
                        IngredienteId = 9999,
                        Quantidade = 1,
                        Unidade = Enum.GetValues<UnidadeMedida>()[0]
                    }
                }
            };

            var excecao = await Assert.ThrowsAsync<InvalidOperationException>(
                () => service.CriarAsync(dados, utilizador.Id));

            Assert.Equal(
                "Um ou mais ingredientes não existem ou estão inactivos.",
                excecao.Message);

            Assert.Empty(await context.Receitas.ToListAsync());
        }

        // TESTE 7: Impedir criação com nível de dificuldade inválido
        [Fact]
        public async Task CriarAsync_ComDificuldadeInvalida_DeveRejeitarCriacao()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            using var context = new ApplicationDbContext(options);

            var utilizador = new ApplicationUser
            {
                Id = "utilizador-teste",
                UserName = "teste",
                NormalizedUserName = "TESTE",
                Nome = "Utilizador de Teste"
            };

            var categoria = new Categoria { Nome = "Pratos Tradicionais" };
            var ingrediente = new Ingrediente { Nome = "Galinha" };

            context.Users.Add(utilizador);
            context.Categorias.Add(categoria);
            context.Ingredientes.Add(ingrediente);

            await context.SaveChangesAsync();

            var service = new ReceitaService(context);

            var dados = new ReceitaCriarDTO
            {
                Nome = "Moamba de Galinha",
                Descricao = "Receita tradicional angolana.",
                Duracao = 60,
                Dificuldade = (Dificuldade)999,
                ModoPreparacao = "Preparar os ingredientes e cozinhar.",
                CategoriaId = categoria.Id,
                Ingredientes = new List<ReceitaIngredienteCriarDTO>
                {
                    new ReceitaIngredienteCriarDTO
                    {
                        IngredienteId = ingrediente.Id,
                        Quantidade = 1,
                        Unidade = Enum.GetValues<UnidadeMedida>()[0]
                    }
                }
            };

            var excecao = await Assert.ThrowsAsync<InvalidOperationException>(
                () => service.CriarAsync(dados, utilizador.Id));

            Assert.Equal(
                "O nível de dificuldade seleccionado é inválido.",
                excecao.Message);

            Assert.Empty(await context.Receitas.ToListAsync());
        }

        // TESTE 8: Impedir criação com unidade de medida inválida
        [Fact]
        public async Task CriarAsync_ComUnidadeInvalida_DeveRejeitarCriacao()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            using var context = new ApplicationDbContext(options);

            var utilizador = new ApplicationUser
            {
                Id = "utilizador-teste",
                UserName = "teste",
                NormalizedUserName = "TESTE",
                Nome = "Utilizador de Teste"
            };

            var categoria = new Categoria { Nome = "Pratos Tradicionais" };
            var ingrediente = new Ingrediente { Nome = "Galinha" };

            context.Users.Add(utilizador);
            context.Categorias.Add(categoria);
            context.Ingredientes.Add(ingrediente);

            await context.SaveChangesAsync();

            var service = new ReceitaService(context);

            var dados = new ReceitaCriarDTO
            {
                Nome = "Moamba de Galinha",
                Descricao = "Receita tradicional angolana.",
                Duracao = 60,
                Dificuldade = Enum.GetValues<Dificuldade>()[0],
                ModoPreparacao = "Preparar os ingredientes e cozinhar.",
                CategoriaId = categoria.Id,
                Ingredientes = new List<ReceitaIngredienteCriarDTO>
                {
                    new ReceitaIngredienteCriarDTO
                    {
                        IngredienteId = ingrediente.Id,
                        Quantidade = 1,
                        Unidade = (UnidadeMedida)999
                    }
                }
            };

            var excecao = await Assert.ThrowsAsync<InvalidOperationException>(
                () => service.CriarAsync(dados, utilizador.Id));

            Assert.Equal(
                "Uma ou mais unidades de medida são inválidas.",
                excecao.Message);

            Assert.Empty(await context.Receitas.ToListAsync());
        }

        // TESTE 9: Aprovar uma receita pendente
        [Fact]
        public async Task AprovarAsync_DeveAlterarEstadoERegistarAdministrador()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            using var context = new ApplicationDbContext(options);

            var utilizador = new ApplicationUser
            {
                Id = "utilizador-teste",
                UserName = "teste",
                NormalizedUserName = "TESTE",
                Nome = "Utilizador de Teste"
            };

            var administrador = new ApplicationUser
            {
                Id = "administrador-teste",
                UserName = "admin",
                NormalizedUserName = "ADMIN",
                Nome = "Administrador de Teste"
            };

            var categoria = new Categoria { Nome = "Pratos Tradicionais" };
            var ingrediente = new Ingrediente { Nome = "Galinha" };

            context.Users.AddRange(utilizador, administrador);
            context.Categorias.Add(categoria);
            context.Ingredientes.Add(ingrediente);

            await context.SaveChangesAsync();

            var receita = new Receita
            {
                Nome = "Moamba de Galinha",
                Descricao = "Receita tradicional angolana.",
                Duracao = 60,
                Dificuldade = Enum.GetValues<Dificuldade>()[0],
                ModoPreparacao = "Preparar os ingredientes e cozinhar.",
                Estado = EstadoReceita.Pendente,
                DataSubmissao = DateTimeOffset.UtcNow,
                AutorId = utilizador.Id,
                CategoriaId = categoria.Id,
                Categoria = categoria,
                MotivoRejeicao = "Motivo de rejeição anterior",
                IsDeleted = false,
                Ingredientes = new List<ReceitaIngrediente>
                {
                    new ReceitaIngrediente
                    {
                        IngredienteId = ingrediente.Id,
                        Ingrediente = ingrediente,
                        Quantidade = 1,
                        Unidade = Enum.GetValues<UnidadeMedida>()[0]
                    }
                }
            };

            context.Receitas.Add(receita);
            await context.SaveChangesAsync();

            var service = new ReceitaService(context);

            await service.AprovarAsync(receita.Id, administrador.Id);

            var receitaActualizada = await context.Receitas
                .SingleAsync(r => r.Id == receita.Id);

            Assert.Equal(EstadoReceita.Aprovada, receitaActualizada.Estado);
            Assert.Equal(administrador.Id, receitaActualizada.AdministradorResponsavelId);
            Assert.NotNull(receitaActualizada.DataUltimaValidacao);
            Assert.Null(receitaActualizada.MotivoRejeicao);
        }

        // TESTE 10: Rejeitar uma receita pendente
        [Fact]
        public async Task RejeitarAsync_DeveAlterarEstadoERegistarMotivo()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            using var context = new ApplicationDbContext(options);

            var utilizador = new ApplicationUser
            {
                Id = "utilizador-teste",
                UserName = "teste",
                NormalizedUserName = "TESTE",
                Nome = "Utilizador de Teste"
            };

            var administrador = new ApplicationUser
            {
                Id = "administrador-teste",
                UserName = "admin",
                NormalizedUserName = "ADMIN",
                Nome = "Administrador de Teste"
            };

            var categoria = new Categoria { Nome = "Pratos Tradicionais" };

            context.Users.AddRange(utilizador, administrador);
            context.Categorias.Add(categoria);

            await context.SaveChangesAsync();

            var receita = new Receita
            {
                Nome = "Moamba de Galinha",
                Descricao = "Receita tradicional angolana.",
                Duracao = 60,
                Dificuldade = Enum.GetValues<Dificuldade>()[0],
                ModoPreparacao = "Preparar os ingredientes e cozinhar.",
                Estado = EstadoReceita.Pendente,
                DataSubmissao = DateTimeOffset.UtcNow,
                AutorId = utilizador.Id,
                CategoriaId = categoria.Id,
                Categoria = categoria,
                IsDeleted = false
            };

            context.Receitas.Add(receita);
            await context.SaveChangesAsync();

            var service = new ReceitaService(context);

            var motivo = "  Falta indicar a quantidade de alguns ingredientes.  ";

            await service.RejeitarAsync(receita.Id, administrador.Id, motivo);

            var receitaActualizada = await context.Receitas
                .SingleAsync(r => r.Id == receita.Id);

            Assert.Equal(EstadoReceita.Rejeitada, receitaActualizada.Estado);
            Assert.Equal(administrador.Id, receitaActualizada.AdministradorResponsavelId);
            Assert.NotNull(receitaActualizada.DataUltimaValidacao);
            Assert.Equal(
                "Falta indicar a quantidade de alguns ingredientes.",
                receitaActualizada.MotivoRejeicao);
        }

        // TESTE 11: Impedir aprovação de uma receita já aprovada
        [Fact]
        public async Task AprovarAsync_ComReceitaJaAprovada_DeveRejeitarOperacao()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            using var context = new ApplicationDbContext(options);

            var receita = new Receita
            {
                Nome = "Receita já aprovada",
                Descricao = "Teste.",
                Duracao = 30,
                ModoPreparacao = "Preparação de teste.",
                Estado = EstadoReceita.Aprovada,
                DataSubmissao = DateTimeOffset.UtcNow,
                AutorId = "utilizador-teste",
                CategoriaId = 1,
                IsDeleted = false
            };

            context.Receitas.Add(receita);
            await context.SaveChangesAsync();

            var service = new ReceitaService(context);

            var excecao = await Assert.ThrowsAsync<InvalidOperationException>(
                () => service.AprovarAsync(receita.Id, "administrador-teste"));

            Assert.Equal(
                "Só é possível aprovar receitas pendentes.",
                excecao.Message);

            Assert.Equal(EstadoReceita.Aprovada, receita.Estado);
        }

        // TESTE 12: Impedir rejeição de uma receita já rejeitada
        [Fact]
        public async Task RejeitarAsync_ComReceitaJaRejeitada_DeveRejeitarOperacao()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            using var context = new ApplicationDbContext(options);

            var receita = new Receita
            {
                Nome = "Receita já rejeitada",
                Descricao = "Teste.",
                Duracao = 30,
                ModoPreparacao = "Preparação de teste.",
                Estado = EstadoReceita.Rejeitada,
                DataSubmissao = DateTimeOffset.UtcNow,
                AutorId = "utilizador-teste",
                CategoriaId = 1,
                MotivoRejeicao = "Motivo anterior",
                IsDeleted = false
            };

            context.Receitas.Add(receita);
            await context.SaveChangesAsync();

            var service = new ReceitaService(context);

            var excecao = await Assert.ThrowsAsync<InvalidOperationException>(
                () => service.RejeitarAsync(
                    receita.Id,
                    "administrador-teste",
                    "Novo motivo"));

            Assert.Equal(
                "Só é possível rejeitar receitas pendentes.",
                excecao.Message);

            Assert.Equal(EstadoReceita.Rejeitada, receita.Estado);
            Assert.Equal("Motivo anterior", receita.MotivoRejeicao);
        }

        // TESTE 13: Impedir aprovação sem identificar o administrador
        [Fact]
        public async Task AprovarAsync_SemAdministrador_DeveRejeitarOperacao()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            using var context = new ApplicationDbContext(options);

            var service = new ReceitaService(context);

            var excecao = await Assert.ThrowsAsync<InvalidOperationException>(
                () => service.AprovarAsync(1, ""));

            Assert.Equal(
                "Não foi possível identificar o administrador.",
                excecao.Message);

            Assert.Empty(await context.Receitas.ToListAsync());
        }

        // TESTE 14: Impedir rejeição sem motivo
        [Fact]
        public async Task RejeitarAsync_SemMotivo_DeveRejeitarOperacao()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            using var context = new ApplicationDbContext(options);

            var service = new ReceitaService(context);

            var excecao = await Assert.ThrowsAsync<InvalidOperationException>(
                () => service.RejeitarAsync(
                    1,
                    "administrador-teste",
                    "   "));

            Assert.Equal(
                "O motivo da rejeição é obrigatório.",
                excecao.Message);

            Assert.Empty(await context.Receitas.ToListAsync());
        }

        // TESTE 15: Impedir rejeição sem identificar o administrador
        [Fact]
        public async Task RejeitarAsync_SemAdministrador_DeveRejeitarOperacao()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            using var context = new ApplicationDbContext(options);

            var service = new ReceitaService(context);

            var excecao = await Assert.ThrowsAsync<InvalidOperationException>(
                () => service.RejeitarAsync(1, "", "Motivo de teste"));

            Assert.Equal(
                "Não foi possível identificar o administrador.",
                excecao.Message);

            Assert.Empty(await context.Receitas.ToListAsync());
        }

        // TESTE 16: Impedir rejeição com motivo superior a 500 caracteres
        [Fact]
        public async Task RejeitarAsync_ComMotivoSuperiorA500Caracteres_DeveRejeitarOperacao()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            using var context = new ApplicationDbContext(options);

            var service = new ReceitaService(context);

            var motivo = new string('A', 501);

            var excecao = await Assert.ThrowsAsync<InvalidOperationException>(
                () => service.RejeitarAsync(
                    1,
                    "administrador-teste",
                    motivo));

            Assert.Equal(
                "O motivo da rejeição não pode ultrapassar 500 caracteres.",
                excecao.Message);

            Assert.Empty(await context.Receitas.ToListAsync());
        }

        // TESTE 17: Impedir aprovação de receita sem ingredientes
        [Fact]
        public async Task AprovarAsync_SemIngredientes_DeveRejeitarOperacao()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            using var context = new ApplicationDbContext(options);

            var receita = new Receita
            {
                Nome = "Receita sem ingredientes",
                Descricao = "Teste de validação.",
                Duracao = 30,
                ModoPreparacao = "Preparação de teste.",
                Estado = EstadoReceita.Pendente,
                DataSubmissao = DateTimeOffset.UtcNow,
                AutorId = "utilizador-teste",
                CategoriaId = 1,
                IsDeleted = false,
                Ingredientes = new List<ReceitaIngrediente>()
            };

            context.Receitas.Add(receita);
            await context.SaveChangesAsync();

            var service = new ReceitaService(context);

            var excecao = await Assert.ThrowsAsync<InvalidOperationException>(
                () => service.AprovarAsync(
                    receita.Id,
                    "administrador-teste"));

            Assert.Equal(
                "Não é possível aprovar uma receita sem ingredientes.",
                excecao.Message);

            Assert.Equal(EstadoReceita.Pendente, receita.Estado);
            Assert.Null(receita.DataUltimaValidacao);
        }

        // TESTE 18: Impedir aprovação de uma receita inexistente
        [Fact]
        public async Task AprovarAsync_ComReceitaInexistente_DeveRejeitarOperacao()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            using var context = new ApplicationDbContext(options);

            var service = new ReceitaService(context);

            var excecao = await Assert.ThrowsAsync<KeyNotFoundException>(
                () => service.AprovarAsync(
                    9999,
                    "administrador-teste"));

            Assert.Equal(
                "Receita não encontrada.",
                excecao.Message);

            Assert.Empty(await context.Receitas.ToListAsync());
        }
    }
}
