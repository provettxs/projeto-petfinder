using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Http;

namespace petfinder.Models
{
    public enum TipoAnimal
    {
        Cachorro, Gato, Outros
    }
    public enum PorteAnimal
    {
        Pequeno, Médio, Grande
    }

    public class Animal
    {
        public int Id { get; set; }

        [Required]
        public string Nome { get; set; } = string.Empty;

        public string? Foto { get; set; }

        [NotMapped]
        public IFormFile? ImagemUpload { get; set; }

        [Required]
        public TipoAnimal Tipo { get; set; }

        [Required]
        public PorteAnimal Porte { get; set; }

        [Range(0, 50)]
        public int Idade { get; set; }

        [Required]
        public string Raca { get; set; } = string.Empty;

        [Required]
        public string Descricao { get; set; } = string.Empty;

        public bool EstaPerdido { get; set; }

        public string Status => EstaPerdido ? "Perdido" : "Encontrado";

        [Display(Name = "Cor Predominante")]
        public string Cor { get; set; } = string.Empty;

        [Display(Name = "Última Localização")]
        public string? UltimaLocalizacao { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Data de Desaparecimento")]
        public DateTime? DataDesaparecimento { get; set; }

        [Required]
        public int UsuarioId { get; set; }

        public Usuario? Usuario { get; set; }

        [Display(Name = "Localização")]
        public int? LocalizacaoId { get; set; }   // FK opcional

        [ForeignKey("LocalizacaoId")]
        public Localizacao? Localizacao { get; set; }

        [Display(Name = "Última Localização")]

        public DateTime DataRegistro { get; set; } = DateTime.Now;

        public double Latitude { get; set; }
        public double Longitude { get; set; }

    }
}