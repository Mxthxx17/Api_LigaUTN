using Api_LigaUTN.Models;
using Microsoft.EntityFrameworkCore;

namespace Api_LigaUTN.Data
{
    public class LigaContext : DbContext
    {
        public LigaContext(DbContextOptions<LigaContext> options) : base(options)
        {
        }

        public DbSet<Equipo> Equipos { get; set; }
        public DbSet<Jugador> Jugadores { get; set; }
        public DbSet<Arbitro> Arbitros { get; set; }
        public DbSet<Partido> Partidos { get; set; }
        public DbSet<Convocatoria> Convocatorias { get; set; }
        public DbSet<Gol> Goles { get; set; }
        public DbSet<Informe> Informes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Equipo>().HasIndex(e => e.Nombre).IsUnique();
            modelBuilder.Entity<Jugador>().HasIndex(j => j.Cedula).IsUnique();
            modelBuilder.Entity<Jugador>().HasIndex(j => new { j.EquipoId, j.NumeroCamiseta }).IsUnique();
            modelBuilder.Entity<Convocatoria>().HasIndex(c => new { c.PartidoId, c.JugadorId }).IsUnique();

            modelBuilder.Entity<Partido>().HasIndex(p => new { p.EquipoLocalId, p.Fecha }).IsUnique();
            modelBuilder.Entity<Partido>().HasIndex(p => new { p.EquipoVisitanteId, p.Fecha }).IsUnique();

            
            modelBuilder.Entity<Partido>().ToTable(t => t.HasCheckConstraint("CK_Partido_Equipos", "\"EquipoLocalId\" <> \"EquipoVisitanteId\""));
            modelBuilder.Entity<Gol>().ToTable(t => t.HasCheckConstraint("CK_Gol_Minuto", "\"Minuto\" BETWEEN 1 AND 120"));

          
            modelBuilder.Entity<Jugador>()
                .HasOne(j => j.Equipo)
                .WithMany(e => e.Jugadores)
                .HasForeignKey(j => j.EquipoId)
                .OnDelete(DeleteBehavior.Restrict);

          
            modelBuilder.Entity<Partido>()
                .HasOne(p => p.EquipoLocal)
                .WithMany()
                .HasForeignKey(p => p.EquipoLocalId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Partido>()
                .HasOne(p => p.EquipoVisitante)
                .WithMany()
                .HasForeignKey(p => p.EquipoVisitanteId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Partido>()
                .HasOne(p => p.Arbitro)
                .WithMany(a => a.Partidos)
                .HasForeignKey(p => p.ArbitroId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Convocatoria>()
                .HasOne(c => c.Partido)
                .WithMany(p => p.Convocados)
                .HasForeignKey(c => c.PartidoId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Convocatoria>()
                .HasOne(c => c.Jugador)
                .WithMany(j => j.Convocatorias)
                .HasForeignKey(c => c.JugadorId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Gol>()
                .HasOne(g => g.Partido)
                .WithMany(p => p.Goles)
                .HasForeignKey(g => g.PartidoId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Gol>()
                .HasOne(g => g.Jugador)
                .WithMany(j => j.Goles)
                .HasForeignKey(g => g.JugadorId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Informe>()
                .HasOne(i => i.Partido)
                .WithOne(p => p.Informe)
                .HasForeignKey<Informe>(i => i.PartidoId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
