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
        
        public int Id { get; set; }

        [Required]
        public string Nome { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Senha { get; set; }

        public string Telefone { get; set; }
        public TipoUsuario TipoUsuario { get; set; }

        public ICollection<Animal> Animais { get; set; } = new List<Animal>();
    }

   
}
