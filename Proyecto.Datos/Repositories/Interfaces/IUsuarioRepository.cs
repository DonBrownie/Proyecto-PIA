using Proyecto.Datos.Models;
namespace Proyecto.Datos.Repositories.Interfaces;
public interface IUsuarioRepository
{
    Task<Usuario?> ObtenerPorNombreAsync(string nombre);
    Task<bool> ExisteAsync(string nombre, string email);
    Task GuardarAsync(Usuario usuario);
    Task ActualizarAsync();
}
