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
