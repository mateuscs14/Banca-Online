using Banca_online.DTOs;
using Banca_online.Models;

namespace Banca_online.Services
{
    public interface IResponsavelService
    {
        Task<IEnumerable<ResponsavelDTO>> ListarTodos();
        Task<ResponsavelDTO?> ObterPorId(int id);
        Task<ResponsavelDTO> Criar(ResponsavelDTO responsavelDto);
        Task<ResponsavelDTO?> Atualizar(int id, ResponsavelDTO responsavelDto);
        Task<bool> Remover(int id);
        Task<Agendamento> AgendarAulaAsync(
            int responsavelUsuarioId,
            int professorUsuarioId,
            ModalidadeAula modalidade,
            DateTime dataHoraAula,
            List<string> materias,
            decimal valorBaseAula = 50m,
            decimal acrescimoPorMateria = 15m);
    }
}
