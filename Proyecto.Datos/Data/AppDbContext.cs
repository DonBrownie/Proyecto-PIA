using Microsoft.EntityFrameworkCore;
using Proyecto.Datos.Models;

namespace Proyecto.Datos.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Cancion> Canciones => Set<Cancion>();

    public DbSet<Usuario> Usuarios => Set<Usuario>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Cancion>(entity =>
        {
            entity.HasIndex(c => c.DatasetId).IsUnique();
            entity.HasIndex(c => c.MySqlId).IsUnique();
            entity.Property(c => c.DatasetId).HasMaxLength(64);
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(u => u.Id);

            entity.HasIndex(u => u.NombreUsuario).IsUnique();
            entity.HasIndex(u => u.Email).IsUnique();

            entity.Property(u => u.NombreUsuario)
                  .HasMaxLength(100)
                  .IsRequired();

            entity.Property(u => u.Email)
                  .HasMaxLength(254)
                  .IsRequired();

            entity.Property(u => u.PasswordHash)
                  .IsRequired();
        });
    }
}