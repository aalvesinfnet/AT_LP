using AgenciaTurismoParte1.Models;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismoParte1.Data;

public class AgenciaTurismoContext(DbContextOptions<AgenciaTurismoContext> options) : DbContext(options)
{
    public DbSet<Cliente> Clientes => Set<Cliente>();
    // Etapa 11: o CRUD usa este conjunto para consultar e gravar destinos no banco.
    public DbSet<Destino> Destinos => Set<Destino>();
    public DbSet<PacoteTuristico> PacotesTuristicos => Set<PacoteTuristico>();
    public DbSet<Reserva> Reservas => Set<Reserva>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Cliente>(e =>
        {
            e.Property(c => c.Nome).IsRequired().HasMaxLength(100);
            e.Property(c => c.Email).IsRequired().HasMaxLength(150);
        });

        modelBuilder.Entity<Destino>(e =>
        {
            e.Property(d => d.Nome).IsRequired().HasMaxLength(100);
            e.Property(d => d.Pais).IsRequired().HasMaxLength(100);
        });

        modelBuilder.Entity<PacoteTuristico>(e =>
        {
            e.Property(p => p.Titulo).IsRequired().HasMaxLength(150);
            e.Property(p => p.Preco).HasPrecision(18, 2);

            // Muitos para muitos: um pacote tem vários destinos e um destino está em vários pacotes
            e.HasMany(p => p.Destinos).WithMany(d => d.Pacotes);
        });

        modelBuilder.Entity<Reserva>(e =>
        {
            // Um para muitos: Cliente -> Reservas
            e.HasOne(r => r.Cliente)
             .WithMany(c => c.Reservas)
             .HasForeignKey(r => r.ClienteId);

            // Um para muitos: PacoteTuristico -> Reservas
            e.HasOne(r => r.PacoteTuristico)
             .WithMany(p => p.Reservas)
             .HasForeignKey(r => r.PacoteTuristicoId);

            // O mesmo cliente não reserva o mesmo pacote duas vezes
            e.HasIndex(r => new { r.ClienteId, r.PacoteTuristicoId }).IsUnique();
        });
    }
}