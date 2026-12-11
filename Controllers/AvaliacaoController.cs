using API_CINESENAI.DTO;
using API_CINESENAI.Interfaces;
using API_CINESENAI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API_CINESENAI.Controllers
{
    /// <summary>Avaliações de um filme. Listar é livre; avaliar pede token.</summary>
    [Route("api/filmes/{filmeId}/avaliacoes")]
    [ApiController]
    public class AvaliacaoController : ControllerBase
    {
        private readonly IAvaliacaoRepository _avaliacaoRepository;
        private readonly IFilmeRepository _filmeRepository;

        public AvaliacaoController(IAvaliacaoRepository avaliacaoRepository, IFilmeRepository filmeRepository)
        {
            _avaliacaoRepository = avaliacaoRepository;
            _filmeRepository = filmeRepository;
        }

        // GET api/filmes/{filmeId}/avaliacoes
        [HttpGet]
        public IActionResult Listar(Guid filmeId)
        {
            var lista = _avaliacaoRepository.ListarPorFilme(filmeId).Select(Conversoes.Avaliacao);
            return Ok(lista); // 200
        }

        // POST api/filmes/{filmeId}/avaliacoes
        [HttpPost]
        [Authorize] // precisa saber quem está avaliando
        public IActionResult Cadastrar(Guid filmeId, AvaliacaoCadastroDTO dto)
        {
            if (_filmeRepository.BuscarPorId(filmeId) == null)
                return NotFound(new { mensagem = "Filme não encontrado." }); // 404

            if (dto.Nota < 1 || dto.Nota > 5)
                return BadRequest(new { mensagem = "A nota deve ser de 1 a 5." }); // 400

            Guid usuarioId = Guid.Parse(User.FindFirst("id")!.Value); // vem do token

            if (_avaliacaoRepository.JaAvaliou(filmeId, usuarioId))
                return Conflict(new { mensagem = "Você já avaliou este filme." }); // 409

            var avaliacao = new Avaliacoes
            {
                FilmeId = filmeId,
                UsuarioId = usuarioId,
                Nota = dto.Nota,
                Comentario = dto.Comentario
            };

            _avaliacaoRepository.Cadastrar(avaliacao);

            // Busca de novo para trazer o nome do usuário
            return StatusCode(201, Conversoes.Avaliacao(_avaliacaoRepository.BuscarPorId(avaliacao.Id)!)); // 201
        }
    }
}
