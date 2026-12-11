# 🗺️ Mapa de Rotas — CineSenai

Este é o **contrato** entre a API e o front-end do CineSenai.
O front já está pronto e chama exatamente estas rotas, então a missão de vocês é criar cada uma **com a URL, o body e a resposta iguais aos daqui**.

> ✅ **A API está completa:** as 26 rotas do front estão programadas (Auth, Filmes, Salas, Sessões, Reservas, Avaliações e Admin), mais o CRUD de Usuário. Use este mapa para estudar cada parte.
>
> 💡 As conversões Model → DTO usadas em Sessões, Reservas, Avaliações e Admin ficam juntas em `DTO/Conversoes.cs`.
>
> 🔓 **Permissões:** só as rotas **DELETE** pedem ADMIN. As outras são abertas (🌐), menos as que precisam saber **quem é o usuário** (🔑: reservas e avaliar filme).

---

## 📏 Regras gerais (valem para todas as rotas)

| Regra | Como fazer |
|---|---|
| **JSON em camelCase** | O ASP.NET já converte: `DuracaoMinutos` no C# vira `duracaoMinutos` no JSON |
| **Erros sempre com `mensagem`** | `return NotFound(new { mensagem = "Filme não encontrado." });` — o front mostra esse texto na tela |
| **IDs são Guid** | No banco o `id` é `uniqueidentifier`. Gere com `Guid.NewGuid()` no cadastro (o banco não gera sozinho) |
| **Datas** | Formato `"2026-12-08T19:30:00Z"` (o front exibe em UTC) |
| **Cargos** | `"ADMIN"` ou `"USUARIO"` — só os **DELETE** pedem ADMIN: `[Authorize(Roles = "ADMIN")]` |

### Legenda
| Ícone | Significado |
|---|---|
| 🌐 | Livre (sem token) → `[AllowAnonymous]` |
| 🔑 | Precisa de token → `[Authorize]` |
| 👑 | Só ADMIN → `[Authorize(Roles = "ADMIN")]` (só nos DELETE) |

### Receita de cada recurso
Para cada bloco abaixo vocês vão criar:
1. `Interfaces/IXxxRepository.cs`
2. `Repositories/XxxRepository.cs`
3. Registrar no `Program.cs` → `builder.Services.AddScoped<IXxxRepository, XxxRepository>();`
4. `DTO/` → os DTOs de entrada e de resposta (veja abaixo quando são obrigatórios)
5. `Controllers/XxxController.cs`

### 📦 DTO ou Model? Quando usar cada um
O **Model** (pasta `Models/`) é a cópia da tabela, gerada pelo Scaffold. O **DTO** é o formato do JSON que entra ou sai da API.
Se o JSON do front é **igual** ao Model, dá para usar o Model. Se é **diferente**, precisa de DTO.

O Model não serve como JSON por 3 motivos:
1. **Listas de navegação:** `Salas` tem `Assentos` e `Sessoes`. Na resposta saem `"assentos": []` e `"sessoes": []`, e com `.Include()` o JSON entra em ciclo (sala → sessão → sala…) e a API quebra.
2. **Campos que o front não manda:** o `Id` é gerado pela API e o `TotalAssentos` é calculado. Recebendo o Model, parece que o front precisa enviar esses campos.
3. **Campos que não existem no banco:** `disponivel`, `usuarioNome`, filme e sala dentro da sessão, o relatório inteiro.

| Recurso | Entrada | Saída |
|---|---|---|
| Filmes | ✅ recomendado (sem `Id`) | ⚪ opcional (o Model funciona, mas leva listas vazias) |
| Salas | ✅ obrigatório (sem `Id` e `TotalAssentos`) | ⚪ opcional |
| Sessões | ✅ obrigatório | ✅ obrigatório (filme e sala dentro) |
| Assentos | — | ✅ obrigatório (`disponivel`) |
| Reservas | ✅ obrigatório (`assentoIds`) | ✅ obrigatório |
| Avaliações | ✅ obrigatório (usuário vem do token) | ✅ obrigatório (`usuarioNome`) |
| Admin | — | ✅ obrigatório (tudo calculado) |

