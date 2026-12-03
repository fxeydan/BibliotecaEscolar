// Código generado con apoyo de IA (Claude, Anthropic). Revisado y explicado por el equipo.
// Modificaciones del equipo: [completar con sus cambios]
using BibliotecaEscolar.Data;
using BibliotecaEscolar.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaEscolar
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Capa de presentación: MVC con validación automática del token antifalsificación en los POST.
            builder.Services.AddControllersWithViews(opciones =>
            {
                opciones.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
            });

            // Capa de acceso a datos: Entity Framework Core + SQL Server LocalDB.
            builder.Services.AddDbContext<BibliotecaContext>(opciones =>
                opciones.UseSqlServer(builder.Configuration.GetConnectionString("BibliotecaDb")));

            builder.Services.AddScoped<ILibroRepository, LibroRepository>();
            builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
            builder.Services.AddScoped<IPrestamoRepository, PrestamoRepository>();
            builder.Services.AddScoped<IBibliotecarioRepository, BibliotecarioRepository>();

            // Capa de lógica de negocio.
            builder.Services.AddScoped<LibroService>();
            builder.Services.AddScoped<UsuarioService>();
            builder.Services.AddScoped<PrestamoService>();
            builder.Services.AddScoped<AuthService>();

            // Autenticación básica con cookies.
            builder.Services
                .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(opciones =>
                {
                    opciones.LoginPath = "/Account/Login";
                    opciones.AccessDeniedPath = "/Account/Login";
                    opciones.ExpireTimeSpan = TimeSpan.FromHours(2);
                });

            var app = builder.Build();

            // Crea la base de datos y los datos iniciales la primera vez que se ejecuta.
            using (var alcance = app.Services.CreateScope())
            {
                try
                {
                    var contexto = alcance.ServiceProvider.GetRequiredService<BibliotecaContext>();
                    DbInicializador.Inicializar(contexto);
                }
                catch (Exception ex)
                {
                    app.Logger.LogError(ex, "No se pudo inicializar la base de datos. Verifique que SQL Server LocalDB esté instalado.");
                }
            }

            app.UseExceptionHandler("/Home/Error");
            app.UseStaticFiles();
            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}