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
