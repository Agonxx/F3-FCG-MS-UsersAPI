using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace UsersAPI.Domain.Entities
{
    [Index(nameof(Email), IsUnique = true)]
    public class Usuario
    {
        [Key] public int Id { get; set; }
        [Required][MaxLength(150)] public string Nome { get; set; }
        [Required][EmailAddress][MaxLength(150)] public string Email { get; set; }
        [Required][MaxLength(300)] public string SenhaHash { get; set; }
        [Required] public ETipoUsuario Nivel { get; set; } = ETipoUsuario.Usuario;
        [Required] public DateTime CadastradoEm { get; set; } = DateTime.UtcNow;
        [Required] public bool Ativo { get; set; } = true;
    }
}
