using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Proyecto.API.DTOs;
using Proyecto.Datos.Models;
using Proyecto.Datos.Repositories.Interfaces;
namespace Proyecto.API.Services;

public class AuthService
{
    private readonly IUsuarioRepository _usuarios;
    private readonly IPasswordHasher<Usuario> _hasher;
    private readonly TokenService _tokens;
    public AuthService(IUsuarioRepository usuarios, IPasswordHasher<Usuario> hasher, TokenService tokens)
    {
        _usuarios = usuarios;
        _hasher = hasher;
        _tokens = tokens;
    }


    /// la variable record es como si c# te creara una clase con los parametros dentro de los parentesis y luego devuelve esa "clase" ver AuthController
    public record ResultadoRegistro(bool Exito, int? Id, string Mensaje);
    public record ResultadoLogin(string Token, string Usuario);

    public async Task<ResultadoRegistro> RegistrarAsync(RegistroDto dto)
    {
        var nombre = dto.Usuario.Trim();
        var email = dto.Email.Trim().ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(dto.Contrasena))
        {
            return new ResultadoRegistro(false, null, "Los datos son obligatorios.");
        }

        if (await _usuarios.ExisteAsync(nombre, email))
        {
            return new ResultadoRegistro(false, null, "El usuario o correo ya existe.");
        }

        var usuario = new Usuario { NombreUsuario = nombre, Email = email };
        usuario.PasswordHash = _hasher.HashPassword(usuario, dto.Contrasena);
        try
        {
            await _usuarios.GuardarAsync(usuario);
        }
        catch (DbUpdateException) { return new ResultadoRegistro(false, null, "No se pudo registrar el usuario. Comprueba si ya existe."); }
        return new ResultadoRegistro(true, usuario.Id, "Usuario registrado correctamente.");
    }
    public async Task<ResultadoLogin?> LoginAsync(LoginDto dto)
    {
        var usuario = await _usuarios.ObtenerPorNombreAsync(dto.Usuario.Trim());
        if (usuario == null)
        {
            return null;
        }
        var resultado = _hasher.VerifyHashedPassword(usuario, usuario.PasswordHash, dto.Contrasena);
        if (resultado == PasswordVerificationResult.Failed)
        {
            return null;
        }
        if (resultado == PasswordVerificationResult.SuccessRehashNeeded)
        {
            usuario.PasswordHash = _hasher.HashPassword(usuario, dto.Contrasena);
            await _usuarios.ActualizarAsync();
        }
        return new ResultadoLogin(_tokens.GenerateJwtToken(usuario), usuario.NombreUsuario);
    }
}
