using System.ComponentModel.DataAnnotations;

namespace Banca_online.DTOs
{
    public class LoginDTO
    {
        [Required]
        public string Usuario { get; set; } = string.Empty;

        [Required]
        public string Senha { get; set; } = string.Empty;
    }


}
