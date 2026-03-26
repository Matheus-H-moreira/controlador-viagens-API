using DriverTrips.API.Models;
using Microsoft.EntityFrameworkCore;

namespace DriverTrips.API.Data
{
    public class AppDbContext : DbContext   
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Motorista> Motoristas { get; set; }
        public DbSet<Rota> Rotas { get; set; }
        public DbSet<Viagem> Viagens { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Viagem>()
                .HasOne(v => v.Motorista)
                .WithMany(m => m.Viagens)
                .HasForeignKey(v => v.MotoristaId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Viagem>()
                .HasOne(v => v.Rota)
                .WithMany()
                .HasForeignKey(v => v.RotaId)
                .OnDelete(DeleteBehavior.Cascade);

            base.OnModelCreating(modelBuilder);
        }
    }
}
