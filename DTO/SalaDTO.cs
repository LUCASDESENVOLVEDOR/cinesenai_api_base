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
