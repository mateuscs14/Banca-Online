using Banca_online.Models;

namespace Banca_online.Repositores
{
    public interface IUsuarioRepository
    {
        Task<Usuario?> BuscarPorNome(string nomeUsuario);
        Task Adicionar(Usuario usuario);
    }
}
