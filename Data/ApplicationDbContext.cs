using NexuxJob.API.Models;
using Microsoft.EntityFrameworkCore;
using NexuxJob.API.Models;

namespace NexuxJob.API.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        // Tablas de la Base de Datos
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Candidato> Candidatos { get; set; }
        public DbSet<Empresa> Empresas { get; set; }
        public DbSet<Oferta> Ofertas { get; set; }
        public DbSet<PreguntaTecnica> PreguntasTecnicas { get; set; }
        public DbSet<Postulacion> Postulaciones { get; set; }
        public DbSet<Post> Posts { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuración de precisión para la Nota del Examen (00.00)
            modelBuilder.Entity<Postulacion>()
                .Property(p => p.NotaExamen)
                .HasPrecision(5, 2);

            // Relación 1:1 entre Usuario y Candidato
            modelBuilder.Entity<Candidato>()
                .HasOne(c => c.Usuario)
                .WithOne()
                .HasForeignKey<Candidato>(c => c.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);

            // Relación 1:1 entre Usuario y Empresa
            modelBuilder.Entity<Empresa>()
                .HasOne(e => e.Usuario)
                .WithOne()
                .HasForeignKey<Empresa>(e => e.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);

            // Configuración de eliminación en cascada para Ofertas y sus Preguntas
            modelBuilder.Entity<Oferta>()
                .HasMany(o => o.Preguntas)
                .WithOne(p => p.Oferta)
                .HasForeignKey(p => p.OfertaId)
                .OnDelete(DeleteBehavior.Cascade);

            // Configuración de eliminación en cascada para Ofertas y sus Postulaciones
            modelBuilder.Entity<Oferta>()
                .HasMany(o => o.Postulaciones)
                .WithOne(p => p.Oferta)
                .HasForeignKey(p => p.OfertaId)
                .OnDelete(DeleteBehavior.NoAction);
            // Usamos NoAction en postulaciones para evitar ciclos de eliminación complicados
        }
    }
}