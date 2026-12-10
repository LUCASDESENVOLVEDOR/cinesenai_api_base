using API_CINESENAI.DTO;
using API_CINESENAI.Interfaces;
using API_CINESENAI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API_CINESENAI.Controllers
{
    /// <summary>Salas do cinema. Ao cadastrar, a API gera os assentos. Só o DELETE pede ADMIN.</summary>
    [Route("api/salas")]
    [ApiController]
    public class SalaController : ControllerBase
    {
        private readonly ISalaRepository _salaRepository;

        public SalaController(ISalaRepository salaRepository)
        {
            _salaRepository = salaRepository;
        }

        // GET api/salas
        [HttpGet]
        public IActionResult ListarTodas()
        {
            var lista = _salaRepository.ListarTodas().Select(ParaResposta);
            return Ok(lista); // 200
        }

        // GET api/salas/{id}
        [HttpGet("{id}")]
        public IActionResult BuscarPorId(Guid id)
        {
            Salas? sala = _salaRepository.BuscarPorId(id);

            if (sala == null)
                return NotFound(new { mensagem = "Sala não encontrada." }); // 404

            return Ok(ParaResposta(sala));
        }

        // POST api/salas
        [HttpPost]
        public IActionResult Cadastrar(SalaCadastroDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Nome))
                return BadRequest(new { mensagem = "Informe o nome da sala." }); // 400

            // Fileiras de A a Z (26 letras)
            if (dto.Fileiras < 1 || dto.Fileiras > 26 || dto.AssentosPorFileira < 1)
                return BadRequest(new { mensagem = "Use de 1 a 26 fileiras e pelo menos 1 assento por fileira." });

            if (_salaRepository.BuscarPorNome(dto.Nome) != null)
                return Conflict(new { mensagem = "Já existe uma sala com esse nome." }); // 409

            var sala = new Salas
            {
                Nome = dto.Nome,
                Fileiras = dto.Fileiras,
                AssentosPorFileira = dto.AssentosPorFileira
            };

            _salaRepository.Cadastrar(sala); // calcula o total e gera os assentos
            return StatusCode(201, ParaResposta(sala)); // 201 + sala criada
        }

        // DELETE api/salas/{id}
        [HttpDelete("{id}")]
        [Authorize(Roles = "ADMIN")] // só ADMIN pode apagar
        public IActionResult Deletar(Guid id)
        {
            if (_salaRepository.BuscarPorId(id) == null)
                return NotFound(new { mensagem = "Sala não encontrada." });

            if (_salaRepository.TemSessoes(id))
                return Conflict(new { mensagem = "Sala possui sessões vinculadas." }); // 409

            try
            {
                _salaRepository.Deletar(id);
            }
            catch (DbUpdateException)
            {
                return Conflict(new { mensagem = "Sala possui assentos reservados." });
            }

            return NoContent(); // 204
        }

        // Model → DTO de resposta (sem as listas de assentos e sessões)
        private static SalaRespostaDTO ParaResposta(Salas s) => new()
        {
            Id = s.Id,
            Nome = s.Nome,
            Fileiras = s.Fileiras,
            AssentosPorFileira = s.AssentosPorFileira,
            TotalAssentos = s.TotalAssentos
        };
    }
}
