using System.ComponentModel.DataAnnotations;

namespace Banca_online.DTOs
{
    public class ProfessorDTO
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome é obrigatório.")]
        [StringLength(100, ErrorMessage = "O nome não pode ter mais de 100 caracteres.")]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "A data de nascimento é obrigatória.")]
        [DataType(DataType.Date, ErrorMessage = "A data de nascimento é inválida.")]
        public DateTime DataNascimento { get; set; }

        [Required(ErrorMessage = "O CPF é obrigatório.")]
        [StringLength(11, ErrorMessage = "O CPF não pode ter mais de 11 caracteres.")]
        public string Cpf { get; set; } = string.Empty;

        [Required(ErrorMessage = "O email é obrigatório.")]
        [EmailAddress(ErrorMessage = "O email é inválido.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "A disciplina é obrigatória.")]
        [StringLength(50, ErrorMessage = "A disciplina não pode ter mais de 50 caracteres.")]
        public string Disciplina { get; set; } = string.Empty;

        [Required, MaxLength(11)]
        public string Telefone { get; set; } = string.Empty;
    }
}
