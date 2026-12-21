using Banca_online.Data;
using Banca_online.Models;
using Microsoft.EntityFrameworkCore;

namespace Banca_online.Repositores
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly AppDbContext _context;

        public UsuarioRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Usuario?> BuscarPorNome(string nomeUsuario)
        {
            var termo = nomeUsuario.Trim().ToLower();
            return await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Nome.ToLower() == termo || u.Email.ToLower() == termo);
        }


        public async Task Adicionar(Usuario usuario)
        {
            await _context.Usuarios.AddAsync(usuario);
            await _context.SaveChangesAsync();
        }
    }
}

