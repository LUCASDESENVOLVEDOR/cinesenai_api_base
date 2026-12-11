using API_CINESENAI.DTO;
using API_CINESENAI.Interfaces;
using API_CINESENAI.Models;
using Microsoft.AspNetCore.Mvc;

namespace API_CINESENAI.Controllers
{
    /// <summary>Painel do administrador: todas as reservas, relatório e promover usuário (rotas abertas).</summary>
    [Route("api/admin")]
    [ApiController]
    public class AdminController : ControllerBase
    {
        private readonly IReservaRepository _reservaRepository;
        private readonly IFilmeRepository _filmeRepository;
        private readonly IUsuarioRepository _usuarioRepository;

        public AdminController(IReservaRepository reservaRepository, IFilmeRepository filmeRepository, IUsuarioRepository usuarioRepository)
        {
            _reservaRepository = reservaRepository;
            _filmeRepository = filmeRepository;
            _usuarioRepository = usuarioRepository;
        }

        // GET api/admin/reservas
        [HttpGet("reservas")]
        public IActionResult ListarReservas()
        {
            var lista = _reservaRepository.ListarTodas().Select(Conversoes.Reserva);
            return Ok(lista); // 200
        }

        // GET api/admin/relatorios  (conta só reservas ATIVAS)
        [HttpGet("relatorios")]
        public IActionResult Relatorio()
        {
            var ativas = _reservaRepository.ListarTodas().Where(r => r.Status == "ATIVA").ToList();

            var relatorio = new RelatorioDTO
            {
                TotalReservas = ativas.Count,
                TotalReceita = ativas.Sum(r => r.Sessao.Preco * r.Assento.Count), // preço × assentos
                Filmes = _filmeRepository.ListarTodos().Select(f => new RelatorioFilmeDTO
                {
                    NomeFilme = f.Titulo,
                    TotalReservas = ativas.Count(r => r.Sessao.FilmeId == f.Id)
                }).ToList()
            };

            return Ok(relatorio);
        }

        // PATCH api/admin/usuarios/{id}/promover
        [HttpPatch("usuarios/{id}/promover")]
        public IActionResult Promover(Guid id)
        {
            Usuarios? usuario = _usuarioRepository.BuscarPorId(id);

            if (usuario == null)
                return NotFound(new { mensagem = "Usuário não encontrado." }); // 404

            _usuarioRepository.Promover(id);

            return Ok(new UsuarioPromovidoDTO { Id = usuario.Id, Nome = usuario.Nome, Cargo = "ADMIN" }); // 200
        }
    }
}
