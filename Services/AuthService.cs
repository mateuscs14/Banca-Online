using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Banca_online.Data;
using Banca_online.DTOs;
using Banca_online.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace Banca_online.Services
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _db;
        private readonly IConfiguration _config;

        public AuthService(AppDbContext db, IConfiguration config)
        {
            _db = db;
            _config = config;
        }

        public async Task<AuthResultDTO> RegistrarAsync(CadastroDTO dto)
        {
            var emailNormalizado = dto.Email.Trim().ToLowerInvariant();

            if (await _db.Usuarios.AnyAsync(u => u.Email.ToLower() == emailNormalizado))
                throw new InvalidOperationException("Já existe um usuário cadastrado com este e-mail.");

            if (!Enum.TryParse<PerfilUsuario>(dto.Perfil, true, out var perfil) || perfil == PerfilUsuario.Admin)
                throw new InvalidOperationException("Perfil inválido. Use Responsavel ou Professor.");

            var usuario = new Usuario
            {
                Nome = dto.Nome.Trim(),
                Email = emailNormalizado,
                SenhaHash = GerarHashSenha(dto.Senha),
                Perfil = perfil,
                MensalidadeAtiva = true
            };

            _db.Usuarios.Add(usuario);
            await _db.SaveChangesAsync();

            var dataNascimentoPadrao = DateTime.UtcNow.AddYears(-18);
            const string cpfPadrao = "00000000000";
            const string telefonePadrao = "00000000000";

            if (perfil == PerfilUsuario.Professor)
            {
                var disciplinasCsv = NormalizarCsv(dto.DisciplinasHabilitadas);
                var disciplinaPrincipal = disciplinasCsv
                    .Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .FirstOrDefault() ?? "Geral";

                _db.Professores.Add(new Professor
                {
                    UsuarioId = usuario.Id,
                    Nome = usuario.Nome,
                    Cpf = cpfPadrao,
                    Telefone = telefonePadrao,
                    DataNascimento = dataNascimentoPadrao,
                    ProfessorId = Guid.NewGuid().ToString("N")[..8],
                    Disciplina = disciplinaPrincipal,
                    Formacao = dto.Formacao?.Trim() ?? string.Empty,
                    BioCarreira = dto.BioCarreira?.Trim() ?? string.Empty,
                    DisciplinasHabilitadasCsv = disciplinasCsv,
                    ValorBaseAula = dto.ValorBaseAula ?? 50m,
                    AcrescimoPorMateria = dto.AcrescimoPorMateria ?? 15m
                });
            }
            else
            {
                _db.Responsaveis.Add(new Responsavel
                {
                    UsuarioId = usuario.Id,
                    Nome = usuario.Nome,
                    Cpf = cpfPadrao,
                    Telefone = telefonePadrao,
                    DataNascimento = dataNascimentoPadrao,
                    ResponsavelId = Guid.NewGuid().ToString("N")[..8],
                    NomeAluno = dto.NomeAluno?.Trim() ?? string.Empty,
                    AnoEscolar = Math.Clamp(dto.AnoEscolar ?? 1, 1, 6),
                    NecessidadesCsv = NormalizarCsv(dto.Necessidades)
                });
            }

            await _db.SaveChangesAsync();
            return GerarAuthResult(usuario);
        }

        public async Task<AuthResultDTO?> AutenticarAsync(LoginDTO dto)
        {
            var entrada = dto.Usuario.Trim().ToLowerInvariant();
            var hashDigitado = GerarHashSenha(dto.Senha);

            var usuario = await _db.Usuarios.FirstOrDefaultAsync(u =>
                (u.Email.ToLower() == entrada || u.Nome.ToLower() == entrada) &&
                u.SenhaHash == hashDigitado);

            return usuario is null ? null : GerarAuthResult(usuario);
        }

        private AuthResultDTO GerarAuthResult(Usuario usuario)
        {
            var jwtSection = _config.GetSection("Jwt");
            var chave = jwtSection["Key"] ?? throw new InvalidOperationException("Jwt:Key não configurada.");
            var issuer = jwtSection["Issuer"] ?? "BancaOnline";
            var audience = jwtSection["Audience"] ?? "BancaOnlineClient";
            var expiraEm = DateTime.UtcNow.AddHours(8);

            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
                new(ClaimTypes.Name, usuario.Nome),
                new(ClaimTypes.Email, usuario.Email),
                new(ClaimTypes.Role, usuario.Perfil.ToString())
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(chave));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var tokenDescriptor = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: expiraEm,
                signingCredentials: creds
            );

            var token = new JwtSecurityTokenHandler().WriteToken(tokenDescriptor);

            return new AuthResultDTO(
                usuario.Id,
                usuario.Nome,
                usuario.Email,
                usuario.Perfil.ToString(),
                token,
                expiraEm
            );
        }

        private static string GerarHashSenha(string senha)
        {
            var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(senha));
            return Convert.ToBase64String(bytes);
        }

        private static string NormalizarCsv(string? texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
                return string.Empty;

            return string.Join(",", texto
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Distinct(StringComparer.OrdinalIgnoreCase));
        }
    }
}
