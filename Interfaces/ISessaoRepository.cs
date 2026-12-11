using API_CINESENAI.Models;

namespace API_CINESENAI.Interfaces
{
    /// <summary>Contrato das sessões e dos assentos de cada sessão.</summary>
    public interface ISessaoRepository
    {
        List<Sessoes> Listar(DateTime? data, Guid? filmeId);

        Sessoes? BuscarPorId(Guid id);

        bool TemConflito(Guid salaId, DateTime inicio, DateTime fim);

        bool TemReservas(Guid id);

        List<Assentos> AssentosDaSala(Guid salaId);

        List<Guid> AssentosOcupados(Guid sessaoId);

        void Cadastrar(Sessoes sessao);

        void Deletar(Guid id);
    }
}
