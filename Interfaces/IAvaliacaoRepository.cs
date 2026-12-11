using API_CINESENAI.Models;

namespace API_CINESENAI.Interfaces
{
    /// <summary>Contrato das avaliações de filmes.</summary>
    public interface IAvaliacaoRepository
    {
        List<Avaliacoes> ListarPorFilme(Guid filmeId);

        Avaliacoes? BuscarPorId(Guid id);

        bool JaAvaliou(Guid filmeId, Guid usuarioId);

        void Cadastrar(Avaliacoes avaliacao);
    }
}
