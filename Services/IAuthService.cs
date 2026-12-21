using Banca_online.DTOs;
using Banca_online.Models;

namespace Banca_online.Services
{
    public record AuthResultDTO(
        int Id,
        string Nome,
        string Email,
        string Perfil,
        string Token,
        DateTime ExpiraEm
    );

    public interface IAuthService
    {
        Task<AuthResultDTO> RegistrarAsync(CadastroDTO dto);
        Task<AuthResultDTO?> AutenticarAsync(LoginDTO dto);
    }
}
