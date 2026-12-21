using Banca_online.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PerfilController : ControllerBase
{
    private readonly AppDbContext _db;
    public PerfilController(AppDbContext db) => _db = db;

    private int UsuarioId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet("meu")]
    public async Task<IActionResult> MeuPerfil()
    {
        var usuario = await _db.Usuarios.AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == UsuarioId);
        if (usuario == null) return NotFound();

        var professor = await _db.Professores.AsNoTracking()
            .FirstOrDefaultAsync(p => p.UsuarioId == UsuarioId);
        if (professor != null)
            return Ok(new { tipo = "Professor", usuario.Email, perfil = professor });

        var responsavel = await _db.Responsaveis.AsNoTracking()
            .FirstOrDefaultAsync(r => r.UsuarioId == UsuarioId);
        if (responsavel != null)
            return Ok(new { tipo = "Responsavel", usuario.Email, perfil = responsavel });

        return Ok(new { tipo = usuario.Perfil.ToString(), usuario.Email, perfil = (object?)null });
    }

    [HttpGet("professores")]
    public async Task<IActionResult> ListarProfessores()
    {
        var lista = await (
            from prof in _db.Professores.AsNoTracking()
            join usr in _db.Usuarios.AsNoTracking() on prof.UsuarioId equals usr.Id
            select new
            {
                id = prof.UsuarioId.ToString(),
                name = prof.Nome,
                email = usr.Email,
                formation = prof.Formacao,
                formationDetail = prof.Formacao,
                bio = prof.BioCarreira,
                career = prof.BioCarreira,
                subjects = string.IsNullOrWhiteSpace(prof.DisciplinasHabilitadasCsv)
                    ? new List<string>()
                    : prof.DisciplinasHabilitadasCsv.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList(),
                basePrice = prof.ValorBaseAula,
                extraSubjectPrice = prof.AcrescimoPorMateria,
                rating = 5.0,
                modality = "Ambos",
                city = "Salvador - BA"
            }
        ).ToListAsync();

        return Ok(lista);
    }

    [HttpPut("professor")]
    [Authorize(Roles = "Professor")]
    public async Task<IActionResult> AtualizarProfessor([FromBody] AtualizarProfessorDTO dto)
    {
        var prof = await _db.Professores.FirstOrDefaultAsync(p => p.UsuarioId == UsuarioId);
        if (prof == null) return NotFound();

        prof.Nome = dto.Nome.Trim();
        prof.Formacao = dto.Formacao.Trim();
        prof.BioCarreira = dto.BioCarreira.Trim();
        prof.DisciplinasHabilitadasCsv = string.Join(", ", dto.DisciplinasHabilitadas);
        prof.ValorBaseAula = dto.ValorBaseAula;
        prof.AcrescimoPorMateria = dto.AcrescimoPorMateria;

        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpPut("responsavel")]
    [Authorize(Roles = "Responsavel")]
    public async Task<IActionResult> AtualizarResponsavel([FromBody] AtualizarResponsavelDTO dto)
    {
        var resp = await _db.Responsaveis.FirstOrDefaultAsync(r => r.UsuarioId == UsuarioId);
        if (resp == null) return NotFound();

        resp.Nome = dto.Nome.Trim();
        if (!string.IsNullOrWhiteSpace(dto.Telefone))
            resp.Telefone = dto.Telefone.Trim();
        resp.NomeAluno = dto.NomeAluno.Trim();
        resp.AnoEscolar = dto.AnoEscolar;
        resp.NecessidadesCsv = string.Join(", ", dto.Melhorias);

        await _db.SaveChangesAsync();
        return NoContent();
    }
}

public record AtualizarProfessorDTO(
    string Nome,
    string Formacao,
    string BioCarreira,
    List<string> DisciplinasHabilitadas,
    decimal ValorBaseAula,
    decimal AcrescimoPorMateria
);

public record AtualizarResponsavelDTO(
    string Nome,
    string? Telefone,
    string NomeAluno,
    int AnoEscolar,
    List<string> Melhorias
);
