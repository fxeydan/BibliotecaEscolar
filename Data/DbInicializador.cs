// Código generado con apoyo de IA (Claude, Anthropic). Revisado y explicado por el equipo.
// Modificaciones del equipo: [completar con sus cambios]
using BibliotecaEscolar.Helpers;
using BibliotecaEscolar.Models;

namespace BibliotecaEscolar.Data
{
    // Crea la base de datos si no existe y agrega datos de ejemplo para poder probar el sistema.
    public static class DbInicializador
    {
        public static void Inicializar(BibliotecaContext contexto)
        {
            contexto.Database.EnsureCreated();

            if (!contexto.Bibliotecarios.Any())
            {
                string salt = SeguridadHelper.GenerarSalt();
                contexto.Bibliotecarios.Add(new Bibliotecario
                {
                    Nombre = "Administrador",
                    Correo = "admin@biblioteca.com",
                    Salt = salt,
                    ClaveHash = SeguridadHelper.HashClave("Admin123*", salt)
                });
            }

            if (!contexto.Libros.Any())
            {
                contexto.Libros.AddRange(
                    new Libro { Titulo = "Cien años de soledad", Autor = "Gabriel García Márquez", Isbn = "978-0307474728", Categoria = "Novela", CantidadTotal = 3, CantidadDisponible = 3 },
                    new Libro { Titulo = "Don Quijote de la Mancha", Autor = "Miguel de Cervantes", Isbn = "978-8420412146", Categoria = "Clásico", CantidadTotal = 2, CantidadDisponible = 2 },
                    new Libro { Titulo = "Mamita Yunai", Autor = "Carlos Luis Fallas", Isbn = "978-9977231237", Categoria = "Novela", CantidadTotal = 4, CantidadDisponible = 4 },
                    new Libro { Titulo = "Introducción a la programación en C#", Autor = "Varios autores", Isbn = "978-1234567897", Categoria = "Tecnología", CantidadTotal = 2, CantidadDisponible = 2 },
                    new Libro { Titulo = "El principito", Autor = "Antoine de Saint-Exupéry", Isbn = "978-0156012195", Categoria = "Infantil", CantidadTotal = 5, CantidadDisponible = 5 });
            }

            if (!contexto.Usuarios.Any())
            {
                contexto.Usuarios.AddRange(
                    new Usuario { Nombre = "Ana Rodríguez", Cedula = "112340567", Correo = "ana@escuela.ac.cr", Tipo = TipoUsuario.Estudiante },
                    new Usuario { Nombre = "Luis Mora", Cedula = "203450678", Correo = "luis@escuela.ac.cr", Tipo = TipoUsuario.Estudiante },
                    new Usuario { Nombre = "Marta Solís", Cedula = "304560789", Correo = "marta@escuela.ac.cr", Tipo = TipoUsuario.Profesor });
            }

            contexto.SaveChanges();
        }
    }
}
