using Colherada.DAL.Identity;
using Colherada.Services.DTOs;
using Colherada.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Colherada.Services.Implementacoes
{
    public class AutenticacaoService : IAutenticacaoService
    {
        // Dependências necessárias para gerir os utilizadores
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IConfiguration _configuration;

        // Construtor
        public AutenticacaoService(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IConfiguration configuration)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _configuration = configuration;
        }

        // Registo de um novo utilizador
        public async Task<IdentityResult> RegistarAsync(RegistoUtilizadorDTO dados)
        {
            var utilizador = new ApplicationUser
            {
                UserName = dados.Email.Trim(),
                Email = dados.Email.Trim(),
                Nome = dados.Nome.Trim()
            };

            var resultado = await _userManager.CreateAsync(
    utilizador,
    dados.PalavraPasse
);

            if (resultado.Succeeded)
            {
                var resultadoPerfil = await _userManager.AddToRoleAsync(
                    utilizador,
                    "Utilizador"
                );

                if (!resultadoPerfil.Succeeded)
                {
                    await _userManager.DeleteAsync(utilizador);
                    return resultadoPerfil;
                }
            }

            return resultado;
        }

        // Autenticação de um utilizador
        public async Task<RespostaAutenticacaoDTO?> AutenticarAsync(LoginUtilizadorDTO dados)
        {
            // Procurar utilizador pelo email
            var utilizador = await _userManager.FindByEmailAsync(dados.Email.Trim());

            if (utilizador == null)
                return null;

            // Verificar a palavra-passe
            var resultado = await _signInManager.CheckPasswordSignInAsync(
                utilizador,
                dados.PalavraPasse,
                lockoutOnFailure: true
            );

            if (!resultado.Succeeded)
                return null;

            // Obter os perfis do utilizador
            var perfis = await _userManager.GetRolesAsync(utilizador);

            // Obter configurações JWT
            var jwtKey = _configuration["Jwt:Key"]
                ?? throw new InvalidOperationException("A chave JWT não foi configurada.");

            var jwtIssuer = _configuration["Jwt:Issuer"]
                ?? throw new InvalidOperationException("O emissor JWT não foi configurado.");

            var jwtAudience = _configuration["Jwt:Audience"]
                ?? throw new InvalidOperationException("O destinatário JWT não foi configurado.");

            // Definir a chave de assinatura
            var chave = new SymmetricSecurityKey(
                Convert.FromBase64String(jwtKey)
            );

            var credenciais = new SigningCredentials(
                chave,
                SecurityAlgorithms.HmacSha256
            );

            // Criar as informações do utilizador no token
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, utilizador.Id),
                new Claim(ClaimTypes.Name, utilizador.Nome),
                new Claim(ClaimTypes.Email, utilizador.Email!)
            };

            // Adicionar os perfis ao token
            foreach (var perfil in perfis)
            {
                claims.Add(new Claim(ClaimTypes.Role, perfil));
            }

            // Definir validade do token
            var dataExpiracao = DateTimeOffset.UtcNow.AddHours(2);

            // Criar o token JWT
            var token = new JwtSecurityToken(
                issuer: jwtIssuer,
                audience: jwtAudience,
                claims: claims,
                expires: dataExpiracao.UtcDateTime,
                signingCredentials: credenciais
            );

            // Converter o token para texto
            var tokenTexto = new JwtSecurityTokenHandler().WriteToken(token);

            // Devolver os dados da autenticação
            return new RespostaAutenticacaoDTO
            {
                Token = tokenTexto,
                DataExpiracao = dataExpiracao,
                UtilizadorId = utilizador.Id,
                Nome = utilizador.Nome,
                Email = utilizador.Email!,
                Perfis = perfis
            };
        }
    }
}