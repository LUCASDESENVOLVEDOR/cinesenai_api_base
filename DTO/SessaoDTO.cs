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
