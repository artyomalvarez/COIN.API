using COIN.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace COIN.Infrastructure.Persistence;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Proyecto> Proyectos { get; set; } = null!;
    public DbSet<Tarea> Tareas { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Relación 1:N
        modelBuilder.Entity<Proyecto>()
            .HasMany(p => p.Tareas)
            .WithOne()
            .HasForeignKey(t => t.ProyectoId) // Usamos la FK
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Tarea>()
            .Property(t => t.Estado)
            .HasConversion<int>();

        modelBuilder.Entity<Tarea>()
            .Property(t => t.Prioridad)
            .HasConversion<int>();

        modelBuilder.Entity<Proyecto>()
            .Property(p => p.FechaInicio)
            .HasColumnType("timestamp without time zone");

        modelBuilder.Entity<Proyecto>()
            .Property(p => p.FechaFin)
            .HasColumnType("timestamp without time zone");

        modelBuilder.Entity<Tarea>()
            .Property(t => t.FechaLimite)
            .HasColumnType("timestamp without time zone");

        var dateTimeConverter = new ValueConverter<DateTime, DateTime>(
            value => DateTime.SpecifyKind(value, DateTimeKind.Unspecified),
            value => DateTime.SpecifyKind(value, DateTimeKind.Unspecified));

        modelBuilder.Entity<Proyecto>().Property(p => p.FechaInicio).HasConversion(dateTimeConverter);
        modelBuilder.Entity<Proyecto>().Property(p => p.FechaFin).HasConversion(dateTimeConverter);
        modelBuilder.Entity<Tarea>().Property(t => t.FechaLimite).HasConversion(dateTimeConverter);
    }
}