> 💡 Os DTOs abaixo usam **os mesmos tipos do Model** (`short`, `byte`, `decimal`), então dá para copiar um valor para o outro sem conversão.
> 💡 A **Sessão** é usada dentro da Reserva, e o **Filme** e a **Sala** são usados dentro da Sessão: crie os DTOs na ordem dos blocos.

---

## 🔐 1. Auth — ✅ PRONTO

**Arquivos:** `Controllers/AuthController.cs`, `DTO/LoginDTO.cs`, `DTO/CadastroDTO.cs`, `DTO/AuthRespostaDTO.cs`

| Método | Rota | Acesso | Body | Resposta |
|---|---|---|---|---|
| POST | `/api/auth/login` | 🌐 | `{ email, senha }` | `200` `{ token, nome, cargo }` · `401` |
| POST | `/api/auth/cadastro` | 🌐 | `{ nome, email, senha }` | `201` `{ token, nome, cargo: "USUARIO" }` · `400` · `409` |

---

## 🎬 2. Filmes — ✅ PRONTO

**Arquivos:**
- [x] `Interfaces/IFilmeRepository.cs`
- [x] `Repositories/FilmeRepository.cs`
- [x] `DTO/FilmeDTO.cs` (código abaixo)
- [x] `Controllers/FilmeController.cs` → `[Route("api/filmes")]`

> 💡 Abra o `FilmeController` para ver o CRUD completo com DTO, o 409 no DELETE e o upload de imagem: é o modelo para Salas, Sessões e o resto.

| Método | Rota | Acesso | Body | Resposta |
|---|---|---|---|---|
| GET | `/api/filmes` | 🌐 | — | `200` `[Filme]` |
| GET | `/api/filmes/{id}` | 🌐 | — | `200` `Filme` · `404` |
| POST | `/api/filmes` | 🌐 | `{ titulo, genero, duracaoMinutos, descricao, urlPoster }` | `201` `Filme` |
| PUT | `/api/filmes/{id}` | 🌐 | mesmo do POST | `200` `Filme` · `404` |
| DELETE | `/api/filmes/{id}` | 👑 | — | `204` · `404` · `409` se tiver sessões |
| POST | `/api/filmes/{id}/imagem` | 🌐 | **form-data**, campo `imagem` (arquivo) | `200` `Filme` com `urlPoster` novo |
| DELETE | `/api/filmes/{id}/imagem` | 🌐 | — | `200` `Filme` com `urlPoster: null` |

**Filme:**
```json
{
  "id": "guid",
  "titulo": "Duna: Parte Dois",
  "genero": "FICCAO_CIENTIFICA",
  "duracaoMinutos": 166,
  "descricao": "Paul Atreides une-se aos Fremen...",
  "urlPoster": "https://..."
}
```
**Gêneros usados pelo front:** `ACAO`, `ANIMACAO`, `COMEDIA`, `DRAMA`, `FICCAO_CIENTIFICA`, `SUSPENSE`

### 📦 DTO — por que precisa
- **Entrada:** o front não manda `id` (a API gera com `Guid.NewGuid()`).
- **Saída (opcional):** o Model `Filmes` tem as listas `Avaliacoes` e `Sessoes`, que não interessam ao front. O `FilmeRespostaDTO` também é usado **dentro** da sessão.

Crie `DTO/FilmeDTO.cs` e cole:

