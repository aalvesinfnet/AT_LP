using AgenciaTurismoParte1.Models;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismoParte1.Data;

public class AgenciaTurismoContext(DbContextOptions<AgenciaTurismoContext> options) : DbContext(options)
{
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<PacoteTuristico> PacotesTuristicos => Set<PacoteTuristico>();
    public DbSet<Reserva> Reservas => Set<Reserva>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<PacoteTuristico>().Property(pacote => pacote.Preco).HasPrecision(18, 2);
        modelBuilder.Entity<PacoteTuristico>().HasMany(pacote => pacote.Destinos).WithMany();
        modelBuilder.Entity<Reserva>()
            .HasIndex(reserva => new { reserva.ClienteId, reserva.PacoteTuristicoId }).IsUnique();
    }
}
