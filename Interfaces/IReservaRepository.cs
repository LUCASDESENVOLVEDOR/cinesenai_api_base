using API_CINESENAI.Models;

namespace API_CINESENAI.Interfaces
{
    /// <summary>Contrato das reservas (os assentos ficam na tabela reserva_assentos).</summary>
    public interface IReservaRepository
    {
        List<Reservas> ListarPorUsuario(Guid usuarioId);

        List<Reservas> ListarTodas();

        Reservas? BuscarPorId(Guid id);

        Reservas Cadastrar(Guid usuarioId, Guid sessaoId, decimal preco, List<Guid> assentoIds);

        void Cancelar(Guid id);
    }
}