```csharp
namespace API_CINESENAI.DTO
{
    // ENTRADA (POST e PUT): sem Id, porque quem gera é a API
    public class FilmeCadastroDTO
    {
        public string Titulo { get; set; } = null!;
        public string Genero { get; set; } = null!;
        public short DuracaoMinutos { get; set; }
        public string? Descricao { get; set; }
        public string? UrlPoster { get; set; }
    }

    // SAÍDA: o filme sem as listas de avaliações e sessões do Model
    public class FilmeRespostaDTO
    {
        public Guid Id { get; set; }
        public string Titulo { get; set; } = null!;
        public string Genero { get; set; } = null!;
        public short DuracaoMinutos { get; set; }
        public string? Descricao { get; set; }
        public string? UrlPoster { get; set; }
    }
}
```

> 💡 Upload: o `FilmeController` recebe `IFormFile imagem`, salva em `wwwroot/imagens/{id}.jpg` e grava a URL em `urlPoster`. O `app.UseStaticFiles();` do `Program.cs` faz a imagem abrir no navegador.

---

## ⭐ 3. Avaliações — ✅ PRONTO

**Arquivos:**
- [x] `Interfaces/IAvaliacaoRepository.cs`
- [x] `Repositories/AvaliacaoRepository.cs`
- [x] `DTO/AvaliacaoDTO.cs` (código abaixo)
- [x] `Controllers/AvaliacaoController.cs` → `[Route("api/filmes/{filmeId}/avaliacoes")]`

| Método | Rota | Acesso | Body | Resposta |
|---|---|---|---|---|
| GET | `/api/filmes/{filmeId}/avaliacoes` | 🌐 | — | `200` `[Avaliacao]` (mais recentes primeiro) |
| POST | `/api/filmes/{filmeId}/avaliacoes` | 🔑 | `{ nota, comentario }` | `201` `Avaliacao` · `400` nota fora de 1–5 · `404` · `409` já avaliou |

**Avaliacao:**
```json
{ "id": "guid", "nota": 5, "comentario": "Muito bom!", "usuarioNome": "Maria", "criadoEm": "2026-12-08T19:30:00Z" }
```
### 📦 DTO — por que precisa
- **Entrada (obrigatório):** o front manda só `nota` e `comentario`. O `usuarioId` vem do **token** e o `filmeId` vem da **URL** — se receber o Model, qualquer um poderia avaliar em nome de outro usuário.
- **Saída (obrigatório):** o front mostra `usuarioNome`, que fica na tabela `usuarios`.

Crie `DTO/AvaliacaoDTO.cs` e cole:

```csharp
namespace API_CINESENAI.DTO
{
    // ENTRADA: o usuário vem do token, o filme vem da URL
    public class AvaliacaoCadastroDTO
    {
        public byte Nota { get; set; }
        public string? Comentario { get; set; }
    }

    // SAÍDA: "UsuarioNome" vem da tabela usuarios
    public class AvaliacaoRespostaDTO
    {
        public Guid Id { get; set; }
        public byte Nota { get; set; }
        public string? Comentario { get; set; }
        public string UsuarioNome { get; set; } = null!;
        public DateTime CriadoEm { get; set; }
    }
}
```

> 💡 O `usuarioId` vem do **token** (claim `"id"`), não do body: `User.FindFirst("id")!.Value`.
> ⚠️ O banco não deixa o mesmo usuário avaliar o mesmo filme duas vezes → devolva `409`.

---

## 🏛️ 4. Salas — ✅ PRONTO

**Arquivos:**
- [x] `Interfaces/ISalaRepository.cs`
- [x] `Repositories/SalaRepository.cs`
- [x] `DTO/SalaDTO.cs` (código abaixo)
- [x] `Controllers/SalaController.cs` → `[Route("api/salas")]`

> 💡 Veja no `SalaRepository.Cadastrar` como os assentos são gerados com dois `for`, e no `SalaController` as validações (1 a 26 fileiras, nome repetido → 409).

| Método | Rota | Acesso | Body | Resposta |
|---|---|---|---|---|
| GET | `/api/salas` | 🌐 | — | `200` `[Sala]` |
| GET | `/api/salas/{id}` | 🌐 | — | `200` `Sala` · `404` |
| POST | `/api/salas` | 🌐 | `{ nome, fileiras, assentosPorFileira }` | `201` `Sala` · `400` · `409` nome repetido |
| DELETE | `/api/salas/{id}` | 👑 | — | `204` · `404` · `409` se tiver sessões |

