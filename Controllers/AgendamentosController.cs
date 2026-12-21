using System.Security.Claims;
using Banca_online.Data;
using Banca_online.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Banca_online.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AgendamentosController : ControllerBase
    {
        private const decimal TaxaPlataformaPercentual = 0.05m;
        private readonly AppDbContext _db;

        public AgendamentosController(AppDbContext db)
        {
            _db = db;
        }

        private int UsuarioId
        {
            get
            {
                var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);
                return int.TryParse(claim, out var id) ? id : 0;
            }
        }

        private string RoleAtual => User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;

        [HttpGet("meus")]
        public async Task<IActionResult> ListarMeusAgendamentos()
        {
            var id = UsuarioId;
            if (id <= 0) return Unauthorized();

            var query = _db.Agendamentos.AsNoTracking().AsQueryable();

            if (RoleAtual.Equals("Professor", StringComparison.OrdinalIgnoreCase))
                query = query.Where(a => a.ProfessorUsuarioId == id);
            else if (RoleAtual.Equals("Responsavel", StringComparison.OrdinalIgnoreCase))
                query = query.Where(a => a.ResponsavelUsuarioId == id);
            else if (!RoleAtual.Equals("Admin", StringComparison.OrdinalIgnoreCase) &&
                     !RoleAtual.Equals("Administrador", StringComparison.OrdinalIgnoreCase))
                return Forbid();

            var itens = await query
                .OrderByDescending(a => a.CriadoEm)
                .ToListAsync();

            var responsavelIds = itens.Select(a => a.ResponsavelUsuarioId).Distinct().ToList();
            var responsaveis = await _db.Responsaveis.AsNoTracking()
                .Where(r => r.UsuarioId.HasValue && responsavelIds.Contains(r.UsuarioId.Value))
                .ToDictionaryAsync(r => r.UsuarioId!.Value);

            var professoresIds = itens.Select(a => a.ProfessorUsuarioId).Distinct().ToList();
            var professores = await _db.Professores.AsNoTracking()
                .Where(p => p.UsuarioId.HasValue && professoresIds.Contains(p.UsuarioId.Value))
                .ToDictionaryAsync(p => p.UsuarioId!.Value);

            var resposta = itens.Select(a =>
            {
                responsaveis.TryGetValue(a.ResponsavelUsuarioId, out var resp);
                professores.TryGetValue(a.ProfessorUsuarioId, out var prof);

                var confirmadoOuConcluido =
                    a.Estado == EstadoAgendamento.Confirmado ||
                    a.Estado == EstadoAgendamento.Concluido;

                var enderecoLiberado =
                    a.Modalidade == ModalidadeAula.Presencial &&
                    confirmadoOuConcluido;

                return new
                {
                    a.Id,
                    a.ProfessorUsuarioId,
                    professorNome = prof?.Nome ?? "Professor(a)",
                    a.ResponsavelUsuarioId,
                    responsavelNome = resp?.Nome ?? "Responsável",
                    alunoNome = resp?.NomeAluno ?? "Aluno(a)",
                    materias = ParseMaterias(a.MateriasCsv),
                    modalidade = a.Modalidade.ToString(),
                    estado = a.Estado.ToString(),
                    a.DataHoraAula,
                    a.ValorBruto,
                    a.TaxaPlataforma,
                    a.ValorLiquidoProfessor,
                    a.CriadoEm,
                    enderecoLiberado,
                    contato = enderecoLiberado ? new { telefone = resp?.Telefone } : null,
                    contatoProfessor = confirmadoOuConcluido ? new { telefone = prof?.Telefone } : null
                };
            });

            return Ok(resposta);
        }

        [HttpPost]
        [Authorize(Roles = "Responsavel")]
        public async Task<IActionResult> SolicitarAgendamento([FromBody] CriarAgendamentoDTO dto)
        {
            var responsavelUsuarioId = UsuarioId;
            if (responsavelUsuarioId <= 0) return Unauthorized();

            var professor = await _db.Professores.AsNoTracking()
                .FirstOrDefaultAsync(p => p.UsuarioId == dto.ProfessorUsuarioId);
            if (professor == null)
                return NotFound(new { erro = "Professor não encontrado." });

            var materias = (dto.Materias ?? new List<string>())
                .Select(m => m.Trim())
                .Where(m => !string.IsNullOrWhiteSpace(m))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            if (materias.Count == 0)
                return BadRequest(new { erro = "Selecione ao menos uma disciplina." });

            var habilitadas = ParseMaterias(professor.DisciplinasHabilitadasCsv);
            if (habilitadas.Count > 0)
            {
                var naoHabilitadas = materias
                    .Where(m => !habilitadas.Contains(m, StringComparer.OrdinalIgnoreCase))
                    .ToList();

                if (naoHabilitadas.Count > 0)
                    return BadRequest(new
                    {
                        erro = "O professor não possui formação habilitada para todas as matérias selecionadas.",
                        materiasInvalidas = naoHabilitadas
                    });
            }

            var extras = Math.Max(0, materias.Count - 1);
            var valorBruto = decimal.Round(professor.ValorBaseAula + (extras * professor.AcrescimoPorMateria), 2);
            var taxaPlataforma = decimal.Round(valorBruto * TaxaPlataformaPercentual, 2);
            var valorLiquido = decimal.Round(valorBruto - taxaPlataforma, 2);

            var modalidade = string.Equals(dto.Modalidade, "Presencial", StringComparison.OrdinalIgnoreCase)
                ? ModalidadeAula.Presencial
                : ModalidadeAula.Online;

            if (!professor.UsuarioId.HasValue)
                return BadRequest(new { erro = "Professor sem usuário vinculado." });

            var agendamento = new Agendamento
            {
                ProfessorUsuarioId = professor.UsuarioId.Value,
                ResponsavelUsuarioId = responsavelUsuarioId,
                Modalidade = modalidade,
                Estado = EstadoAgendamento.Pendente,
                DataHoraAula = dto.DataHoraAula,
                MateriasCsv = string.Join(", ", materias),
                ValorBruto = valorBruto,
                TaxaPlataforma = taxaPlataforma,
                ValorLiquidoProfessor = valorLiquido,
                CriadoEm = DateTime.UtcNow
            };

            _db.Agendamentos.Add(agendamento);
            await _db.SaveChangesAsync();

            return CreatedAtAction(nameof(ListarMeusAgendamentos), new { id = agendamento.Id }, new
            {
                agendamento.Id,
                estado = agendamento.Estado.ToString(),
                modalidade = agendamento.Modalidade.ToString(),
                agendamento.DataHoraAula,
                agendamento.ValorBruto,
                agendamento.TaxaPlataforma,
                agendamento.ValorLiquidoProfessor
            });
        }

        [HttpPatch("{id:int}/resposta")]
        [Authorize(Roles = "Professor")]
        public async Task<IActionResult> ResponderAgendamento(int id, [FromBody] RespostaAgendamentoDTO dto)
        {
            var professorUsuarioId = UsuarioId;
            var agendamento = await _db.Agendamentos.FirstOrDefaultAsync(a => a.Id == id);
            if (agendamento == null) return NotFound();

            if (agendamento.ProfessorUsuarioId != professorUsuarioId)
                return Forbid();

            if (agendamento.Estado != EstadoAgendamento.Pendente)
                return BadRequest(new { erro = "Apenas agendamentos pendentes podem ser respondidos." });

            agendamento.Estado = dto.Aceitar ? EstadoAgendamento.Confirmado : EstadoAgendamento.Cancelado;
            await _db.SaveChangesAsync();

            return Ok(new { agendamento.Id, estado = agendamento.Estado.ToString() });
        }

        [HttpPatch("{id:int}/concluir")]
        [Authorize(Roles = "Professor,Admin,Administrador")]
        public async Task<IActionResult> ConcluirAgendamento(int id)
        {
            var agendamento = await _db.Agendamentos.FirstOrDefaultAsync(a => a.Id == id);
            if (agendamento == null) return NotFound();

            if (RoleAtual.Equals("Professor", StringComparison.OrdinalIgnoreCase) &&
                agendamento.ProfessorUsuarioId != UsuarioId)
                return Forbid();

            if (agendamento.Estado != EstadoAgendamento.Confirmado)
                return BadRequest(new { erro = "Apenas agendamentos confirmados podem ser concluídos." });

            agendamento.Estado = EstadoAgendamento.Concluido;
            await _db.SaveChangesAsync();

            return Ok(new { agendamento.Id, estado = agendamento.Estado.ToString() });
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin,Administrador")]
        public async Task<IActionResult> RemoverAgendamento(int id)
        {
            var agendamento = await _db.Agendamentos.FirstOrDefaultAsync(a => a.Id == id);
            if (agendamento == null) return NotFound();

            _db.Agendamentos.Remove(agendamento);
            await _db.SaveChangesAsync();
            return NoContent();
        }

        private static List<string> ParseMaterias(string? csv) =>
            string.IsNullOrWhiteSpace(csv)
                ? new List<string>()
                : csv.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();
    }

    public record CriarAgendamentoDTO(
        int ProfessorUsuarioId,
        List<string> Materias,
        string Modalidade,
        DateTime DataHoraAula
    );

    public record RespostaAgendamentoDTO(bool Aceitar);
}
