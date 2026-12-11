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
