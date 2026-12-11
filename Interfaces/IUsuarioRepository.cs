using API_CINESENAI.Models;

namespace API_CINESENAI.Interfaces
{
    /// <summary>Contrato do CRUD de usuário: diz O QUE existe, sem implementar.</summary>
    public interface IUsuarioRepository
    {
        List<Usuarios> ListarTodos();

        Usuarios? BuscarPorId(Guid id);

        Usuarios? BuscarPorEmail(string email);

        Usuarios? Autenticar(string email, string senha);

        void Cadastrar(Usuarios usuario, string senha);

        void Atualizar(Guid id, Usuarios usuario, string senha);

        void Deletar(Guid id);

        void Promover(Guid id);
    }
}
