using API_CINESENAI.Contexts;
using API_CINESENAI.Interfaces;
using API_CINESENAI.Models;
using Microsoft.EntityFrameworkCore;

namespace API_CINESENAI.Repositories
{
    /// <summary>Avaliações dos filmes (sempre com o nome do usuário).</summary>
    public class AvaliacaoRepository : IAvaliacaoRepository
    {
        private readonly CineSenaiContext _context;

        public AvaliacaoRepository(CineSenaiContext context)
        {
            _context = context;
        }

        // Mais recentes primeiro
        public List<Avaliacoes> ListarPorFilme(Guid filmeId)
        {
            return _context.Avaliacoes
                .Include(a => a.Usuario)
                .Where(a => a.FilmeId == filmeId)
                .OrderByDescending(a => a.CriadoEm)
                .ToList();
        }

        public Avaliacoes? BuscarPorId(Guid id)
        {
            return _context.Avaliacoes
                .Include(a => a.Usuario)
                .FirstOrDefault(a => a.Id == id);
        }

        // O banco não deixa o mesmo usuário avaliar o mesmo filme duas vezes
        public bool JaAvaliou(Guid filmeId, Guid usuarioId)
        {
            return _context.Avaliacoes.Any(a => a.FilmeId == filmeId && a.UsuarioId == usuarioId);
        }

        public void Cadastrar(Avaliacoes avaliacao)
        {
            avaliacao.Id = Guid.NewGuid();
            avaliacao.CriadoEm = DateTime.UtcNow;

            _context.Avaliacoes.Add(avaliacao);
            _context.SaveChanges();
        }
    }
}
