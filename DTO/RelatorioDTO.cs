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
