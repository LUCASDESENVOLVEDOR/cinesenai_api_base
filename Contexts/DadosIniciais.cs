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

        var hasher = new PasswordHasher<Usuarios>();

        // Usuários (senha 123456)
        var admin = new Usuarios { Id = Guid.NewGuid(), Nome = "Admin", Email = "admin@cinesenai.com", Cargo = "ADMIN", CriadoEm = DateTime.UtcNow };
        admin.SenhaHash = hasher.HashPassword(admin, "123456");
        var usuario = new Usuarios { Id = Guid.NewGuid(), Nome = "Usuário", Email = "user@cinesenai.com", Cargo = "USUARIO", CriadoEm = DateTime.UtcNow };
        usuario.SenhaHash = hasher.HashPassword(usuario, "123456");
        db.Usuarios.AddRange(admin, usuario);

        // Filmes
        string Poster(string p) => $"https://image.tmdb.org/t/p/w500/{p}.jpg";
        var duna = new Filmes { Id = Guid.NewGuid(), Titulo = "Duna: Parte Dois", Genero = "FICCAO_CIENTIFICA", DuracaoMinutos = 166, UrlPoster = Poster("1pdfLvkbY9ohJlCjQH2CZjjYVvJ"), Descricao = "Paul Atreides une-se aos Fremen em busca de vingança." };
        var divertida = new Filmes { Id = Guid.NewGuid(), Titulo = "Divertida Mente 2", Genero = "ANIMACAO", DuracaoMinutos = 96, UrlPoster = Poster("vpnVM9B6NMmQpWeZvzLvDESb2QY"), Descricao = "Riley entra na adolescência e novas emoções chegam." };
        var oppenheimer = new Filmes { Id = Guid.NewGuid(), Titulo = "Oppenheimer", Genero = "DRAMA", DuracaoMinutos = 180, UrlPoster = Poster("8Gxv8gSFCU0XGDykEGv7zR1n2ua"), Descricao = "A história do pai da bomba atômica." };
        var interestelar = new Filmes { Id = Guid.NewGuid(), Titulo = "Interestelar", Genero = "FICCAO_CIENTIFICA", DuracaoMinutos = 169, UrlPoster = Poster("gEU2QniE6E77NI6lCU6MxlNBvIx"), Descricao = "Exploradores viajam por um buraco de minhoca para salvar a humanidade." };
        var parasita = new Filmes { Id = Guid.NewGuid(), Titulo = "Parasita", Genero = "SUSPENSE", DuracaoMinutos = 132, UrlPoster = Poster("7IiTTgloJzvGI1TAYymCfbfl3vT"), Descricao = "Uma família pobre se infiltra na casa de uma família rica." };
        db.Filmes.AddRange(duna, divertida, oppenheimer, interestelar, parasita);

        // Salas com os assentos gerados (A1, A2... B1...)
        Salas NovaSala(string nome, byte fileiras, byte porFileira)
        {
            var sala = new Salas { Id = Guid.NewGuid(), Nome = nome, Fileiras = fileiras, AssentosPorFileira = porFileira };
            for (int f = 0; f < fileiras; f++)
                for (int n = 1; n <= porFileira; n++)
                    sala.Assentos.Add(new Assentos { Id = Guid.NewGuid(), Fileira = ((char)('A' + f)).ToString(), Numero = (byte)n });
            return sala;
        }
        var sala1 = NovaSala("Sala 1", 5, 8);
        var sala2 = NovaSala("Sala 2 (VIP)", 3, 6);
        db.Salas.AddRange(sala1, sala2);

        // Sessões de hoje e de amanhã
        Sessoes Sessao(Filmes filme, Salas sala, int dias, int hora, int minuto, decimal preco)
        {
            var inicio = DateTime.Today.AddDays(dias).AddHours(hora).AddMinutes(minuto);
            return new Sessoes { Id = Guid.NewGuid(), FilmeId = filme.Id, SalaId = sala.Id, Inicio = inicio, Fim = inicio.AddMinutes(filme.DuracaoMinutos), Preco = preco };
        }
        db.Sessoes.AddRange(
            Sessao(duna, sala1, 0, 14, 0, 30), Sessao(divertida, sala1, 0, 17, 30, 25), Sessao(interestelar, sala1, 0, 20, 0, 32),
            Sessao(oppenheimer, sala2, 0, 15, 0, 40), Sessao(parasita, sala2, 0, 19, 30, 38),
            Sessao(duna, sala1, 1, 15, 0, 30), Sessao(oppenheimer, sala2, 1, 20, 0, 40));

        db.SaveChanges();
    }
}
