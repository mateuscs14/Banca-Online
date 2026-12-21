using Banca_online.Data;
using Banca_online.DTOs;
using Banca_online.Models;
using Microsoft.EntityFrameworkCore;

namespace Banca_online.Services
{
    public class ProfessorService : IProfessorService
    {
        private readonly AppDbContext _db;

        public ProfessorService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<IEnumerable<ProfessorDTO>> ListarTodos(string? disciplina = null)
        {
            var query = _db.Professores
                .AsNoTracking()
                .Include(p => p.Usuario)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(disciplina))
            {
                var termo = disciplina.Trim().ToLower();
                query = query.Where(p => p.Disciplina.ToLower().Contains(termo));
            }

            var lista = await query.ToListAsync();
            return lista.Select(MapearParaDto);
        }

        public async Task<ProfessorDTO?> ObterPorId(int id)
        {
            var professor = await _db.Professores
                .AsNoTracking()
                .Include(p => p.Usuario)
                .FirstOrDefaultAsync(p => p.Id == id);

            return professor is null ? null : MapearParaDto(professor);
        }

        public async Task<ProfessorDTO> Criar(ProfessorDTO professorDto)
        {
            var nomeLimpo = professorDto.Nome.Trim();
            var emailNormalizado = professorDto.Email.Trim().ToLowerInvariant();

            var usuario = await _db.Usuarios
                .FirstOrDefaultAsync(u => u.Email.ToLower() == emailNormalizado);

            if (usuario is not null)
                usuario.Nome = nomeLimpo;

            var entidade = new Professor
            {
                UsuarioId = usuario?.Id,
                Nome = nomeLimpo,
                DataNascimento = professorDto.DataNascimento,
                Cpf = LimparDigitos(professorDto.Cpf),
                Telefone = LimparDigitos(professorDto.Telefone),
                ProfessorId = Guid.NewGuid().ToString("N")[..8],
                Disciplina = professorDto.Disciplina.Trim()
            };

            _db.Professores.Add(entidade);
            await _db.SaveChangesAsync();

            entidade.Usuario = usuario;
            return MapearParaDto(entidade);
        }

        public async Task<ProfessorDTO?> Atualizar(int id, ProfessorDTO professorDto)
        {
            var entidade = await _db.Professores
                .Include(p => p.Usuario)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (entidade is null) return null;

            var nomeNovo = professorDto.Nome.Trim();
            var emailNovo = professorDto.Email.Trim().ToLowerInvariant();

            entidade.Nome = nomeNovo;
            entidade.DataNascimento = professorDto.DataNascimento;
            entidade.Cpf = LimparDigitos(professorDto.Cpf);
            entidade.Telefone = LimparDigitos(professorDto.Telefone);
            entidade.Disciplina = professorDto.Disciplina.Trim();

            var usuario = entidade.Usuario;
            if (usuario is null && !string.IsNullOrWhiteSpace(emailNovo))
            {
                usuario = await _db.Usuarios
                    .FirstOrDefaultAsync(u => u.Email.ToLower() == emailNovo);

                if (usuario is not null)
                    entidade.UsuarioId = usuario.Id;
            }

            if (usuario is not null)
            {
                usuario.Nome = nomeNovo;
                if (!string.IsNullOrWhiteSpace(emailNovo))
                    usuario.Email = emailNovo;
            }

            await _db.SaveChangesAsync();
            return MapearParaDto(entidade);
        }

        public async Task<bool> Remover(int id)
        {
            var entidade = await _db.Professores.FindAsync(id);
            if (entidade is null) return false;

            _db.Professores.Remove(entidade);
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<Agendamento>> ListarAgendamentos(int professorUsuarioId)
        {
            return await _db.Agendamentos
                .Where(a => a.ProfessorUsuarioId == professorUsuarioId)
                .OrderByDescending(a => a.DataHoraAula)
                .ToListAsync();
        }

        private static ProfessorDTO MapearParaDto(Professor p) => new()
        {
            Id = p.Id,
            Nome = p.Nome,
            DataNascimento = p.DataNascimento,
            Cpf = p.Cpf,
            Telefone = p.Telefone,
            Disciplina = p.Disciplina,
            Email = p.Usuario?.Email ?? string.Empty
        };

        private static string LimparDigitos(string valor) =>
            new(valor.Where(char.IsDigit).ToArray());
    }
}
