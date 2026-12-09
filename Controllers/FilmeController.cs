using API_CINESENAI.DTO;
using API_CINESENAI.Interfaces;
using API_CINESENAI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API_CINESENAI.Controllers
{
    /// <summary>CRUD de filmes + upload do pôster. Só o DELETE pede ADMIN.</summary>
    [Route("api/filmes")]
    [ApiController]
    public class FilmeController : ControllerBase
    {
        private readonly IFilmeRepository _filmeRepository;
        private readonly IWebHostEnvironment _ambiente; // para achar a pasta wwwroot

        public FilmeController(IFilmeRepository filmeRepository, IWebHostEnvironment ambiente)
        {
            _filmeRepository = filmeRepository;
            _ambiente = ambiente;
        }

        // GET api/filmes
        [HttpGet]
        public IActionResult ListarTodos()
        {
            var lista = _filmeRepository.ListarTodos().Select(ParaResposta);
            return Ok(lista); // 200
        }

        // GET api/filmes/{id}
        [HttpGet("{id}")]
        public IActionResult BuscarPorId(Guid id)
        {
            Filmes? filme = _filmeRepository.BuscarPorId(id);

            if (filme == null)
                return NotFound(new { mensagem = "Filme não encontrado." }); // 404

            return Ok(ParaResposta(filme));
        }

        // POST api/filmes
        [HttpPost]
        public IActionResult Cadastrar(FilmeCadastroDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Titulo) || string.IsNullOrWhiteSpace(dto.Genero) || dto.DuracaoMinutos <= 0)
                return BadRequest(new { mensagem = "Preencha título, gênero e duração." }); // 400

            Filmes filme = ParaModel(dto);

            _filmeRepository.Cadastrar(filme);
            return StatusCode(201, ParaResposta(filme)); // 201 + filme criado
        }

        // PUT api/filmes/{id}
        [HttpPut("{id}")]
        public IActionResult Atualizar(Guid id, FilmeCadastroDTO dto)
        {
            if (_filmeRepository.BuscarPorId(id) == null)
                return NotFound(new { mensagem = "Filme não encontrado." });

            if (string.IsNullOrWhiteSpace(dto.Titulo) || string.IsNullOrWhiteSpace(dto.Genero) || dto.DuracaoMinutos <= 0)
                return BadRequest(new { mensagem = "Preencha título, gênero e duração." });

            _filmeRepository.Atualizar(id, ParaModel(dto));
            return Ok(ParaResposta(_filmeRepository.BuscarPorId(id)!)); // 200 + filme atualizado
        }

        // DELETE api/filmes/{id}
        [HttpDelete("{id}")]
        [Authorize(Roles = "ADMIN")] // só ADMIN pode apagar
        public IActionResult Deletar(Guid id)
        {
            if (_filmeRepository.BuscarPorId(id) == null)
                return NotFound(new { mensagem = "Filme não encontrado." });

            try
            {
                _filmeRepository.Deletar(id);
            }
            catch (DbUpdateException)
            {
                return Conflict(new { mensagem = "Filme possui sessões cadastradas." }); // 409
            }

            return NoContent(); // 204
        }

        // POST api/filmes/{id}/imagem  (form-data, campo "imagem")
        [HttpPost("{id}/imagem")]
        [Consumes("multipart/form-data")]
        public IActionResult UploadImagem(Guid id, IFormFile imagem)
        {
            if (_filmeRepository.BuscarPorId(id) == null)
                return NotFound(new { mensagem = "Filme não encontrado." });

            if (imagem == null || imagem.Length == 0)
                return BadRequest(new { mensagem = "Envie uma imagem." });

            // Salva em wwwroot/imagens/{id}.jpg (ou .png...)
            string pasta = Path.Combine(_ambiente.WebRootPath, "imagens");
            Directory.CreateDirectory(pasta);

            string nomeArquivo = id + Path.GetExtension(imagem.FileName);
            using (var arquivo = new FileStream(Path.Combine(pasta, nomeArquivo), FileMode.Create))
            {
                imagem.CopyTo(arquivo);
            }

            // URL pública da imagem (servida pelo app.UseStaticFiles)
            string url = $"{Request.Scheme}://{Request.Host}/imagens/{nomeArquivo}";
            _filmeRepository.AtualizarPoster(id, url);

            return Ok(ParaResposta(_filmeRepository.BuscarPorId(id)!)); // 200
        }

        // DELETE api/filmes/{id}/imagem
        [HttpDelete("{id}/imagem")]
        public IActionResult RemoverImagem(Guid id)
        {
            Filmes? filme = _filmeRepository.BuscarPorId(id);

            if (filme == null)
                return NotFound(new { mensagem = "Filme não encontrado." });

            // Apaga o arquivo se ele estiver na nossa pasta de imagens
            if (filme.UrlPoster != null && filme.UrlPoster.Contains("/imagens/"))
            {
                string caminho = Path.Combine(_ambiente.WebRootPath, "imagens", Path.GetFileName(filme.UrlPoster));
                if (System.IO.File.Exists(caminho))
                    System.IO.File.Delete(caminho);
            }

            _filmeRepository.AtualizarPoster(id, null);
            return Ok(ParaResposta(_filmeRepository.BuscarPorId(id)!)); // 200
        }

        // DTO de entrada → Model
        private static Filmes ParaModel(FilmeCadastroDTO dto) => new()
        {
            Titulo = dto.Titulo,
            Genero = dto.Genero,
            DuracaoMinutos = dto.DuracaoMinutos,
            Descricao = dto.Descricao,
            UrlPoster = dto.UrlPoster
        };

        // Model → DTO de resposta (sem as listas de avaliações e sessões)
        private static FilmeRespostaDTO ParaResposta(Filmes f) => new()
        {
            Id = f.Id,
            Titulo = f.Titulo,
            Genero = f.Genero,
            DuracaoMinutos = f.DuracaoMinutos,
            Descricao = f.Descricao,
            UrlPoster = f.UrlPoster
        };
    }
}
