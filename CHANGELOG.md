# Changelog

## V1.07.003 — 12/12/2026 15:50
- Mock com mais registros: 7 usuários (2 ADMIN), 7 salas com assentos, 25 sessões (hoje, amanhã e depois de amanhã, sem conflito de horário), 8 reservas com assentos (1 cancelada) e 10 avaliações. README com os logins de teste.

## V1.07.002 — 12/12/2026 15:45
- Mock: +10 filmes com pôster (Batman, Top Gun: Maverick, Barbie, Se Beber Não Case, Aranhaverso, Gato de Botas 2, Matrix, Avatar 2, Coringa, Corra!), cobrindo os 6 gêneros do front. Total: 15 filmes.

## V1.07.001 — 12/12/2026 15:35
- Padrão agora é **só o mock** (SQLite local). O SQL Server só é tentado com `Banco:UsarBancoProducao = 1` (e, se estiver fora, cai no SQLite). Substitui a chave `Banco:Modo`.

## V1.07.000 — 12/12/2026 15:30
- Banco reserva: com `Banco:Modo = Auto` (padrão), se o SQL Server estiver fora a API usa um **SQLite local** (`cinesenai-local.db`); modos `SqlServer` e `Sqlite` forçam um dos dois.
- `Contexts/DadosIniciais.cs`: dados de exemplo no SQLite (admin e usuário com senha 123456, 5 filmes, 2 salas com assentos, sessões de hoje e amanhã).
- `Contexts/CineSenaiContextSqlite.cs`: no SQLite, `total_assentos` também é calculado pelo banco.
- Pacote `Microsoft.EntityFrameworkCore.Sqlite`; `cinesenai-local.db` no `.gitignore`. README atualizado.

## V1.06.001 — 11/12/2026 19:55
- Bug: `POST /api/salas` dava erro 500 porque `total_assentos` é coluna calculada no banco. O `SalaRepository` não grava mais o total e o novo `Contexts/CineSenaiContextAjustes.cs` marca a coluna como calculada (`HasComputedColumnSql`), fora do arquivo gerado pelo scaffold.

## V1.06.000 — 11/12/2026 19:30
- API completa: **Sessões**, **Reservas**, **Avaliações** e **Admin** (todas as 26 rotas do front).
- Sessões: filtros `?data=` e `?filmeId=`, mapa de assentos com `disponivel`, 409 para horário ocupado na sala e para DELETE com reservas.
- Reservas: grava em `reservas` + `reserva_assentos`, valida assentos da sala e ocupados (409), cancela sem apagar (dono ou ADMIN, senão 403).
- Avaliações: nota 1–5, uma por usuário (409), lista mais recentes primeiro.
- Admin: todas as reservas, relatório (só ATIVAS, receita = preço × assentos) e promover usuário (`IUsuarioRepository.Promover`).
- `DTO/Conversoes.cs` centraliza Model → DTO (datas com Z). Fluxo testado com 39 cenários em SQLite em memória.

## V1.05.000 — 10/12/2026 20:15
- Módulo de **Salas** completo: `ISalaRepository`, `SalaRepository`, `SalaDTO` e `SalaController`.
- `POST /api/salas` calcula `totalAssentos` e gera os assentos (fileiras A–Z × números) na mesma gravação; valida 1 a 26 fileiras e nome repetido (409).
- `DELETE /api/salas/{id}` (ADMIN) devolve 409 se a sala tiver sessões; os assentos saem em cascata.
- `Program.cs` registra o `ISalaRepository`. `ROTAS.md` e README atualizados.

## V1.04.000 — 09/12/2026 19:15
- Módulo de **Filmes** completo: `IFilmeRepository`, `FilmeRepository`, `FilmeDTO` e `FilmeController` (CRUD, 409 no DELETE com sessões, upload e remoção do pôster em `wwwroot/imagens`).
- `Program.cs`: registra o `IFilmeRepository` e liga o `app.UseStaticFiles()`.
- Permissões: só as rotas **DELETE** pedem ADMIN; `POST /api/Usuario` agora é aberto. `ROTAS.md`, README e coleção do Postman atualizados.

## V1.03.004 — 08/12/2026 19:30
- `ROTAS.md`: dica no bloco Admin reaproveitando a busca e a conversão da reserva em `GET /api/admin/reservas`.

## V1.03.003 — 08/12/2026 19:30
- `ROTAS.md`: exemplo de busca (`Include`/`ThenInclude`) e conversão da reserva para `ReservaCompletaDTO`, validado contra os Models.

## V1.03.002 — 08/12/2026 19:30
- `ROTAS.md`: seção "DTO ou Model?" explicando quando o DTO é obrigatório, e em cada bloco o motivo e o código de referência dos DTOs (validado contra os Models do scaffold), mais o exemplo de conversão da sessão.

## V1.03.001 — 08/12/2026 19:15
- `docs/CineSenai_Rotas_Completas.postman_collection.json`: uma request para cada rota do `ROTAS.md`, com body de exemplo, teste de status e ids salvos em variáveis.

## V1.03.000 — 08/12/2026 19:05
- `ROTAS.md`: mapa das 26 rotas que o front espera (Auth, Filmes, Avaliações, Salas, Sessões, Reservas, Admin), com arquivos a criar, bodies e respostas.
- `AuthController` (`/api/auth/login` e `/api/auth/cadastro`) devolvendo `{ token, nome, cargo }`; substitui o `LoginController`.
- Cargos padronizados em `ADMIN` / `USUARIO`; cadastro público sempre `USUARIO`; `POST /api/Usuario` agora só ADMIN.
- Erros no formato `{ mensagem }` que o front exibe.
- README e coleção do Postman atualizados.

## V1.02.000 — 08/12/2026 18:52
- Pasta `postman/` com a coleção `CineSenai.postman_collection.json`: cadastro, login (salva o token) e CRUD de Usuário com testes.

## V1.01.000 — 08/12/2026 18:50
- Models e `CineSenaiContext` gerados pelo scaffold do banco CineSenai (7 tabelas).
- CRUD de Usuário adaptado à tabela `usuarios` (`Id`, `SenhaHash`, `Cargo`, `CriadoEm`).
- Senha gravada como hash (`PasswordHasher`, nativo do ASP.NET) e conferida no login.
- Exclusão restrita ao cargo `admin`; retorna 409 se o usuário tiver reservas/avaliações.
- Removidos `Models/Usuario.cs` e `sql/usuario.sql` provisórios; README atualizado (inclui `dotnet restore`).

## V1.00.000 — 08/12/2026 13:10
- Projeto base `API_CINESENAI` (.NET 10) criado a partir da API_ESCOLA_NOVO.
- JWT (login com claims `id` e `tipo`) e Swagger com botão Authorize.
- CRUD de exemplo de Usuário (Interface → Repository → Controller) com DTOs sem senha na resposta.
- `CineSenaiContext` e `Models/Usuario` provisórios, a serem substituídos pelo scaffold do banco CineSenai.
- Script `sql/usuario.sql` e README para os alunos.
