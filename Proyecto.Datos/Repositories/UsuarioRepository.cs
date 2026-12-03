using Microsoft.EntityFrameworkCore;
using Proyecto.Datos.Data;
using Proyecto.Datos.Models;
using Proyecto.Datos.Repositories.Interfaces;
namespace Proyecto.Datos.Repositories;
public class UsuarioRepository : IUsuarioRepository
{
    private readonly AppDbContext _context;
    public UsuarioRepository(AppDbContext context) => _context = context;
    public Task<Usuario?> ObtenerPorNombreAsync(string nombre)
    {
        return _context.Usuarios.FirstOrDefaultAsync(u => u.NombreUsuario == nombre);
    }
    public Task<bool> ExisteAsync(string nombre, string email) 
    { 
        return _context.Usuarios.AnyAsync(u => u.NombreUsuario == nombre || u.Email == email);
    }
    public async Task GuardarAsync(Usuario usuario)
    {
        _context.Usuarios.Add(usuario);
        await _context.SaveChangesAsync();
    }
    public Task ActualizarAsync() 
    { 
        return _context.SaveChangesAsync(); 
    }
}
