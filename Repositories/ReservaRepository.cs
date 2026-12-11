using API_CINESENAI.Contexts;
using API_CINESENAI.Interfaces;
using API_CINESENAI.Models;
using Microsoft.EntityFrameworkCore;

namespace API_CINESENAI.Repositories
{
    /// <summary>Reservas: grava em reservas + reserva_assentos e cancela sem apagar.</summary>
    public class ReservaRepository : IReservaRepository
    {
        private readonly CineSenaiContext _context;

        public ReservaRepository(CineSenaiContext context)
        {
            _context = context;
        }

        // Tudo que o ReservaCompletaDTO precisa
        private IQueryable<Reservas> ConsultaCompleta()
        {
            return _context.Reservas
                .Include(r => r.Usuario)                          // usuarioNome
                .Include(r => r.Assento)                          // reserva_assentos
                .Include(r => r.Sessao).ThenInclude(s => s.Filme) // filme dentro da sessão
                .Include(r => r.Sessao).ThenInclude(s => s.Sala); // sala dentro da sessão
        }

        public List<Reservas> ListarPorUsuario(Guid usuarioId)
        {
            return ConsultaCompleta()
                .Where(r => r.UsuarioId == usuarioId)
                .OrderByDescending(r => r.CriadoEm)
                .ToList();
        }

        public List<Reservas> ListarTodas()
        {
            return ConsultaCompleta()
                .OrderByDescending(r => r.CriadoEm)
                .ToList();
        }

        public Reservas? BuscarPorId(Guid id)
        {
            return ConsultaCompleta().FirstOrDefault(r => r.Id == id);
        }

        // INSERT INTO reservas + INSERT INTO reserva_assentos (um por assento)
        public Reservas Cadastrar(Guid usuarioId, Guid sessaoId, decimal preco, List<Guid> assentoIds)
        {
            var reserva = new Reservas
            {
                Id = Guid.NewGuid(),
                UsuarioId = usuarioId,
                SessaoId = sessaoId,
                Status = "ATIVA",
                PrecoUnitario = preco,
                CriadoEm = DateTime.UtcNow
            };

            // Busca os assentos escolhidos e liga na reserva
            var assentos = _context.Assentos.Where(a => assentoIds.Contains(a.Id)).ToList();
            foreach (var assento in assentos)
                reserva.Assento.Add(assento); // o EF grava na reserva_assentos

            _context.Reservas.Add(reserva);
            _context.SaveChanges();

            return reserva;
        }

        // Cancelar NÃO apaga: só muda o status
        public void Cancelar(Guid id)
        {
            Reservas? encontrada = _context.Reservas.Find(id);

            if (encontrada != null)
            {
                encontrada.Status = "CANCELADA";
                _context.SaveChanges();
            }
        }
    }
}
