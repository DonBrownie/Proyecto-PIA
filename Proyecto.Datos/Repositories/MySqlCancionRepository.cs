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

    public async Task ImportarAsync(IReadOnlyCollection<Cancion> canciones)
    {
        List<string> ids = canciones
            .Select(c => c.DatasetId)
            .Where(id => !string.IsNullOrWhiteSpace(id))
            .Select(id => id!)
            .Distinct(StringComparer.Ordinal)
            .ToList();
        var existentes = new Dictionary<string, Cancion>(StringComparer.Ordinal);
        foreach (string[] lote in ids.Chunk(1000))
        {
            List<Cancion> encontrados = await _context.Canciones
                .Where(c => c.DatasetId != null && lote.Contains(c.DatasetId))
                .ToListAsync();
            foreach (Cancion existente in encontrados)
            {
                existentes[existente.DatasetId!] = existente;
            }
        }

        foreach (Cancion cancion in canciones)
        {
            if (!string.IsNullOrWhiteSpace(cancion.DatasetId) && existentes.TryGetValue(cancion.DatasetId, out Cancion? existente))
            {
                Copiar(cancion, existente);
                continue;
            }

            _context.Canciones.Add(cancion);
        }

        await _context.SaveChangesAsync();
    }

    private static void Copiar(Cancion origen, Cancion destino)
    {
        destino.DatasetId = origen.DatasetId;
        destino.SpotifyId = origen.SpotifyId;
        destino.Artista = origen.Artista;
        destino.Titulo = origen.Titulo;
        destino.AlbumName = origen.AlbumName;
        destino.TimeSignature = origen.TimeSignature;
        destino.DuracionMs = origen.DuracionMs;
        destino.Explicita = origen.Explicita;
        destino.Anio = origen.Anio;
        destino.Popularidad = origen.Popularidad;
        destino.Bailabilidad = origen.Bailabilidad;
        destino.Energia = origen.Energia;
        destino.Tonalidad = origen.Tonalidad;
        destino.VolumenDb = origen.VolumenDb;
        destino.Modo = origen.Modo;
        destino.Habla = origen.Habla;
        destino.Acustica = origen.Acustica;
        destino.Instrumentalidad = origen.Instrumentalidad;
        destino.Directo = origen.Directo;
        destino.Valencia = origen.Valencia;
        destino.Tempo = origen.Tempo;
        destino.Genero = origen.Genero;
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