**Sala:**
```json
{ "id": "guid", "nome": "Sala 1", "fileiras": 5, "assentosPorFileira": 8, "totalAssentos": 40 }
```
### 📦 DTO — por que precisa
- **Entrada (obrigatório):** o front manda só `nome`, `fileiras` e `assentosPorFileira`. O `id` é gerado e o `totalAssentos` é calculado pela API.
- **Saída (opcional):** tira as listas `Assentos` e `Sessoes` do Model. O `SalaRespostaDTO` também é usado **dentro** da sessão.

Crie `DTO/SalaDTO.cs` e cole:

```csharp
namespace API_CINESENAI.DTO
{
    // ENTRADA: sem Id e sem TotalAssentos (a API calcula)
    public class SalaCadastroDTO
    {
        public string Nome { get; set; } = null!;
        public byte Fileiras { get; set; }
        public byte AssentosPorFileira { get; set; }
    }

    // SAÍDA: a sala sem as listas de assentos e sessões do Model
    public class SalaRespostaDTO
    {
        public Guid Id { get; set; }
        public string Nome { get; set; } = null!;
        public byte Fileiras { get; set; }
        public byte AssentosPorFileira { get; set; }
        public short TotalAssentos { get; set; }
    }
}
```

> 💡 Ao criar a sala: `totalAssentos = fileiras * assentosPorFileira` **e** gere os assentos na tabela `assentos` (fileiras `A`, `B`, `C`… e números `1..assentosPorFileira`).

---

## 🕐 5. Sessões — ✅ PRONTO

**Arquivos:**
- [x] `Interfaces/ISessaoRepository.cs`
- [x] `Repositories/SessaoRepository.cs`
- [x] `DTO/SessaoDTO.cs` e `DTO/AssentoDTO.cs` (código abaixo)
- [x] `Controllers/SessaoController.cs` → `[Route("api/sessoes")]`

| Método | Rota | Acesso | Body | Resposta |
|---|---|---|---|---|
| GET | `/api/sessoes?data=2026-12-08` | 🌐 | — | `200` `[SessaoCompleta]` do dia |
| GET | `/api/sessoes?filmeId={id}` | 🌐 | — | `200` `[SessaoCompleta]` do filme |
| GET | `/api/sessoes/{id}` | 🌐 | — | `200` `SessaoCompleta` · `404` |
| GET | `/api/sessoes/{id}/assentos` | 🌐 | — | `200` `[Assento]` com `disponivel` |
| POST | `/api/sessoes` | 🌐 | `{ filmeId, salaId, inicio, fim, preco }` | `201` `SessaoCompleta` · `400` · `404` filme/sala · `409` horário ocupado na sala |
| DELETE | `/api/sessoes/{id}` | 👑 | — | `204` · `404` · `409` se tiver reservas |

**SessaoCompleta** (filme e sala vêm **dentro** da sessão — use `.Include()`):
```json
{
  "id": "guid",
  "inicio": "2026-12-08T19:30:00Z",
  "fim": "2026-12-08T22:16:00Z",
  "preco": 45.00,
  "filme": { "...": "objeto Filme" },
  "sala":  { "...": "objeto Sala" }
}
```
**Assento:**
```json
{ "id": "guid", "fileira": "A", "numero": 1, "disponivel": true }
```
### 📦 DTO — por que precisa
- **Entrada:** o front manda só `filmeId` e `salaId`, não os objetos.
- **Saída (obrigatório):** o front espera o **filme e a sala dentro** da sessão. Com o Model isso dá ciclo (sessão → filme → sessões → …).

Crie `DTO/SessaoDTO.cs` e cole:

