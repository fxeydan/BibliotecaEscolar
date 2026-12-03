# Sistema de Gestión de Biblioteca Escolar

Aplicación web para gestionar el catálogo de libros, los usuarios, los préstamos y las devoluciones de una biblioteca escolar.
Proyecto Final de Programación 3 – UISIL.

## Tecnologías
- C# con .NET 8
- ASP.NET Core MVC con Razor
- Entity Framework Core (Code First) y SQL Server LocalDB
- Bootstrap 5 y jQuery (validación del lado del cliente)

## Arquitectura (3 capas)
| Capa | Carpeta | Responsabilidad |
|---|---|---|
| Presentación | `Controllers`, `Views`, `ViewModels` | Recibe las peticiones, valida formularios y muestra pantallas |
| Lógica de negocio | `Services` | Reglas del sistema (disponibilidad, fechas, duplicados) y manejo de errores |
| Acceso a datos | `Data`, `Models` | Entity Framework, repositorios y entidades |

## Requisitos
- Visual Studio 2022 (carga de trabajo "ASP.NET y desarrollo web") con .NET 8 SDK
- SQL Server LocalDB (se instala con Visual Studio)
- Conexión a Internet (Bootstrap y jQuery se cargan desde CDN)

## Instalación y ejecución
1. Clonar el repositorio: `git clone https://github.com/fxeydan/BibliotecaEscolar.git`
2. Abrir `BibliotecaEscolar.csproj` (o la carpeta) con Visual Studio 2022.
3. Si LocalDB tiene otro nombre, ajustar la cadena de conexión `BibliotecaDb` en `appsettings.json`.
4. Presionar **F5**. En la primera ejecución el sistema **crea la base de datos `BibliotecaEscolarDB`** y carga datos de ejemplo (5 libros, 3 usuarios).
5. Iniciar sesión con: `admin@biblioteca.com` / `Admin123*`

## Funcionalidades
- Libros: registrar, consultar (con búsqueda), editar y eliminar
- Usuarios: registrar, consultar, editar y eliminar (estudiantes y profesores)
- Préstamos: registrar con usuario, libro y fecha de devolución esperada
- Devoluciones: marcar como devuelto y actualizar la disponibilidad
- Consultas: libros disponibles, historial por usuario y libros más prestados
- Validaciones: sin préstamos si no hay ejemplares, campos obligatorios, ISBN y cédula únicos
- Inicio de sesión con contraseña protegida (hash PBKDF2 con sal)

## Uso de inteligencia artificial
Parte del código fue generado con apoyo de IA generativa (Claude, Anthropic) y está señalado en un comentario al inicio de cada archivo, junto con las modificaciones realizadas por el equipo.
