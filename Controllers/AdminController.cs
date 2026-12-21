using Banca_online.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Banca_online.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly AppDbContext _db;

        public AdminController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet("metricas")]
        public async Task<IActionResult> Metricas([FromQuery] decimal mensalidadePlataforma = 29.90m)
        {
            var totalAcessos = await _db.RegistrosAcesso.CountAsync();
            var usuariosRegistados = await _db.Usuarios.CountAsync();
            var totalAgendamentos = await _db.Agendamentos.CountAsync();
            var receitaComissao = await _db.Agendamentos.SumAsync(a => a.TaxaPlataforma);
            var assinaturasAtivas = await _db.Usuarios.CountAsync(u => u.MensalidadeAtiva);

            return Ok(new
            {
                totalAcessos,
                usuariosRegistados,
                totalAgendamentos,
                receitaComissao,
                receitaMensalidades = assinaturasAtivas * mensalidadePlataforma
            });
        }

        [HttpGet("acessos")]
        public async Task<IActionResult> Acessos([FromQuery] int limite = 50)
        {
            var logs = await _db.RegistrosAcesso
                .OrderByDescending(r => r.AcessadoEm)
                .Take(Math.Clamp(limite, 1, 200))
                .ToListAsync();

            return Ok(logs);
        }
    }
}
