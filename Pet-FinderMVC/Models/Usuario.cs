using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace petfinder.Models
{

    public enum TipoUsuario
    {
        Dono, Encontrador, ONG
    }

    public class Usuario
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome é obrigatório.")]
        public string? Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "O email é obrigatório.")]
        public string? Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "A senha é obrigatória.")]
        public string? Senha { get; set; } = string.Empty;

        public string? Telefone { get; set; } = string.Empty;
        [Required(ErrorMessage = "O tipo de usuário é obrigatório.")]
        public TipoUsuario TipoUsuario { get; set; }

        public ICollection<Animal> Animais { get; set; } = new List<Animal>();
    }

   
}