```csharp
namespace API_CINESENAI.DTO
{
    // ENTRADA: o front manda só os ids do filme e da sala
    public class SessaoCadastroDTO
    {
        public Guid FilmeId { get; set; }
        public Guid SalaId { get; set; }
        public DateTime Inicio { get; set; }
        public DateTime Fim { get; set; }
        public decimal Preco { get; set; }
    }

    // SAÍDA: filme e sala vão DENTRO da sessão
    public class SessaoCompletaDTO
    {
        public Guid Id { get; set; }
        public DateTime Inicio { get; set; }
        public DateTime Fim { get; set; }
        public decimal Preco { get; set; }
        public FilmeRespostaDTO Filme { get; set; } = null!;
        public SalaRespostaDTO Sala { get; set; } = null!;
    }
}
```

Crie também `DTO/AssentoDTO.cs` — o campo `disponivel` **não existe** na tabela `assentos`:

```csharp
namespace API_CINESENAI.DTO
{
    // SAÍDA de /api/sessoes/{id}/assentos: "Disponivel" não existe no banco
    public class AssentoDTO
    {
        public Guid Id { get; set; }
        public string Fileira { get; set; } = null!;
        public byte Numero { get; set; }
        public bool Disponivel { get; set; }
    }
}
```

**Convertendo a sessão do banco para o DTO** (busque com `.Include(s => s.Filme).Include(s => s.Sala)`):

```csharp
// Converte a sessão do banco para o JSON que o front espera
public static SessaoCompletaDTO ParaResposta(Sessoes s) => new()
{
    Id = s.Id,
    Inicio = DateTime.SpecifyKind(s.Inicio, DateTimeKind.Utc), // sai com Z no JSON
    Fim = DateTime.SpecifyKind(s.Fim, DateTimeKind.Utc),
    Preco = s.Preco,
    Filme = new FilmeRespostaDTO
    {
        Id = s.Filme.Id,
        Titulo = s.Filme.Titulo,
        Genero = s.Filme.Genero,
        DuracaoMinutos = s.Filme.DuracaoMinutos,
        Descricao = s.Filme.Descricao,
        UrlPoster = s.Filme.UrlPoster
    },
    Sala = new SalaRespostaDTO
    {
        Id = s.Sala.Id,
        Nome = s.Sala.Nome,
        Fileiras = s.Sala.Fileiras,
        AssentosPorFileira = s.Sala.AssentosPorFileira,
        TotalAssentos = s.Sala.TotalAssentos
    }
};
```

> 💡 `disponivel = false` quando o assento está numa reserva **ATIVA** daquela sessão.
> 💡 Os dois filtros (`data` e `filmeId`) são **query parameters** → `[FromQuery] DateTime? data, [FromQuery] Guid? filmeId`.

---

## 🎟️ 6. Reservas — ✅ PRONTO

**Arquivos:**
- [x] `Interfaces/IReservaRepository.cs`
- [x] `Repositories/ReservaRepository.cs`
- [x] `DTO/ReservaDTO.cs` (código abaixo)
- [x] `Controllers/ReservaController.cs` → `[Route("api/reservas")]`

| Método | Rota | Acesso | Body | Resposta |
|---|---|---|---|---|
| POST | `/api/reservas` | 🔑 | `{ sessaoId, assentoIds: [guid, ...] }` | `201` `ReservaCompleta` · `400` sem assentos ou assento de outra sala · `404` sessão · `409` assento ocupado |
| GET | `/api/reservas/minhas` | 🔑 | — | `200` `[ReservaCompleta]` do usuário do token |
| DELETE | `/api/reservas/{id}` | 🔑 | — | `204` · `403` se não for dono nem ADMIN · `404` |

