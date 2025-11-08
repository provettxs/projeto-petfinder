namespace petfinder.Models
{
    public enum TipoRegistro
    {
        Achado, Perdido
    }

    public enum StatusRegistro
    {
        Aberto, Resolvido
    }

    public class Registro
    {
        public int Id { get; set; }
        public TipoRegistro Tipo { get; set; }
        public StatusRegistro Status { get; set; }
        public DateTime DataHora { get; set; }
        public int AnimalId { get; set; }
        public Animal Animal { get; set; }
        public int LocalizacaoId { get; set; }
        public Localizacao Localizacao { get; set; }
    }
}
