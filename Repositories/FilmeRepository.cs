using API_CINESENAI.Contexts;
using API_CINESENAI.Interfaces;
using API_CINESENAI.Models;

namespace API_CINESENAI.Repositories
{
    /// <summary>Implementa o CRUD de filmes usando o Entity Framework.</summary>
    public class FilmeRepository : IFilmeRepository
    {
        private readonly CineSenaiContext _context;

        public FilmeRepository(CineSenaiContext context)
        {
            _context = context;
        }

        // SELECT * FROM filmes ORDER BY titulo
        public List<Filmes> ListarTodos()
        {
            return _context.Filmes.OrderBy(f => f.Titulo).ToList();
        }

        // SELECT * FROM filmes WHERE id = @id
        public Filmes? BuscarPorId(Guid id)
        {
            return _context.Filmes.Find(id);
        }

        // INSERT INTO filmes
        public void Cadastrar(Filmes filme)
        {
            filme.Id = Guid.NewGuid(); // o banco não gera o id sozinho

            _context.Filmes.Add(filme);
            _context.SaveChanges();
        }

        // UPDATE filmes SET ... WHERE id = @id
        public void Atualizar(Guid id, Filmes filme)
        {
            Filmes? encontrado = _context.Filmes.Find(id);

            if (encontrado != null)
            {
                encontrado.Titulo = filme.Titulo;
                encontrado.Genero = filme.Genero;
                encontrado.DuracaoMinutos = filme.DuracaoMinutos;
                encontrado.Descricao = filme.Descricao;
                encontrado.UrlPoster = filme.UrlPoster;

                _context.SaveChanges();
            }
        }

        // DELETE FROM filmes WHERE id = @id
        public void Deletar(Guid id)
        {
            Filmes? encontrado = _context.Filmes.Find(id);

            if (encontrado != null)
            {
                _context.Filmes.Remove(encontrado);
                _context.SaveChanges();
            }
        }

        // UPDATE filmes SET url_poster = @urlPoster WHERE id = @id
        public void AtualizarPoster(Guid id, string? urlPoster)
        {
            Filmes? encontrado = _context.Filmes.Find(id);

            if (encontrado != null)
            {
                encontrado.UrlPoster = urlPoster;
                _context.SaveChanges();
            }
        }
    }
}
