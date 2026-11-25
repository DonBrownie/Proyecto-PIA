using AutoMapper;
using Proyecto.API.DTOs;
using Proyecto.Datos.Models;
using Proyecto.Datos.Repositories.Interfaces;
namespace Proyecto.API.Services;

public class CancionService
{
    private readonly ICancionRepository _repositorio;
    private readonly IMapper _mapper;

    public CancionService(ICancionRepository repositorio, IMapper mapper)
    {
        _repositorio = repositorio;
        _mapper = mapper;
    }
    public Task<List<Cancion>> ObtenerTodasAsync() => _repositorio.ObtenerTodasAsync();
    public Task<Cancion?> ObtenerPorIdAsync(int id) => _repositorio.ObtenerPorIdAsync(id);
    public async Task<Cancion> AgregarAsync(CancionDto dto)
    {
        Cancion cancion = _mapper.Map<Cancion>(dto);

        await _repositorio.AgregarAsync(cancion);

        return cancion;
    }

    public async Task<bool> ActualizarAsync(int id, CancionDto dto)
    {
        Cancion? cancion = await _repositorio.ObtenerPorIdAsync(id);

        if (cancion == null)
        {
            return false;
        }

        _mapper.Map(dto, cancion);

        await _repositorio.ActualizarAsync(cancion);

        return true;
    }

    public async Task<bool> BorrarAsync(int id)
    {
        Cancion? cancion = await _repositorio.ObtenerPorIdAsync(id);

        if (cancion == null)
        {
            return false;
        }

        await _repositorio.BorrarAsync(cancion);

        return true;

    }
}
