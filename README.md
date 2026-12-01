#  COLHERADA

### Plataforma de partilha e gestão de receitas culinárias

O **COLHERADA** é uma aplicação web desenvolvida para permitir a partilha, consulta e gestão de receitas culinárias, promovendo a colaboração entre utilizadores através de uma plataforma organizada e intuitiva.

O projecto foi desenvolvido no âmbito da formação Code Developer, aplicando conceitos de desenvolvimento web, arquitectura em camadas, construção de APIs REST, gestão de dados, autenticação e testes automatizados.

---

## 1. Objectivo do projecto

Desenvolver uma plataforma onde os utilizadores possam submeter receitas culinárias, consultar receitas aprovadas, interagir com outros utilizadores e organizar as suas preferências gastronómicas.

A aplicação contempla também uma área de administração destinada à validação e gestão das receitas submetidas.

## 2. Funcionalidades

### Utilizadores
- Registo e autenticação de utilizadores.
- Autenticação baseada em JWT.
- Submissão de receitas.
- Consulta das receitas aprovadas.
- Gestão das próprias receitas.
- Consulta do estado de aprovação das receitas.

### Receitas
- Registo e edição de receitas.
- Associação de categorias.
- Associação de ingredientes e respectivas quantidades.
- Definição do grau de dificuldade e duração da preparação.
- Processo de aprovação e rejeição de receitas.

### Interacção
- Adicionar receitas aos favoritos.
- Comentar receitas.
- Classificar receitas.
- Consultar os favoritos do utilizador.

### Administração
- Gestão de receitas submetidas.
- Aprovação de receitas.
- Rejeição de receitas com indicação do motivo.
- Controlo do estado de validação das receitas.
- Gestão de categorias e ingredientes.

## 3. Tecnologias utilizadas

### Backend
- C#
- .NET 10
- ASP.NET Core Web API
- Entity Framework Core
- ASP.NET Core Identity
- JWT (JSON Web Token)

### Base de dados
- Microsoft SQL Server

### Frontend
- Angular
- TypeScript
- HTML5
- CSS3
- Bootstrap 5

### Testes e controlo de versões
- xUnit
- Entity Framework Core InMemory
- Git
- GitHub

## 4. Arquitectura da solução

O backend está organizado segundo uma arquitectura em camadas, promovendo a separação de responsabilidades e facilitando a manutenção e evolução da aplicação.

| Projecto | Responsabilidade |
|---|---|
| Colherada.API | Disponibilização dos endpoints REST e gestão dos pedidos HTTP. |
| Colherada.Models | Definição das entidades e enumeradores do domínio. |
| Colherada.DAL | Acesso a dados, contexto da base de dados e migrations. |
| Colherada.Services | Implementação das regras de negócio, serviços, interfaces e DTOs. |
| Colherada.Tests | Testes automatizados das funcionalidades e regras de negócio. |

O frontend Angular encontra-se actualmente numa pasta independente do repositório do backend.

## 5. Estrutura do projecto

```text
COLHERADA-APP/
|
|-- Colherada.API/
|   |-- Controllers/
|   |-- Properties/
|   |-- Program.cs
|
|-- Colherada.DAL/
|   |-- Context/
|   |-- Identity/
|   |-- Migrations/
|
|-- Colherada.Models/
|   |-- Entidades/
|   |-- Enums/
|
|-- Colherada.Services/
|   |-- DTOs/
|   |-- Implementacoes/
|   |-- Interfaces/
|
|-- Colherada.Tests/
|
|-- Colherada.slnx
|-- .gitignore
|-- README.md
```

## 6. Requisitos de instalação

Para executar o projecto localmente, são necessários:

- .NET SDK 10.
- Microsoft SQL Server.
- Visual Studio 2026 ou Visual Studio Code.
- Node.js e npm.
- Angular CLI.

## 7. Execução do backend

### 7.1. Clonar o repositório

```bash
git clone https://github.com/mussomboedson/COLHERADA-APP.git
```

### 7.2. Entrar na pasta do projecto

```bash
cd COLHERADA-APP
```

### 7.3. Configurar a aplicação

Configurar a ligação à base de dados e as definições JWT através da configuração local de desenvolvimento.

Não devem ser publicados ficheiros com palavras-passe, chaves secretas ou outras credenciais.

### 7.4. Restaurar as dependências

```bash
dotnet restore
```

### 7.5. Compilar a solução

```bash
dotnet build
```

### 7.6. Executar os testes

```bash
dotnet test
```

### 7.7. Iniciar a API

```bash
dotnet run --project Colherada.API
```

A API está configurada para utilização local através dos seguintes endereços:

- HTTPS: https://localhost:7058
- HTTP: http://localhost:5047

## 8. Execução do frontend

O frontend Angular encontra-se num projecto independente, fora da estrutura actualmente publicada neste repositório.

Para executar o frontend, é necessário aceder à respectiva pasta, instalar as dependências e iniciar o servidor de desenvolvimento:

```bash
npm install
ng serve
```

Por predefinição, a aplicação fica disponível em:

http://localhost:4200

## 9. Testes automatizados

O projecto dispõe de testes automatizados desenvolvidos com xUnit.

Na última validação efectuada:

- Total de testes: 24
- Testes aprovados: 24
- Testes falhados: 0

Para executar novamente os testes:

```bash
dotnet test
```

## 10. Estado do projecto

O COLHERADA encontra-se em desenvolvimento.

As funcionalidades implementadas estão a ser testadas e validadas, com o objectivo de garantir a consistência das regras de negócio, a segurança e a qualidade da aplicação.

## 11. Autor

**Edson Mussombo**

Projecto desenvolvido no âmbito da formação Code Developer.

## 12. Licença

Projecto académico. Não foi definida uma licença de utilização ou distribuição.