**ReservaCompleta:**
```json
{
  "id": "guid",
  "status": "ATIVA",
  "criadoEm": "2026-12-08T18:00:00Z",
  "usuarioNome": "Maria",
  "sessao": { "...": "objeto SessaoCompleta" },
  "assentos": [ { "id": "guid", "fileira": "A", "numero": 3 } ]
}
```
### 📦 DTO — por que precisa
- **Entrada (obrigatório):** `assentoIds` é uma lista, e **não é coluna** da tabela `reservas` (os assentos ficam em `reserva_assentos`).
- **Saída (obrigatório):** o front espera `usuarioNome`, a **sessão completa** e os assentos — nada disso está direto no Model `Reservas`.

Crie `DTO/ReservaDTO.cs` e cole:

```csharp
namespace API_CINESENAI.DTO
{
    // ENTRADA: lista de assentos (não é coluna da tabela reservas)
    public class ReservaCadastroDTO
    {
        public Guid SessaoId { get; set; }
        public List<Guid> AssentoIds { get; set; } = new();
    }

    // Assento dentro da reserva
    public class ReservaAssentoDTO
    {
        public Guid Id { get; set; }
        public string Fileira { get; set; } = null!;
        public byte Numero { get; set; }
    }

    // SAÍDA: nome do usuário, sessão completa e assentos
    public class ReservaCompletaDTO
    {
        public Guid Id { get; set; }
        public string Status { get; set; } = null!;
        public DateTime CriadoEm { get; set; }
        public string UsuarioNome { get; set; } = null!;
        public SessaoCompletaDTO Sessao { get; set; } = null!;
        public List<ReservaAssentoDTO> Assentos { get; set; } = new();
    }
}
```

**Buscando e convertendo a reserva** (exemplo de `GET /api/reservas/minhas`):

```csharp
// Busca as reservas do usuário com tudo que o DTO precisa
var reservas = _context.Reservas
    .Include(r => r.Usuario)                          // para o usuarioNome
    .Include(r => r.Assento)                          // assentos (tabela reserva_assentos)
    .Include(r => r.Sessao).ThenInclude(s => s.Filme) // filme dentro da sessão
    .Include(r => r.Sessao).ThenInclude(s => s.Sala)  // sala dentro da sessão
    .Where(r => r.UsuarioId == usuarioId)
    .ToList();

return reservas.Select(ParaResposta).ToList();
```

```csharp
// Converte a reserva do banco para o JSON que o front espera
public static ReservaCompletaDTO ParaResposta(Reservas r) => new()
{
    Id = r.Id,
    Status = r.Status,
    CriadoEm = DateTime.SpecifyKind(r.CriadoEm, DateTimeKind.Utc), // sai com Z no JSON
    UsuarioNome = r.Usuario.Nome,
    Sessao = ParaResposta(r.Sessao), // reaproveita a conversão da sessão (bloco Sessões)
    Assentos = r.Assento
        .OrderBy(a => a.Fileira).ThenBy(a => a.Numero)
        .Select(a => new ReservaAssentoDTO
        {
            Id = a.Id,
            Fileira = a.Fileira,
            Numero = a.Numero
        })
        .ToList()
};
```

> 💡 Copie também o `ParaResposta(Sessoes s)` do bloco Sessões para a mesma classe: os dois têm o mesmo nome, e o C# escolhe pelo tipo do parâmetro (sobrecarga).
> 💡 `ThenInclude` = "inclua dentro do que acabei de incluir": da reserva vai para a sessão, e da sessão para o filme e a sala.

