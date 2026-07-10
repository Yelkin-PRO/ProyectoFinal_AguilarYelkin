using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ProyectoFinal_AguilarYelkin.Models;
using ProyectoFinal_AguilarYelkin.Models;

namespace ProyectoFinal_AguilarYelkin.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Carrera> Carreras { get; set; }

        public DbSet<Curso> Cursos { get; set; }

        public DbSet<Docente> Docentes { get; set; }

        public DbSet<Estudiante> Estudiantes { get; set; }

        public DbSet<Matricula> Matriculas { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Carrera>()
                .Property(c => c.Nombre)
                .HasMaxLength(100);

            builder.Entity<Curso>()
                .Property(c => c.Nombre)
                .HasMaxLength(100);

            builder.Entity<Docente>()
                .Property(d => d.Nombre)
                .HasMaxLength(60);

            builder.Entity<Estudiante>()
                .Property(e => e.Nombre)
                .HasMaxLength(60);
        }
    }
}