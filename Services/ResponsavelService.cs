using Banca_online.Data;
using Banca_online.DTOs;
using Banca_online.Models;
using Microsoft.EntityFrameworkCore;

namespace Banca_online.Services
{
    public class ResponsavelService : IResponsavelService
    {
        private readonly AppDbContext _db;

        public ResponsavelService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<IEnumerable<ResponsavelDTO>> ListarTodos()
        {
            var lista = await _db.Responsaveis
                .AsNoTracking()
                .Include(r => r.Usuario)
                .ToListAsync();

            return lista.Select(MapearParaDto);
        }

        public async Task<ResponsavelDTO?> ObterPorId(int id)
        {
            var responsavel = await _db.Responsaveis
                .AsNoTracking()
                .Include(r => r.Usuario)
                .FirstOrDefaultAsync(r => r.Id == id);

            return responsavel is null ? null : MapearParaDto(responsavel);
        }

        public async Task<ResponsavelDTO> Criar(ResponsavelDTO responsavelDto)
        {
            var nomeLimpo = responsavelDto.Nome.Trim();
            var emailNormalizado = responsavelDto.Email.Trim().ToLowerInvariant();

            var usuario = await _db.Usuarios
                .FirstOrDefaultAsync(u => u.Email.ToLower() == emailNormalizado);

            if (usuario is not null)
                usuario.Nome = nomeLimpo;

            var entidade = new Responsavel
            {
                UsuarioId = usuario?.Id,
                Nome = nomeLimpo,
                DataNascimento = responsavelDto.DataNascimento,
                Cpf = LimparDigitos(responsavelDto.Cpf),
                Telefone = LimparDigitos(responsavelDto.Telefone),
                ResponsavelId = Guid.NewGuid().ToString("N")[..8]
            };

            _db.Responsaveis.Add(entidade);
            await _db.SaveChangesAsync();

            entidade.Usuario = usuario;
            return MapearParaDto(entidade);
        }

        public async Task<ResponsavelDTO?> Atualizar(int id, ResponsavelDTO responsavelDto)
        {
            var entidade = await _db.Responsaveis
                .Include(r => r.Usuario)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (entidade is null) return null;

            var nomeNovo = responsavelDto.Nome.Trim();
            var emailNovo = responsavelDto.Email.Trim().ToLowerInvariant();

            entidade.Nome = nomeNovo;
            entidade.DataNascimento = responsavelDto.DataNascimento;
            entidade.Cpf = LimparDigitos(responsavelDto.Cpf);
            entidade.Telefone = LimparDigitos(responsavelDto.Telefone);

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
            var entidade = await _db.Responsaveis.FindAsync(id);
            if (entidade is null) return false;

            _db.Responsaveis.Remove(entidade);
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<Agendamento> AgendarAulaAsync(
            int responsavelUsuarioId,
            int professorUsuarioId,
            ModalidadeAula modalidade,
            DateTime dataHoraAula,
            List<string> materias,
            decimal valorBaseAula = 50m,
            decimal acrescimoPorMateria = 15m)
        {
            var materiasLimpas = materias
                .Select(m => m.Trim())
                .Where(m => !string.IsNullOrWhiteSpace(m))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            if (materiasLimpas.Count == 0)
                throw new InvalidOperationException("Selecione pelo menos uma disciplina.");

            var professor = await _db.Professores.FirstOrDefaultAsync(p => p.Id == professorUsuarioId)
                ?? throw new KeyNotFoundException("Professor não encontrado.");

            var habilitadas = professor.DisciplinasHabilitadasCsv
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            if (habilitadas.Count > 0 && materiasLimpas.Any(m => !habilitadas.Contains(m)))
                throw new InvalidOperationException("O professor não tem formação habilitada para todas as disciplinas escolhidas.");

            var baseAula = professor.ValorBaseAula > 0 ? professor.ValorBaseAula : valorBaseAula;
            var acrescimo = professor.AcrescimoPorMateria >= 0 ? professor.AcrescimoPorMateria : acrescimoPorMateria;

            var valorBruto = baseAula + ((materiasLimpas.Count - 1) * acrescimo);
            var taxaPlataforma = Math.Round(valorBruto * 0.05m, 2);

            var agendamento = new Agendamento
            {
                ResponsavelUsuarioId = responsavelUsuarioId,
                ProfessorUsuarioId = professorUsuarioId,
                Modalidade = modalidade,
                Estado = EstadoAgendamento.Pendente,
                DataHoraAula = dataHoraAula,
                MateriasCsv = string.Join(",", materiasLimpas),
                ValorBruto = valorBruto,
                TaxaPlataforma = taxaPlataforma,
                ValorLiquidoProfessor = valorBruto - taxaPlataforma
            };

            _db.Agendamentos.Add(agendamento);
            await _db.SaveChangesAsync();

            return agendamento;
        }

        private static ResponsavelDTO MapearParaDto(Responsavel r) => new()
        {
            Id = r.Id,
            Nome = r.Nome,
            DataNascimento = r.DataNascimento,
            Cpf = r.Cpf,
            Telefone = r.Telefone,
            Email = r.Usuario?.Email ?? string.Empty
        };

        private static string LimparDigitos(string valor) =>
            new(valor.Where(char.IsDigit).ToArray());
    }
}
