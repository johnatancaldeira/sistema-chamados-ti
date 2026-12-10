using SistemaChamadosTi.Models;
using Microsoft.EntityFrameworkCore;

namespace SistemaChamadosTi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Chamado> Chamados => Set<Chamado>();
    public DbSet<Comentario> Comentarios => Set<Comentario>();
    public DbSet<Solicitante> Solicitantes => Set<Solicitante>();
    public DbSet<Tecnico> Tecnicos => Set<Tecnico>();
    public DbSet<Setor> Setores => Set<Setor>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Chamado>()
            .HasOne(c => c.Setor)
            .WithMany(s => s.Chamados)
            .HasForeignKey(c => c.SetorId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<Chamado>()
            .HasOne(c => c.Solicitante)
            .WithMany(s => s.Chamados)
            .HasForeignKey(c => c.SolicitanteId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<Chamado>()
            .HasOne(c => c.Tecnico)
            .WithMany(t => t.Chamados)
            .HasForeignKey(c => c.TecnicoId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<Comentario>()
            .HasOne(c => c.Chamado)
            .WithMany(c => c.Comentarios)
            .HasForeignKey(c => c.ChamadoId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Solicitante>()
            .HasOne(s => s.Setor)
            .WithMany(s => s.Solicitantes)
            .HasForeignKey(s => s.SetorId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<Tecnico>()
            .HasOne(t => t.Setor)
            .WithMany(s => s.Tecnicos)
            .HasForeignKey(t => t.SetorId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
