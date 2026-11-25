using Microsoft.AspNetCore.Mvc;
using Proyecto.Datos.Data;

namespace Proyecto.API.Controllers;

[ApiController]
[Route("api/conexion")]
public class ConexionController : ControllerBase
{
    private readonly AppDbContext _context;

    public ConexionController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Comprobar()
    {
        bool conectado = await _context.Database.CanConnectAsync();

        if (conectado)
            return Ok("Conexión con MySQL correcta");

        return StatusCode(503, "No se pudo conectar con MySQL");
    }
}