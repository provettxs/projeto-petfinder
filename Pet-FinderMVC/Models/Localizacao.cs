using System.ComponentModel.DataAnnotations;

namespace petfinder.Models
{
    public class Localizacao
    {
        public int Id { get; set; }

        [Required]
        [StringLength(255)]
        public string Endereco { get; set; } = string.Empty;

        [Range(-90, 90)]
        public double? Latitude { get; set; }

        [Range(-180, 180)]
        public double? Longitude { get; set; }

        public DateTime DataRegistro { get; set; }

    }
}