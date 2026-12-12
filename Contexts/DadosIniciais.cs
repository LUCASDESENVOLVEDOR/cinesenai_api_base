using API_CINESENAI.Models;
using Microsoft.AspNetCore.Identity;

namespace API_CINESENAI.Contexts;

/// <summary>Dados de exemplo para o SQLite local (só roda se o banco estiver vazio).</summary>
public static class DadosIniciais
{
    public static void Popular(CineSenaiContext db)
    {
        if (db.Usuarios.Any())
            return; // já tem dados: não mexe

        // ---------- Usuários (todos com senha 123456) ----------
        var hasher = new PasswordHasher<Usuarios>();
        Usuarios Usuario(string nome, string email, string cargo, int diasAtras)
        {
            var u = new Usuarios { Id = Guid.NewGuid(), Nome = nome, Email = email, Cargo = cargo, CriadoEm = DateTime.UtcNow.AddDays(-diasAtras) };
            u.SenhaHash = hasher.HashPassword(u, "123456");
            return u;
        }

        var admin = Usuario("Admin", "admin@cinesenai.com", "ADMIN", 30);
        var usuario = Usuario("Usuário", "user@cinesenai.com", "USUARIO", 25);
        var maria = Usuario("Maria Silva", "maria@cinesenai.com", "USUARIO", 20);
        var joao = Usuario("João Santos", "joao@cinesenai.com", "USUARIO", 15);
        var ana = Usuario("Ana Oliveira", "ana@cinesenai.com", "USUARIO", 10);
        var pedro = Usuario("Pedro Costa", "pedro@cinesenai.com", "USUARIO", 5);
        var juliana = Usuario("Juliana Lima", "juliana@cinesenai.com", "ADMIN", 2);
        db.Usuarios.AddRange(admin, usuario, maria, joao, ana, pedro, juliana);

        // ---------- Filmes (pôsteres do TMDB) ----------
        Filmes Filme(string titulo, string genero, short duracao, string poster, string descricao) =>
            new() { Id = Guid.NewGuid(), Titulo = titulo, Genero = genero, DuracaoMinutos = duracao, UrlPoster = $"https://image.tmdb.org/t/p/w500/{poster}.jpg", Descricao = descricao };

        var duna = Filme("Duna: Parte Dois", "FICCAO_CIENTIFICA", 166, "1pdfLvkbY9ohJlCjQH2CZjjYVvJ", "Paul Atreides une-se aos Fremen em busca de vingança.");
        var divertida = Filme("Divertida Mente 2", "ANIMACAO", 96, "vpnVM9B6NMmQpWeZvzLvDESb2QY", "Riley entra na adolescência e novas emoções chegam.");
        var oppenheimer = Filme("Oppenheimer", "DRAMA", 180, "8Gxv8gSFCU0XGDykEGv7zR1n2ua", "A história do pai da bomba atômica.");
        var interestelar = Filme("Interestelar", "FICCAO_CIENTIFICA", 169, "gEU2QniE6E77NI6lCU6MxlNBvIx", "Exploradores viajam por um buraco de minhoca para salvar a humanidade.");
        var parasita = Filme("Parasita", "SUSPENSE", 132, "7IiTTgloJzvGI1TAYymCfbfl3vT", "Uma família pobre se infiltra na casa de uma família rica.");
        var batman = Filme("Batman: O Cavaleiro das Trevas", "ACAO", 152, "qJ2tW6WMUDux911r6m7haRef0WH", "Batman enfrenta o Coringa, que mergulha Gotham no caos.");
        var topGun = Filme("Top Gun: Maverick", "ACAO", 131, "62HCnUTziyWcpDaBO2i1DX17ljH", "Maverick volta para treinar uma nova geração de pilotos em uma missão arriscada.");
        var barbie = Filme("Barbie", "COMEDIA", 114, "iuFNMS8U5cb6xfzi51Dbkovj7vM", "Barbie deixa a Barbieland e descobre o mundo real.");
        var seBeber = Filme("Se Beber, Não Case!", "COMEDIA", 100, "uluhlXubGu1VxU63X9VHCLWDAYP", "Três amigos acordam em Las Vegas sem lembrar da noite anterior e sem o noivo.");
        var aranhaverso = Filme("Homem-Aranha: Através do Aranhaverso", "ANIMACAO", 140, "8Vt6mWEReuy4Of61Lnj5Xj704m8", "Miles Morales atravessa o Multiverso e encontra outros Homens-Aranha.");
        var gatoBotas = Filme("Gato de Botas 2: O Último Pedido", "ANIMACAO", 103, "kuf6dutpsT0vSVehic3EZIqkOBt", "O Gato de Botas parte em busca de uma estrela para recuperar suas vidas.");
        var matrix = Filme("Matrix", "FICCAO_CIENTIFICA", 136, "f89U3ADr1oiB1s9GkdPOEpXUk5H", "Neo descobre que o mundo em que vive é uma simulação.");
        var avatar = Filme("Avatar: O Caminho da Água", "FICCAO_CIENTIFICA", 192, "t6HIqrRAclMCA60NsSmeqe9RmNV", "Jake Sully e sua família buscam refúgio entre os povos dos oceanos de Pandora.");
        var coringa = Filme("Coringa", "DRAMA", 122, "udDclJoHjfjb8Ekgsd4FDteOkCU", "Arthur Fleck, um comediante fracassado, mergulha na loucura em Gotham.");
        var corra = Filme("Corra!", "SUSPENSE", 104, "tFXcEccSQMf3lfhfXKSU9iRBpa3", "Um jovem visita a família da namorada e descobre um segredo perturbador.");
        db.Filmes.AddRange(duna, divertida, oppenheimer, interestelar, parasita, batman, topGun, barbie,
                           seBeber, aranhaverso, gatoBotas, matrix, avatar, coringa, corra);

        // ---------- Salas com os assentos gerados (A1, A2... B1...) ----------
        Salas Sala(string nome, byte fileiras, byte porFileira)
        {
            var sala = new Salas { Id = Guid.NewGuid(), Nome = nome, Fileiras = fileiras, AssentosPorFileira = porFileira };
            for (int f = 0; f < fileiras; f++)
                for (int n = 1; n <= porFileira; n++)
                    sala.Assentos.Add(new Assentos { Id = Guid.NewGuid(), Fileira = ((char)('A' + f)).ToString(), Numero = (byte)n });
            return sala;
        }

        var sala1 = Sala("Sala 1", 5, 8);
        var sala2 = Sala("Sala 2 (VIP)", 3, 6);
        var sala3 = Sala("Sala 3", 6, 10);
        var sala4 = Sala("Sala 4", 5, 8);
        var sala5 = Sala("Sala 5 (IMAX)", 8, 12);
        var sala6 = Sala("Sala 6", 4, 6);
        var sala7 = Sala("Sala 7 (Kids)", 4, 8);
        db.Salas.AddRange(sala1, sala2, sala3, sala4, sala5, sala6, sala7);

        // ---------- Sessões de hoje, amanhã e depois de amanhã (sem conflito na mesma sala) ----------
        Sessoes Sessao(Filmes filme, Salas sala, int dias, int hora, int minuto, decimal preco)
        {
            var inicio = DateTime.Today.AddDays(dias).AddHours(hora).AddMinutes(minuto);
            return new Sessoes { Id = Guid.NewGuid(), FilmeId = filme.Id, SalaId = sala.Id, Inicio = inicio, Fim = inicio.AddMinutes(filme.DuracaoMinutos), Preco = preco };
        }

        var sDunaHoje = Sessao(duna, sala1, 0, 14, 0, 30);
        var sDivertidaHoje = Sessao(divertida, sala1, 0, 17, 30, 25);
        var sInterestelarHoje = Sessao(interestelar, sala1, 0, 20, 0, 32);
        var sOppenheimerHoje = Sessao(oppenheimer, sala2, 0, 15, 0, 40);
        var sParasitaHoje = Sessao(parasita, sala2, 0, 19, 30, 38);
        var sBatmanHoje = Sessao(batman, sala3, 0, 14, 0, 30);
        var sTopGunHoje = Sessao(topGun, sala3, 0, 18, 0, 30);
        var sBarbieHoje = Sessao(barbie, sala4, 0, 15, 0, 28);
        var sSeBeberHoje = Sessao(seBeber, sala4, 0, 19, 0, 28);
        var sAvatarHoje = Sessao(avatar, sala5, 0, 13, 0, 45);
        var sMatrixHoje = Sessao(matrix, sala5, 0, 18, 0, 42);
        var sCoringaHoje = Sessao(coringa, sala6, 0, 16, 0, 30);
        var sCorraHoje = Sessao(corra, sala6, 0, 20, 0, 30);
        var sAranhaversoHoje = Sessao(aranhaverso, sala7, 0, 14, 0, 25);
        var sGatoBotasHoje = Sessao(gatoBotas, sala7, 0, 17, 0, 25);

        db.Sessoes.AddRange(
            sDunaHoje, sDivertidaHoje, sInterestelarHoje, sOppenheimerHoje, sParasitaHoje,
            sBatmanHoje, sTopGunHoje, sBarbieHoje, sSeBeberHoje, sAvatarHoje,
            sMatrixHoje, sCoringaHoje, sCorraHoje, sAranhaversoHoje, sGatoBotasHoje,
            // amanhã
            Sessao(duna, sala1, 1, 15, 0, 30), Sessao(oppenheimer, sala2, 1, 20, 0, 40),
            Sessao(batman, sala3, 1, 20, 0, 30), Sessao(avatar, sala5, 1, 15, 0, 45),
            Sessao(barbie, sala4, 1, 16, 0, 28), Sessao(gatoBotas, sala7, 1, 14, 0, 25),
            // depois de amanhã
            Sessao(topGun, sala3, 2, 19, 0, 30), Sessao(matrix, sala5, 2, 20, 0, 42),
            Sessao(aranhaverso, sala7, 2, 15, 0, 25), Sessao(corra, sala6, 2, 21, 0, 30));

        // ---------- Reservas (os assentos vão para a tabela reserva_assentos) ----------
        Reservas Reserva(Usuarios u, Sessoes s, Salas sala, string status, int horasAtras, params string[] lugares)
        {
            var r = new Reservas { Id = Guid.NewGuid(), UsuarioId = u.Id, SessaoId = s.Id, Status = status, PrecoUnitario = s.Preco, CriadoEm = DateTime.UtcNow.AddHours(-horasAtras) };
            foreach (var lugar in lugares) // ex.: "C5" = fileira C, número 5
                r.Assento.Add(sala.Assentos.First(a => a.Fileira == lugar[..1] && a.Numero == byte.Parse(lugar[1..])));
            return r;
        }

        db.Reservas.AddRange(
            Reserva(usuario, sDunaHoje, sala1, "ATIVA", 26, "C4", "C5"),
            Reserva(maria, sDunaHoje, sala1, "ATIVA", 20, "D1", "D2", "D3"),
            Reserva(joao, sBatmanHoje, sala3, "ATIVA", 12, "E5"),
            Reserva(ana, sAvatarHoje, sala5, "ATIVA", 8, "F6", "F7"),
            Reserva(pedro, sBarbieHoje, sala4, "ATIVA", 5, "B3", "B4"),
            Reserva(maria, sAranhaversoHoje, sala7, "ATIVA", 3, "A1", "A2", "A3", "A4"),
            Reserva(joao, sOppenheimerHoje, sala2, "CANCELADA", 30, "B2"),
            Reserva(juliana, sMatrixHoje, sala5, "ATIVA", 1, "D6"));

        // ---------- Avaliações (uma por usuário em cada filme) ----------
        Avaliacoes Avaliacao(Usuarios u, Filmes f, byte nota, string comentario, int diasAtras) =>
            new() { Id = Guid.NewGuid(), UsuarioId = u.Id, FilmeId = f.Id, Nota = nota, Comentario = comentario, CriadoEm = DateTime.UtcNow.AddDays(-diasAtras) };

        db.Avaliacoes.AddRange(
            Avaliacao(usuario, duna, 5, "Visual incrível, vale muito a pena no cinema!", 3),
            Avaliacao(maria, duna, 4, "Muito bom, mas um pouco longo.", 2),
            Avaliacao(joao, batman, 5, "O melhor filme de herói de todos os tempos.", 6),
            Avaliacao(ana, divertida, 5, "Emocionante para todas as idades.", 4),
            Avaliacao(pedro, seBeber, 4, "Ri do começo ao fim.", 1),
            Avaliacao(maria, aranhaverso, 5, "Animação impecável!", 2),
            Avaliacao(juliana, oppenheimer, 4, "Atuações excelentes.", 5),
            Avaliacao(joao, corra, 4, "Tenso e surpreendente.", 7),
            Avaliacao(ana, avatar, 3, "Lindo, mas a história é previsível.", 1),
            Avaliacao(pedro, matrix, 5, "Clássico absoluto.", 9));

        db.SaveChanges();
    }
}
