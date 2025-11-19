using Microsoft.EntityFrameworkCore;

namespace petfinder.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Animal> Animais { get; set; }
        public DbSet<Registro> Registros { get; set; }
        public DbSet<Localizacao> Localizacoes { get; set; }
        public DbSet<Notificacao> Notificacoes { get; set; }
        public DbSet<PasswordResetToken> PasswordResetTokens { get; set; }
    }
}
