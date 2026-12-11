namespace API_CINESENAI.DTO
{
    // ENTRADA: o usuário vem do token, o filme vem da URL
    public class AvaliacaoCadastroDTO
    {
        public byte Nota { get; set; }
        public string? Comentario { get; set; }
    }

    // SAÍDA: "UsuarioNome" vem da tabela usuarios
    public class AvaliacaoRespostaDTO
    {
        public Guid Id { get; set; }
        public byte Nota { get; set; }
        public string? Comentario { get; set; }
        public string UsuarioNome { get; set; } = null!;
        public DateTime CriadoEm { get; set; }
    }
}
