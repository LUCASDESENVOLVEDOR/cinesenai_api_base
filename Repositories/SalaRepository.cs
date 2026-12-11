using API_CINESENAI.Contexts;
using API_CINESENAI.Interfaces;
using API_CINESENAI.Models;

namespace API_CINESENAI.Repositories
{
    /// <summary>Implementa o CRUD de salas e gera os assentos de cada sala.</summary>
    public class SalaRepository : ISalaRepository
    {
        private readonly CineSenaiContext _context;

        public SalaRepository(CineSenaiContext context)
        {
            _context = context;
        }

        // SELECT * FROM salas ORDER BY nome
        public List<Salas> ListarTodas()
        {
            return _context.Salas.OrderBy(s => s.Nome).ToList();
        }

        // SELECT * FROM salas WHERE id = @id
        public Salas? BuscarPorId(Guid id)
        {
            return _context.Salas.Find(id);
        }

        public Salas? BuscarPorNome(string nome)
        {
            return _context.Salas.FirstOrDefault(s => s.Nome == nome);
        }

        // Existe alguma sessão nessa sala?
        public bool TemSessoes(Guid id)
        {
            return _context.Sessoes.Any(s => s.SalaId == id);
        }

        // INSERT INTO salas + INSERT INTO assentos (um por lugar)
        public void Cadastrar(Salas sala)
        {
            sala.Id = Guid.NewGuid();
            // TotalAssentos NÃO é gravado: o banco calcula (fileiras * assentos por fileira)

            // Gera os assentos: fileiras A, B, C... e números 1, 2, 3...
            for (int f = 0; f < sala.Fileiras; f++)
            {
                for (int n = 1; n <= sala.AssentosPorFileira; n++)
                {
                    sala.Assentos.Add(new Assentos
                    {
                        Id = Guid.NewGuid(),
                        Fileira = ((char)('A' + f)).ToString(),
                        Numero = (byte)n
                    });
                }
            }

            _context.Salas.Add(sala);
            _context.SaveChanges(); // grava a sala e todos os assentos de uma vez
        }

        // DELETE FROM salas WHERE id = @id (os assentos saem junto, em cascata no banco)
        public void Deletar(Guid id)
        {
            Salas? encontrada = _context.Salas.Find(id);

            if (encontrada != null)
            {
                _context.Salas.Remove(encontrada);
                _context.SaveChanges();
            }
        }
    }
}
