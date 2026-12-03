// Código generado con apoyo de IA (Claude, Anthropic). Revisado y explicado por el equipo.
// Modificaciones del equipo: [completar con sus cambios]
using BibliotecaEscolar.Models;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaEscolar.Data
{
    public class BibliotecaContext : DbContext
    {
        public BibliotecaContext(DbContextOptions<BibliotecaContext> opciones) : base(opciones)
        {
        }

        public DbSet<Libro> Libros { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Prestamo> Prestamos { get; set; }
        public DbSet<Bibliotecario> Bibliotecarios { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Libro>(e =>
            {
                e.Property(x => x.Titulo).IsRequired().HasMaxLength(150);
                e.Property(x => x.Autor).IsRequired().HasMaxLength(100);
                e.Property(x => x.Isbn).IsRequired().HasMaxLength(20);
                e.Property(x => x.Categoria).IsRequired().HasMaxLength(60);
                e.HasIndex(x => x.Isbn).IsUnique();
            });

            modelBuilder.Entity<Usuario>(e =>
            {
                e.Property(x => x.Nombre).IsRequired().HasMaxLength(100);
                e.Property(x => x.Cedula).IsRequired().HasMaxLength(20);
                e.Property(x => x.Correo).IsRequired().HasMaxLength(120);
                e.Property(x => x.Tipo).HasConversion<string>().HasMaxLength(20);
                e.HasIndex(x => x.Cedula).IsUnique();
            });

            modelBuilder.Entity<Prestamo>(e =>
            {
                // Restrict: no se puede borrar un libro o usuario que tenga préstamos registrados.
                e.HasOne(x => x.Libro).WithMany(l => l.Prestamos)
                    .HasForeignKey(x => x.LibroId).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(x => x.Usuario).WithMany(u => u.Prestamos)
                    .HasForeignKey(x => x.UsuarioId).OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Bibliotecario>(e =>
            {
                e.Property(x => x.Nombre).IsRequired().HasMaxLength(100);
                e.Property(x => x.Correo).IsRequired().HasMaxLength(120);
                e.Property(x => x.ClaveHash).IsRequired();
                e.Property(x => x.Salt).IsRequired();
                e.HasIndex(x => x.Correo).IsUnique();
            });
        }
    }
}
