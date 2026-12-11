using API_CINESENAI.DTO;
using API_CINESENAI.Interfaces;
using API_CINESENAI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API_CINESENAI.Controllers
{
    /// <summary>Reservas do usuário logado. Todas as rotas pedem token (o usuário vem do token).</summary>
    [Route("api/reservas")]
    [ApiController]
    [Authorize]
    public class ReservaController : ControllerBase
    {
        private readonly IReservaRepository _reservaRepository;
        private readonly ISessaoRepository _sessaoRepository;

        public ReservaController(IReservaRepository reservaRepository, ISessaoRepository sessaoRepository)
        {
            _reservaRepository = reservaRepository;
            _sessaoRepository = sessaoRepository;
        }

        // Id do usuário logado (claim "id" do token)
        private Guid UsuarioLogadoId => Guid.Parse(User.FindFirst("id")!.Value);

        // POST api/reservas
        [HttpPost]
        public IActionResult Cadastrar(ReservaCadastroDTO dto)
        {
            if (dto.AssentoIds == null || dto.AssentoIds.Count == 0)
                return BadRequest(new { mensagem = "Selecione ao menos um assento." }); // 400

            Sessoes? sessao = _sessaoRepository.BuscarPorId(dto.SessaoId);
            if (sessao == null)
                return NotFound(new { mensagem = "Sessão não encontrada." }); // 404

            // Os assentos precisam ser da sala dessa sessão
            var assentos = _sessaoRepository.AssentosDaSala(sessao.SalaId)
                .Where(a => dto.AssentoIds.Contains(a.Id))
                .ToList();

            if (assentos.Count != dto.AssentoIds.Distinct().Count())
                return BadRequest(new { mensagem = "Algum assento não pertence à sala desta sessão." });

            var ocupados = _sessaoRepository.AssentosOcupados(sessao.Id);
            if (assentos.Any(a => ocupados.Contains(a.Id)))
                return Conflict(new { mensagem = "Algum assento já foi reservado." }); // 409

            Reservas reserva = _reservaRepository.Cadastrar(UsuarioLogadoId, sessao.Id, sessao.Preco, assentos.Select(a => a.Id).ToList());

            // Busca de novo para trazer usuário, sessão e assentos
            return StatusCode(201, Conversoes.Reserva(_reservaRepository.BuscarPorId(reserva.Id)!)); // 201
        }

        // GET api/reservas/minhas
        [HttpGet("minhas")]
        public IActionResult ListarMinhas()
        {
            var lista = _reservaRepository.ListarPorUsuario(UsuarioLogadoId).Select(Conversoes.Reserva);
            return Ok(lista); // 200
        }

        // DELETE api/reservas/{id}  (cancela, não apaga)
        [HttpDelete("{id}")]
        public IActionResult Cancelar(Guid id)
        {
            Reservas? reserva = _reservaRepository.BuscarPorId(id);

            if (reserva == null)
                return NotFound(new { mensagem = "Reserva não encontrada." }); // 404

            // Só o dono da reserva ou um ADMIN pode cancelar
            if (reserva.UsuarioId != UsuarioLogadoId && !User.IsInRole("ADMIN"))
                return StatusCode(403, new { mensagem = "Acesso negado." }); // 403

            _reservaRepository.Cancelar(id);
            return NoContent(); // 204
        }
    }
}
