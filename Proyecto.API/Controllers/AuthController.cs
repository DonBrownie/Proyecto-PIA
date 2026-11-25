using Microsoft.AspNetCore.Mvc;
using Proyecto.API.DTOs;
using Proyecto.API.Services;
namespace Proyecto.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AuthService _auth;
    public AuthController(AuthService auth) => _auth = auth;
    [HttpPost("registro")]
    public async Task<IActionResult> Registro(RegistroDto dto)
    {
        ///Aqui estamos diciendo que la variable resultado sea la "clase" vista anterior mente por tanto tenemos acceso a los diferentes atributos de esa "calse"
        var resultado = await _auth.RegistrarAsync(dto);
        if (!resultado.Exito)
        {
            return BadRequest(new { mensaje = resultado.Mensaje });
        }
        return StatusCode(201, new { mensaje = resultado.Mensaje, id = resultado.Id });
    }
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        var resultado = await _auth.LoginAsync(dto);
        if (resultado == null)
        {
            return Unauthorized(new { mensaje = "Credenciales incorrectas." });
        }
        return Ok(new { token = resultado.Token, usuario = resultado.Usuario });
    }

}
