using API_CINESENAI.Contexts;
using API_CINESENAI.Interfaces;
using API_CINESENAI.Models;
using Microsoft.EntityFrameworkCore;

namespace API_CINESENAI.Repositories
{
    /// <summary>Sessões (sempre trazendo filme e sala) e assentos ocupados.</summary>
    public class SessaoRepository : ISessaoRepository
    {
        private readonly CineSenaiContext _context;

        public SessaoRepository(CineSenaiContext context)
        {
            _context = context;
        }

        // Filtros opcionais: ?data=2026-12-20 e ?filmeId=...
        public List<Sessoes> Listar(DateTime? data, Guid? filmeId)
        {
            var consulta = _context.Sessoes
                .Include(s => s.Filme)
                .Include(s => s.Sala)
                .AsQueryable();

            if (data != null)
            {
                DateTime dia = data.Value.Date;
                consulta = consulta.Where(s => s.Inicio >= dia && s.Inicio < dia.AddDays(1));
            }

            if (filmeId != null)
                consulta = consulta.Where(s => s.FilmeId == filmeId);

            return consulta.OrderBy(s => s.Inicio).ToList();
        }

        public Sessoes? BuscarPorId(Guid id)
        {
            return _context.Sessoes
                .Include(s => s.Filme)
                .Include(s => s.Sala)
                .FirstOrDefault(s => s.Id == id);
        }

        // Já existe sessão na mesma sala nesse horário?
        public bool TemConflito(Guid salaId, DateTime inicio, DateTime fim)
        {
            return _context.Sessoes.Any(s => s.SalaId == salaId && s.Inicio < fim && s.Fim > inicio);
        }

        public bool TemReservas(Guid id)
        {
            return _context.Reservas.Any(r => r.SessaoId == id);
        }

        public List<Assentos> AssentosDaSala(Guid salaId)
        {
            return _context.Assentos
                .Where(a => a.SalaId == salaId)
                .OrderBy(a => a.Fileira).ThenBy(a => a.Numero)
                .ToList();
        }

        // Ids dos assentos que estão em reservas ATIVAS desta sessão
        public List<Guid> AssentosOcupados(Guid sessaoId)
        {
            return _context.Reservas
                .Where(r => r.SessaoId == sessaoId && r.Status == "ATIVA")
                .SelectMany(r => r.Assento.Select(a => a.Id))
                .ToList();
        }

        public void Cadastrar(Sessoes sessao)
        {
            sessao.Id = Guid.NewGuid();

            _context.Sessoes.Add(sessao);
            _context.SaveChanges();
        }

        public void Deletar(Guid id)
        {
            Sessoes? encontrada = _context.Sessoes.Find(id);

            if (encontrada != null)
            {
                _context.Sessoes.Remove(encontrada);
                _context.SaveChanges();
            }
        }
    }
}
