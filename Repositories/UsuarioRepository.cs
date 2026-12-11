using API_CINESENAI.Contexts;
using API_CINESENAI.Interfaces;
using API_CINESENAI.Models;
using Microsoft.AspNetCore.Identity;

namespace API_CINESENAI.Repositories
{
    /// <summary>Implementa o CRUD de usuário usando o Entity Framework.</summary>
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly CineSenaiContext _context;

        // Gera e confere o hash da senha (já vem no ASP.NET, sem pacote extra)
        private readonly PasswordHasher<Usuarios> _hasher = new();

        public UsuarioRepository(CineSenaiContext context)
        {
            _context = context;
        }

        // SELECT * FROM usuarios
        public List<Usuarios> ListarTodos()
        {
            return _context.Usuarios.ToList();
        }

        // SELECT * FROM usuarios WHERE id = @id
        public Usuarios? BuscarPorId(Guid id)
        {
            return _context.Usuarios.Find(id);
        }

        public Usuarios? BuscarPorEmail(string email)
        {
            return _context.Usuarios.FirstOrDefault(u => u.Email == email);
        }

        // Busca pelo e-mail e confere se a senha bate com o hash salvo
        public Usuarios? Autenticar(string email, string senha)
        {
            Usuarios? usuario = BuscarPorEmail(email);

            if (usuario == null)
                return null;

            try
            {
                var resultado = _hasher.VerifyHashedPassword(usuario, usuario.SenhaHash, senha);
                return resultado == PasswordVerificationResult.Failed ? null : usuario;
            }
            catch (FormatException)
            {
                return null; // hash salvo em outro formato
            }
        }

        // INSERT INTO usuarios
        public void Cadastrar(Usuarios usuario, string senha)
        {
            usuario.Id = Guid.NewGuid();         // o banco não gera o id sozinho
            usuario.CriadoEm = DateTime.Now;
            usuario.SenhaHash = _hasher.HashPassword(usuario, senha);

            _context.Usuarios.Add(usuario);
            _context.SaveChanges();
        }

        // UPDATE usuarios SET ... WHERE id = @id
        public void Atualizar(Guid id, Usuarios usuario, string senha)
        {
            Usuarios? encontrado = _context.Usuarios.Find(id);

            if (encontrado != null)
            {
                encontrado.Nome = usuario.Nome;
                encontrado.Email = usuario.Email;
                encontrado.Cargo = usuario.Cargo;
                encontrado.SenhaHash = _hasher.HashPassword(encontrado, senha);

                _context.SaveChanges();
            }
        }

        // DELETE FROM usuarios WHERE id = @id
        public void Deletar(Guid id)
        {
            Usuarios? encontrado = _context.Usuarios.Find(id);

            if (encontrado != null)
            {
                _context.Usuarios.Remove(encontrado);
                _context.SaveChanges();
            }
        }

        // UPDATE usuarios SET cargo = 'ADMIN' WHERE id = @id
        public void Promover(Guid id)
        {
            Usuarios? encontrado = _context.Usuarios.Find(id);

            if (encontrado != null)
            {
                encontrado.Cargo = "ADMIN";
                _context.SaveChanges();
            }
        }
    }
}
