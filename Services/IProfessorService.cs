using Banca_online.DTOs;
using Banca_online.Models;

namespace Banca_online.Services
{
    public interface IProfessorService
    {
        Task<IEnumerable<ProfessorDTO>> ListarTodos(string? disciplina = null);
        Task<ProfessorDTO?> ObterPorId(int id);
        Task<ProfessorDTO> Criar(ProfessorDTO professorDto);
        Task<ProfessorDTO?> Atualizar(int id, ProfessorDTO professorDto);
        Task<bool> Remover(int id);
        Task<IEnumerable<Agendamento>> ListarAgendamentos(int professorUsuarioId);
    }
}
