using API_CINESENAI.Models;

namespace API_CINESENAI.Interfaces
{
    /// <summary>Contrato do CRUD de salas.</summary>
    public interface ISalaRepository
    {
        List<Salas> ListarTodas();

        Salas? BuscarPorId(Guid id);

        Salas? BuscarPorNome(string nome);

        bool TemSessoes(Guid id);

        void Cadastrar(Salas sala);

        void Deletar(Guid id);
    }
}
