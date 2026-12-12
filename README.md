# 🎬 CineSenai API — Projeto Base

API base em **.NET 10** para o projeto **CineSenai**. Ela já vem com:

- 🔐 **Login com JWT** (token com validade de 10h)
- 📘 **Swagger** com o botão **Authorize** (cadeado) para testar rotas protegidas
- 👤 **CRUD de Usuário pronto**
- 🎬 **Filmes pronto** (CRUD + upload de pôster)
- 🏛️ **Salas pronto** (gera os assentos automaticamente)
- 🕐 **Sessões, Reservas, Avaliações e Admin prontos** — a API atende todas as rotas do front

> 🗺️ O mapa de todas as rotas, com body, resposta e explicação dos DTOs, está em **[ROTAS.md](ROTAS.md)**.

---

## 📁 Estrutura do projeto

```
API_CINESENAI/
├── Contexts/        → CineSenaiContext (a "ponte" com o banco)
├── Controllers/     → as rotas da API (Auth, Usuario, Filme, Sala, Sessao, Reserva, Avaliacao, Admin)
├── DTO/             → o que entra e sai da API (+ Conversoes.cs: Model → DTO)
├── Interfaces/      → os contratos (o QUE cada repositório faz)
├── Models/          → as classes que representam as tabelas
├── Repositories/    → as consultas no banco (o COMO)
├── postman/         → coleção para testar no Postman
├── wwwroot/imagens/ → pôsteres enviados pelo upload
├── Program.cs       → configuração: banco, JWT, Swagger, injeção de dependência
├── ROTAS.md         → mapa de rotas que o front espera
└── appsettings.json → connection string e chave do JWT
```

### Como uma requisição anda pela API

```
Cliente (Swagger/Postman)
      ↓
Controller   → recebe a requisição e devolve o status (200, 201, 404…)
      ↓
Interface    → contrato
      ↓
Repository   → faz a consulta com o Entity Framework
      ↓
Context      → conversa com o SQL Server
```

---

## 🚀 Como rodar

### 1. Pré-requisitos
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server com o banco **CineSenai**
- Ferramenta do Entity Framework (só uma vez por máquina):

```bash
dotnet tool install --global dotnet-ef
```

### 2. Configurar a conexão
Abra o `appsettings.json` e ajuste a connection string **CineSenai** para o seu banco:

