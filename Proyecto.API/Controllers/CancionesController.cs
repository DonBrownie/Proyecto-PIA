using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Proyecto.API.Services;
using Proyecto.Datos.Models;
using Proyecto.API.DTOs;
namespace Proyecto.API.Controllers;

[ApiController]
[Route("api/canciones")]
[Authorize]
public class CancionesController : ControllerBase
{
    private readonly CancionService _servicio;

    public CancionesController(CancionService servicio)
    {
        _servicio = servicio;
    }

    [HttpGet]
    public async Task<ActionResult<List<Cancion>>> Get()
    {
        return Ok(await _servicio.ObtenerTodasAsync());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Cancion>> Get(int id)
    {
        var cancion = await _servicio.ObtenerPorIdAsync(id);
        return cancion == null ? NotFound() : Ok(cancion);
    }

    //Post crear
    [HttpPost]
    public async Task<ActionResult<Cancion>> Post([FromBody] CancionDto dto)
    {

        Cancion cancion = await _servicio.AgregarAsync(dto);

        return CreatedAtAction(
            nameof(Get),
            new { id = cancion.Id },
            cancion
        );
    }

    //Put actualizar
    [HttpPut("{id}")]
    public async Task<ActionResult<Cancion>> Put(int id, [FromBody] CancionDto dto)
    {
        bool actualizado = await _servicio.ActualizarAsync(id, dto);

        if (actualizado)
        {
            return Ok(new {mensaje = "Cancion actualizada correctamenre"});
        }
        return NotFound(new {mensaje = "No se ha encontrado la cancion"});

    }

    //Delete borrar
    [HttpDelete("{id}")]
    public async Task<ActionResult<Cancion>> Remove(int id)
    {
        bool eliminado = await _servicio.BorrarAsync(id);

        if (eliminado)
        {
            return Ok(new { mensaje = "Cancion borrada correctamenre" });
        }
        return NotFound(new { mensaje = "No se ha encontrado la cancion" });

    }

}
