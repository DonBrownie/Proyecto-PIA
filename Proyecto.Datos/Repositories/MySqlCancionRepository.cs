using Microsoft.EntityFrameworkCore;
using Proyecto.Datos.Data;
using Proyecto.Datos.Models;
using Proyecto.Datos.Repositories.Interfaces;

namespace Proyecto.Datos.Repositories;

public class MySqlCancionRepository : ICancionRepository
{
    private readonly AppDbContext _context;

    public MySqlCancionRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Cancion>> ObtenerTodasAsync()
    {
        return await _context.Canciones.ToListAsync();
    }

    public async Task<Cancion?> ObtenerPorIdAsync(int id)
    {
        return await _context.Canciones.FindAsync(id);
    }

    public async Task AgregarAsync(Cancion cancion)
    {
        _context.Canciones.Add(cancion);
        await _context.SaveChangesAsync();
    }

    public async Task ActualizarAsync(Cancion cancion)
    {
        /// Si usamos una misma entidad para buscar y actualizar no es necesario el .update ya que .net ya hace el seguimiento y sabe cual se a actualizado
        /// En cambio si fuera una nueva entidad y no realizaramos un .Find no realizaria el seguimiento ya que no lo hemos buscado por ende no sabe cual estamos actualizando
        /// Con .Update actualiza todo a pesar de que solo hayamos tocado el nombre del artista, si realiza un seguimiento y solo usamos el SaveChanges sabe que hemos realizado un cambio en el nombre
        /// y solo realizaria la consulta modificando unicamente el nombre del artista
        //_context.Canciones.Update(cancion);

        await _context.SaveChangesAsync();
    }

    public async Task BorrarAsync(Cancion cancion)
    {
        _context.Canciones.Remove(cancion);
        await _context.SaveChangesAsync();
    }


}
