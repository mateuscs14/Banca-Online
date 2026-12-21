using Banca_online.Data;
using Banca_online.DTOs;
using Banca_online.Models;
using Banca_online.Services;
using Microsoft.AspNetCore.Mvc;

namespace Banca_online.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly AppDbContext _db;

        public AuthController(IAuthService authService, AppDbContext db)
        {
            _authService = authService;
            _db = db;
        }

        [HttpPost("cadastro")]
        public async Task<IActionResult> Cadastro([FromBody] CadastroDTO dto)
        {
            try
            {
                var resultado = await _authService.RegistrarAsync(dto);

                _db.RegistrosAcesso.Add(new RegistroAcesso
                {
                    UsuarioId = resultado.Id,
                    Rota = "/api/auth/cadastro",
                    Perfil = resultado.Perfil
                });
                await _db.SaveChangesAsync();

                return CreatedAtAction(nameof(Login), new { id = resultado.Id }, resultado);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDTO dto)
        {
            var resultado = await _authService.AutenticarAsync(dto);
            if (resultado is null)
                return Unauthorized(new { mensagem = "Usuário ou senha inválidos." });

            _db.RegistrosAcesso.Add(new RegistroAcesso
            {
                UsuarioId = resultado.Id,
                Rota = "/api/auth/login",
                Perfil = resultado.Perfil
            });
            await _db.SaveChangesAsync();

            return Ok(resultado);
        }
    }
}
