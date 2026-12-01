using Colherada.DAL.Context;
using Colherada.DAL.Identity;
using Colherada.Services.Implementacoes;
using Colherada.Services.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);


// 1. Configuração dos serviços

builder.Services.AddControllers();


// Configuração CORS para permitir a comunicação com o Angular

builder.Services.AddCors(options =>
{
    options.AddPolicy("AngularFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});


builder.Services.AddScoped<IAutenticacaoService, AutenticacaoService>();
builder.Services.AddScoped<ICategoriaService, CategoriaService>();
builder.Services.AddScoped<IIngredienteService, IngredienteService>();
builder.Services.AddScoped<IReceitaService, ReceitaService>();
builder.Services.AddScoped<IComentarioService, ComentarioService>();
builder.Services.AddScoped<IClassificacaoService, ClassificacaoService>();
builder.Services.AddScoped<IFavoritoService, FavoritoService>();


// 2. Configuração do OpenAPI e Swagger

builder.Services.AddOpenApi();

builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Description = "Introduza o token JWT recebido no login.",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT"
    });

    options.AddSecurityRequirement(document =>
        new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("Bearer", document)] = []
        });
});


// 3. Configuração da ligação à base de dados

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("ColheradaConnection")
    )
);


// 4. Configuração do ASP.NET Core Identity

builder.Services.AddIdentityCore<ApplicationUser>(options =>
{
    // Política de palavras-passe

    options.Password.RequiredLength = 8;
    options.Password.RequireDigit = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = true;

    // Configuração dos utilizadores

    options.User.RequireUniqueEmail = true;

    // Bloqueio após tentativas falhadas

    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
    options.Lockout.AllowedForNewUsers = true;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddSignInManager()
.AddDefaultTokenProviders();


// 5. Obtenção das configurações JWT

var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException(
        "A chave JWT não foi configurada."
    );

var jwtIssuer = builder.Configuration["Jwt:Issuer"]
    ?? throw new InvalidOperationException(
        "O emissor JWT não foi configurado."
    );

var jwtAudience = builder.Configuration["Jwt:Audience"]
    ?? throw new InvalidOperationException(
        "O destinatário JWT não foi configurado."
    );


// 6. Configuração da autenticação JWT

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme =
        JwtBearerDefaults.AuthenticationScheme;

    options.DefaultChallengeScheme =
        JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,

        IssuerSigningKey = new SymmetricSecurityKey(
            Convert.FromBase64String(jwtKey)
        ),

        ValidateIssuer = true,
        ValidIssuer = jwtIssuer,

        ValidateAudience = true,
        ValidAudience = jwtAudience,

        ValidateLifetime = true,

        ClockSkew = TimeSpan.FromMinutes(1)
    };
});


// 7. Configuração da autorização

builder.Services.AddAuthorization();


// 8. Construção da aplicação

var app = builder.Build();


// 9. Criação dos perfis e atribuição do perfil predefinido

using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider
        .GetRequiredService<RoleManager<IdentityRole>>();

    var userManager = scope.ServiceProvider
        .GetRequiredService<UserManager<ApplicationUser>>();

    string[] perfis = { "Utilizador", "Administrador" };


    // Criar os perfis, caso ainda não existam.

    foreach (var perfil in perfis)
    {
        if (!await roleManager.RoleExistsAsync(perfil))
        {
            var resultado = await roleManager.CreateAsync(
                new IdentityRole(perfil)
            );

            if (!resultado.Succeeded)
            {
                throw new InvalidOperationException(
                    $"Não foi possível criar o perfil {perfil}."
                );
            }
        }
    }


    // Atribuir o perfil Utilizador às contas sem perfil.

    var utilizadores = userManager.Users.ToList();

    foreach (var utilizador in utilizadores)
    {
        var perfisUtilizador =
            await userManager.GetRolesAsync(utilizador);

        if (!perfisUtilizador.Any())
        {
            var resultado = await userManager.AddToRoleAsync(
                utilizador,
                "Utilizador"
            );

            if (!resultado.Succeeded)
            {
                throw new InvalidOperationException(
                    $"Não foi possível atribuir um perfil ao utilizador {utilizador.Email}."
                );
            }
        }
    }
}


// 10. Configuração do ambiente de desenvolvimento

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwagger();

    app.UseSwaggerUI();
}


// 11. Configuração do pipeline HTTP

app.UseHttpsRedirection();

// Permitir a comunicação com o frontend Angular
app.UseCors("AngularFrontend");

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();