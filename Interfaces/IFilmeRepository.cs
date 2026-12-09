using API_CINESENAI.Models;

namespace API_CINESENAI.Interfaces
{
    /// <summary>Contrato do CRUD de filmes.</summary>
    public interface IFilmeRepository
    {
        List<Filmes> ListarTodos();

        Filmes? BuscarPorId(Guid id);

        void Cadastrar(Filmes filme);

        void Atualizar(Guid id, Filmes filme);

        void Deletar(Guid id);

        void AtualizarPoster(Guid id, string? urlPoster);
    }
}
