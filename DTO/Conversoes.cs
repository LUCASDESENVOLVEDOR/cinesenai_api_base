using API_CINESENAI.Models;

namespace API_CINESENAI.DTO
{
    /// <summary>Converte os Models do banco para os DTOs que o front espera (usado em Sessões, Reservas e Admin).</summary>
    public static class Conversoes
    {
        // Datas saem com Z no JSON (o front exibe em UTC)
        public static DateTime ComZ(DateTime data) => DateTime.SpecifyKind(data, DateTimeKind.Utc);

        public static FilmeRespostaDTO Filme(Filmes f) => new()
        {
            Id = f.Id,
            Titulo = f.Titulo,
            Genero = f.Genero,
            DuracaoMinutos = f.DuracaoMinutos,
            Descricao = f.Descricao,
            UrlPoster = f.UrlPoster
        };

        public static SalaRespostaDTO Sala(Salas s) => new()
        {
            Id = s.Id,
            Nome = s.Nome,
            Fileiras = s.Fileiras,
            AssentosPorFileira = s.AssentosPorFileira,
            TotalAssentos = s.TotalAssentos
        };

        // A sessão precisa vir com .Include(Filme) e .Include(Sala)
        public static SessaoCompletaDTO Sessao(Sessoes s) => new()
        {
            Id = s.Id,
            Inicio = ComZ(s.Inicio),
            Fim = ComZ(s.Fim),
            Preco = s.Preco,
            Filme = Filme(s.Filme),
            Sala = Sala(s.Sala)
        };

        // A reserva precisa vir com Usuario, Assento e Sessao (com Filme e Sala)
        public static ReservaCompletaDTO Reserva(Reservas r) => new()
        {
            Id = r.Id,
            Status = r.Status,
            CriadoEm = ComZ(r.CriadoEm),
            UsuarioNome = r.Usuario.Nome,
            Sessao = Sessao(r.Sessao),
            Assentos = r.Assento
                .OrderBy(a => a.Fileira).ThenBy(a => a.Numero)
                .Select(a => new ReservaAssentoDTO { Id = a.Id, Fileira = a.Fileira, Numero = a.Numero })
                .ToList()
        };

        // A avaliação precisa vir com .Include(Usuario)
        public static AvaliacaoRespostaDTO Avaliacao(Avaliacoes a) => new()
        {
            Id = a.Id,
            Nota = a.Nota,
            Comentario = a.Comentario,
            UsuarioNome = a.Usuario.Nome,
            CriadoEm = ComZ(a.CriadoEm)
        };
    }
}