```json
"ConnectionStrings": {
  "CineSenai": "Server=localhost;Database=CineSenai;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

> ⚠️ A string do servidor da turma será enviada pelo professor. **Nunca faça commit dela no GitHub.**

### 3. Criar o primeiro ADMIN
Com a API rodando (passo 4), no Swagger use **POST /api/auth/cadastro** (todo cadastro entra como `USUARIO`):

```json
{ "nome": "Administrador", "email": "admin@cinesenai.com", "senha": "123456" }
```

Depois promova esse usuário a ADMIN direto no banco (só uma vez):

```sql
UPDATE usuarios SET cargo = 'ADMIN' WHERE email = 'admin@cinesenai.com';
```

> 🔒 A senha **nunca** é salva como texto: a API grava só o hash na coluna `senha_hash`.

### 🗄️ Banco: mock local (SQLite) ou SQL Server

No `appsettings.json`, a chave `Banco:UsarBancoProducao` escolhe o banco:

| Valor | O que faz |
|---|---|
| `0` (padrão) | Usa **só o mock**: um SQLite local com dados de exemplo, sem precisar de SQL Server |
| `1` | Tenta o SQL Server da connection string `CineSenai`. Se ele estiver **fora**, cai no SQLite local |

```json
"Banco": {
  "UsarBancoProducao": 0
}
```

O SQLite fica no arquivo **`cinesenai-local.db`**, na pasta do projeto. Na primeira vez ele é criado já com dados de exemplo, e tudo que vocês cadastrarem fica salvo nele.

**Logins de teste** (todos com a senha `123456`):

| E-mail | Cargo |
|---|---|
| admin@cinesenai.com | ADMIN |
| juliana@cinesenai.com | ADMIN |
| user@cinesenai.com | USUARIO |
| maria@cinesenai.com | USUARIO |
| joao@cinesenai.com | USUARIO |
| ana@cinesenai.com | USUARIO |
| pedro@cinesenai.com | USUARIO |

**O que mais vem pronto:** 15 filmes (de todos os gêneros, com pôster), 7 salas com os assentos, 25 sessões (hoje, amanhã e depois de amanhã), 8 reservas (uma cancelada) e 10 avaliações.

Para recomeçar do zero, pare a API e apague o `cinesenai-local.db`. Ao subir de novo, ele é recriado.

> ⚠️ Os dados do SQLite ficam **só na sua máquina** e não vão para o SQL Server. O console mostra qual banco está em uso quando a API sobe.

### 4. Rodar a API
```bash
dotnet restore
dotnet run
```
O Swagger abre em **http://localhost:5046/swagger**.

---

## 🔐 Testando o login no Swagger

1. Em **POST /api/auth/login**, envie:
   ```json
   { "email": "admin@cinesenai.com", "senha": "123456" }
   ```
2. A resposta vem assim: `{ "token": "...", "nome": "Administrador", "cargo": "ADMIN" }`. Copie o `token`.
3. Clique em **Authorize** 🔒 (canto superior direito) e cole **só o token**, sem a palavra Bearer.
4. Agora as rotas protegidas funcionam.

---

## 🔐 Rotas prontas

| Método | Rota | Acesso | O que faz |
|---|---|---|---|
| POST | `/api/auth/login` | 🌐 livre | Login → `{ token, nome, cargo }` |
| POST | `/api/auth/cadastro` | 🌐 livre | Cadastro público (cargo `USUARIO`) → `{ token, nome, cargo }` |
| GET | `/api/Usuario` | 🔑 token | Lista todos |
| GET | `/api/Usuario/{id}` | 🔑 token | Busca por Id |
| POST | `/api/Usuario` | 🌐 livre | Cadastra escolhendo o cargo |
| PUT | `/api/Usuario/{id}` | 🔑 token | Atualiza |
| DELETE | `/api/Usuario/{id}` | 👑 ADMIN | Apaga |
| GET | `/api/filmes` | 🌐 livre | Lista os filmes |
| GET | `/api/filmes/{id}` | 🌐 livre | Busca por Id |
| POST | `/api/filmes` | 🌐 livre | Cadastra |
| PUT | `/api/filmes/{id}` | 🌐 livre | Atualiza |
| DELETE | `/api/filmes/{id}` | 👑 ADMIN | Apaga |
| POST | `/api/filmes/{id}/imagem` | 🌐 livre | Upload do pôster (form-data, campo `imagem`) |
| DELETE | `/api/filmes/{id}/imagem` | 🌐 livre | Remove o pôster |
| GET | `/api/salas` | 🌐 livre | Lista as salas |
| GET | `/api/salas/{id}` | 🌐 livre | Busca por Id |
| POST | `/api/salas` | 🌐 livre | Cadastra e gera os assentos (A1, A2…) |
| DELETE | `/api/salas/{id}` | 👑 ADMIN | Apaga (409 se tiver sessões) |
| GET | `/api/sessoes?data=&filmeId=` | 🌐 livre | Lista (filtros opcionais) |
| GET | `/api/sessoes/{id}` | 🌐 livre | Sessão com filme e sala |
| GET | `/api/sessoes/{id}/assentos` | 🌐 livre | Mapa de assentos com `disponivel` |
| POST | `/api/sessoes` | 🌐 livre | Cadastra (409 se a sala já tem sessão no horário) |
| DELETE | `/api/sessoes/{id}` | 👑 ADMIN | Apaga (409 se tiver reservas) |
| POST | `/api/reservas` | 🔑 token | Reserva assentos (409 se ocupado) |
| GET | `/api/reservas/minhas` | 🔑 token | Reservas do usuário logado |
| DELETE | `/api/reservas/{id}` | 🔑 token | Cancela (dono ou ADMIN) — não apaga |
| GET | `/api/filmes/{id}/avaliacoes` | 🌐 livre | Avaliações do filme |
| POST | `/api/filmes/{id}/avaliacoes` | 🔑 token | Avalia (nota 1 a 5, uma por usuário) |
| GET | `/api/admin/reservas` | 🌐 livre | Todas as reservas |
| GET | `/api/admin/relatorios` | 🌐 livre | Total de reservas ativas, receita e reservas por filme |
| PATCH | `/api/admin/usuarios/{id}/promover` | 🌐 livre | Muda o cargo para ADMIN |

> 🔓 Só as rotas **DELETE** pedem ADMIN. Reservas e avaliar filme pedem token (🔑), porque precisam saber quem é o usuário.

> ⚠️ Todo erro volta como `{ "mensagem": "..." }` — é esse texto que o front mostra na tela.

### Códigos de resposta
| Código | Significado |
|---|---|
| 200 | OK, deu certo e voltou dado |
| 201 | Criado |
| 204 | Deu certo, sem conteúdo (PUT/DELETE) |
| 401 | Sem token ou token inválido |
| 403 | Tem token, mas não tem permissão (ex.: não é ADMIN) |
| 404 | Não encontrado |
| 409 | Conflito (ex.: e-mail já cadastrado, ou usuário com reservas) |

---

## 🧩 Gerando as tabelas do banco (scaffold)

O projeto já vem com as classes geradas a partir do banco CineSenai:
`Filmes`, `Salas`, `Assentos`, `Sessoes`, `Reservas`, `Avaliacoes` e `Usuarios`.

Se o banco mudar, gere de novo (lê o banco e recria `Models/` e o `CineSenaiContext`):

```bash
dotnet restore
dotnet ef dbcontext scaffold "Name=ConnectionStrings:CineSenai" Microsoft.EntityFrameworkCore.SqlServer -o Models --context-dir Contexts -c CineSenaiContext --no-onconfiguring --no-pluralize --force
```

---

## 🛠️ Criando um CRUD novo (ex.: Sessão)

Siga a mesma receita do Usuário (rotas, bodies e respostas estão no **[ROTAS.md](ROTAS.md)**):

1. **Interface** → `Interfaces/ISessaoRepository.cs` (os métodos do CRUD)
2. **Repository** → `Repositories/SessaoRepository.cs` (implementa usando o `_context.Sessoes`)
3. **Registrar** no `Program.cs`:
   ```csharp
   builder.Services.AddScoped<ISessaoRepository, SessaoRepository>();
   ```
4. **Controller** → `Controllers/SessaoController.cs` (as rotas) — copie a estrutura do `FilmeController` e do `SalaController`
   > 💡 O `Id` das tabelas é `Guid` e o banco não gera sozinho: use `Guid.NewGuid()` no cadastro.
5. Rodar e testar no Swagger ✅

---

Professor Lucas Aragão — SENAI 134
