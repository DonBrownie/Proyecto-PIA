using Proyecto.Datos.Models;

namespace Proyecto.Datos.Repositories.Interfaces;
public interface ICancionRepository
{
    Task<List<Cancion>> ObtenerTodasAsync();
    Task<Cancion?> ObtenerPorIdAsync(int id);
    Task AgregarAsync(Cancion cancion);
    Task ActualizarAsync(Cancion cancion);
    Task BorrarAsync(Cancion cancion);
}
