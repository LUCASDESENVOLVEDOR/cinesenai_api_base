using API_CINESENAI.DTO;
using API_CINESENAI.Interfaces;
using API_CINESENAI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API_CINESENAI.Controllers
{
    /// <summary>Sessões (filme + sala + horário) e mapa de assentos. Só o DELETE pede ADMIN.</summary>
    [Route("api/sessoes")]
    [ApiController]
    public class SessaoController : ControllerBase
    {
        private readonly ISessaoRepository _sessaoRepository;
        private readonly IFilmeRepository _filmeRepository;
        private readonly ISalaRepository _salaRepository;

        public SessaoController(ISessaoRepository sessaoRepository, IFilmeRepository filmeRepository, ISalaRepository salaRepository)
        {
            _sessaoRepository = sessaoRepository;
            _filmeRepository = filmeRepository;
            _salaRepository = salaRepository;
        }

        // GET api/sessoes?data=2026-12-20&filmeId=...
        [HttpGet]
        public IActionResult Listar([FromQuery] DateTime? data, [FromQuery] Guid? filmeId)
        {
            var lista = _sessaoRepository.Listar(data, filmeId).Select(Conversoes.Sessao);
            return Ok(lista); // 200
        }

        // GET api/sessoes/{id}
        [HttpGet("{id}")]
        public IActionResult BuscarPorId(Guid id)
        {
            Sessoes? sessao = _sessaoRepository.BuscarPorId(id);

            if (sessao == null)
                return NotFound(new { mensagem = "Sessão não encontrada." }); // 404

            return Ok(Conversoes.Sessao(sessao));
        }

        // GET api/sessoes/{id}/assentos
        [HttpGet("{id}/assentos")]
        public IActionResult ListarAssentos(Guid id)
        {
            Sessoes? sessao = _sessaoRepository.BuscarPorId(id);

            if (sessao == null)
                return NotFound(new { mensagem = "Sessão não encontrada." });

            var ocupados = _sessaoRepository.AssentosOcupados(id).ToHashSet();

            var lista = _sessaoRepository.AssentosDaSala(sessao.SalaId).Select(a => new AssentoDTO
            {
                Id = a.Id,
                Fileira = a.Fileira,
                Numero = a.Numero,
                Disponivel = !ocupados.Contains(a.Id) // ocupado = está numa reserva ATIVA
            });

            return Ok(lista);
        }

        // POST api/sessoes
        [HttpPost]
        public IActionResult Cadastrar(SessaoCadastroDTO dto)
        {
            if (_filmeRepository.BuscarPorId(dto.FilmeId) == null)
                return NotFound(new { mensagem = "Filme não encontrado." });

            if (_salaRepository.BuscarPorId(dto.SalaId) == null)
                return NotFound(new { mensagem = "Sala não encontrada." });

            if (dto.Fim <= dto.Inicio)
                return BadRequest(new { mensagem = "O fim da sessão precisa ser depois do início." }); // 400

            if (dto.Preco < 0)
                return BadRequest(new { mensagem = "O preço não pode ser negativo." });

            if (_sessaoRepository.TemConflito(dto.SalaId, dto.Inicio, dto.Fim))
                return Conflict(new { mensagem = "Já existe uma sessão nessa sala nesse horário." }); // 409

            var sessao = new Sessoes
            {
                FilmeId = dto.FilmeId,
                SalaId = dto.SalaId,
                Inicio = dto.Inicio,
                Fim = dto.Fim,
                Preco = dto.Preco
            };

            _sessaoRepository.Cadastrar(sessao);

            // Busca de novo para trazer o filme e a sala junto
            return StatusCode(201, Conversoes.Sessao(_sessaoRepository.BuscarPorId(sessao.Id)!)); // 201
        }

        // DELETE api/sessoes/{id}
        [HttpDelete("{id}")]
        [Authorize(Roles = "ADMIN")] // só ADMIN pode apagar
        public IActionResult Deletar(Guid id)
        {
            if (_sessaoRepository.BuscarPorId(id) == null)
                return NotFound(new { mensagem = "Sessão não encontrada." });

            if (_sessaoRepository.TemReservas(id))
                return Conflict(new { mensagem = "Sessão possui reservas." }); // 409

            _sessaoRepository.Deletar(id);
            return NoContent(); // 204
        }
    }
}