> ⚠️ **Cancelar não apaga!** O DELETE só muda o `status` para `"CANCELADA"`.
> 💡 Os assentos da reserva ficam na tabela `reserva_assentos` (no C#: `reserva.Assento`).

---

## 👑 7. Admin — ✅ PRONTO

**Arquivos:**
- [x] `Controllers/AdminController.cs` → `[Route("api/admin")]` (rotas abertas, sem `[Authorize]`)
- [x] `DTO/RelatorioDTO.cs` (código abaixo)
- (reaproveita os repositórios de Reserva, Filme e Usuário)

| Método | Rota | Acesso | Body | Resposta |
|---|---|---|---|---|
| GET | `/api/admin/reservas` | 🌐 | — | `200` `[ReservaCompleta]` de todos |
| GET | `/api/admin/relatorios` | 🌐 | — | `200` `Relatorio` |
| PATCH | `/api/admin/usuarios/{id}/promover` | 🌐 | — | `200` `{ id, nome, cargo: "ADMIN" }` · `404` |

**Relatorio** (conta só reservas **ATIVAS**):
```json
{
  "totalReservas": 12,
  "totalReceita": 840.00,
  "filmes": [ { "nomeFilme": "Duna: Parte Dois", "totalReservas": 5 } ]
}
```
### 📦 DTO — por que precisa
- **Saída (obrigatório):** não existe tabela de relatório — `totalReservas`, `totalReceita` e a lista por filme são **calculados** com LINQ.
- O `UsuarioPromovidoDTO` devolve só `id`, `nome` e `cargo`, **sem a senha**.

Crie `DTO/RelatorioDTO.cs` e cole:

```csharp
namespace API_CINESENAI.DTO
{
    // SAÍDA de /api/admin/relatorios: tudo calculado, não existe tabela
    public class RelatorioDTO
    {
        public int TotalReservas { get; set; }
        public decimal TotalReceita { get; set; }
        public List<RelatorioFilmeDTO> Filmes { get; set; } = new();
    }

    public class RelatorioFilmeDTO
    {
        public string NomeFilme { get; set; } = null!;
        public int TotalReservas { get; set; }
    }

    // SAÍDA de /api/admin/usuarios/{id}/promover
    public class UsuarioPromovidoDTO
    {
        public Guid Id { get; set; }
        public string Nome { get; set; } = null!;
        public string Cargo { get; set; } = null!;
    }
}
```

**Todas as reservas (`GET /api/admin/reservas`):** é a mesma busca de `GET /api/reservas/minhas` (bloco Reservas), só **sem o `Where`**, e usa o mesmo `ParaResposta(Reservas r)`:

```csharp
// Mesma busca das "minhas reservas", mas de TODOS os usuários (sem o Where)
var reservas = _context.Reservas
    .Include(r => r.Usuario)
    .Include(r => r.Assento)
    .Include(r => r.Sessao).ThenInclude(s => s.Filme)
    .Include(r => r.Sessao).ThenInclude(s => s.Sala)
    .ToList();

return reservas.Select(ParaResposta).ToList();
```

> 💡 Em vez de repetir esse código, crie no `IReservaRepository` um `ListarTodas()` ao lado do `ListarPorUsuario(Guid usuarioId)` e use os dois: o `ReservaController` chama um e o `AdminController` chama o outro.

> 💡 `totalReceita` = soma de `preco da sessão × quantidade de assentos` de cada reserva ativa.

---

## 🧭 Ordem sugerida

```
Auth ✅ → Filmes ✅ → Salas ✅ → Sessões ✅ → Reservas ✅ → Avaliações ✅ → Admin ✅
```
Cada etapa depende da anterior (sessão precisa de filme e sala, reserva precisa de sessão…).

## 🧪 Testando no Postman
Importe **`docs/CineSenai_Rotas_Completas.postman_collection.json`**: tem uma request para cada rota deste mapa, com body de exemplo e teste do status. Os ids criados (filme, sala, sessão, assento, reserva) ficam salvos nas variáveis da coleção, então rode as pastas **na ordem**.

> 💡 Em **7 - Admin → Promover usuário**, preencha a variável `usuarioId` com o id de um usuário (pegue em `GET /api/Usuario`).

## ✅ Como testar com o front
1. Rode a API: `dotnet run --launch-profile http` (porta **5046**)
2. No front, aponte o proxy de `/api` para `http://localhost:5046`
3. Faça login e navegue: se aparecer uma mensagem de erro na tela, ela veio do `mensagem` da sua API 😉
