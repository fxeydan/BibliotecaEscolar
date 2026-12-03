// Código generado con apoyo de IA (Claude, Anthropic). Revisado y explicado por el equipo.
// Modificaciones del equipo: [completar con sus cambios]
using BibliotecaEscolar.Models;

namespace BibliotecaEscolar.Data
{
    public interface IUsuarioRepository
    {
        List<Usuario> ObtenerTodos(string buscar);
        Usuario ObtenerPorId(int id);
        bool ExisteCedula(string cedula, int excluirId);
        void Agregar(Usuario usuario);
        void Eliminar(Usuario usuario);
        void Guardar();
    }

    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly BibliotecaContext _contexto;

        public UsuarioRepository(BibliotecaContext contexto)
        {
            _contexto = contexto;
        }

        public List<Usuario> ObtenerTodos(string buscar)
        {
            IQueryable<Usuario> consulta = _contexto.Usuarios;
            if (!string.IsNullOrWhiteSpace(buscar))
            {
                buscar = buscar.Trim();
                consulta = consulta.Where(u => u.Nombre.Contains(buscar) || u.Cedula.Contains(buscar) || u.Correo.Contains(buscar));
            }
            return consulta.OrderBy(u => u.Nombre).ToList();
        }

        public Usuario ObtenerPorId(int id)
        {
            return _contexto.Usuarios.FirstOrDefault(u => u.Id == id);
        }

        public bool ExisteCedula(string cedula, int excluirId)
        {
            return _contexto.Usuarios.Any(u => u.Cedula == cedula && u.Id != excluirId);
        }

        public void Agregar(Usuario usuario)
        {
            _contexto.Usuarios.Add(usuario);
        }

        public void Eliminar(Usuario usuario)
        {
            _contexto.Usuarios.Remove(usuario);
        }

        public void Guardar()
        {
            _contexto.SaveChanges();
        }
    }
}
