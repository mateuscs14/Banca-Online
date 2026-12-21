// BIBLIOTECA PARA RESTRIÇÃO DE INTEGRIDADE DE ATRIBUTOS DA TABELA
using System.ComponentModel.DataAnnotations;

namespace Banca_online.Models
{
    public abstract class Pessoa
    {
        [Key]
        public int Id { get; set; }

        public int? UsuarioId { get; set; }
        public Usuario? Usuario { get; set; }

        [Required, MaxLength(100)]
        public string Nome { get; set; } = string.Empty;

        [Required]
        public DateTime DataNascimento { get; set; }

        [Required, MaxLength(11)]
        public string Cpf { get; set; } = string.Empty;

        [Required, StringLength(20)]
        public string Telefone { get; set; } = string.Empty;
    }
}
