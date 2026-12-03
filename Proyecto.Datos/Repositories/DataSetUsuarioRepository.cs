using Proyecto.Datos.Models;
using Proyecto.Datos.Repositories.Interfaces;

namespace Proyecto.Datos.Repositories;

public sealed class DataSetUsuarioRepository : IUsuarioRepository
{
    private readonly List<Usuario> _usuarios = new();
    private readonly object _lock = new();

    public Task<Usuario?> ObtenerPorNombreAsync(string nombre)
    {
        lock (_lock)
        {
            Usuario? usuario = _usuarios.FirstOrDefault(u =>
                string.Equals(u.NombreUsuario, nombre, StringComparison.OrdinalIgnoreCase));
            return Task.FromResult(usuario);
        }
    }

    public Task<bool> ExisteAsync(string nombre, string email)
    {
        lock (_lock)
        {
            return Task.FromResult(_usuarios.Any(u =>
                string.Equals(u.NombreUsuario, nombre, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(u.Email, email, StringComparison.OrdinalIgnoreCase)));
        }
    }

    public Task GuardarAsync(Usuario usuario)
    {
        lock (_lock)
        {
            usuario.Id = _usuarios.Count == 0 ? 1 : _usuarios.Max(u => u.Id) + 1;
            _usuarios.Add(usuario);
        }

        return Task.CompletedTask;
    }

    public Task ActualizarAsync()
    {
        return Task.CompletedTask;
    }

    public Task<List<Usuario>> ObtenerTodosAsync()
    {
        lock (_lock)
        {
            return Task.FromResult(_usuarios.Select(Copiar).ToList());
        }
    }

    public Task ImportarAsync(IEnumerable<Usuario> usuarios)
    {
        lock (_lock)
        {
            foreach (Usuario usuario in usuarios)
            {
                bool yaExiste = _usuarios.Any(actual =>
                    string.Equals(actual.NombreUsuario, usuario.NombreUsuario, StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(actual.Email, usuario.Email, StringComparison.OrdinalIgnoreCase));
                if (!yaExiste)
                {
                    Usuario copia = Copiar(usuario);
                    copia.Id = _usuarios.Count == 0 ? 1 : _usuarios.Max(actual => actual.Id) + 1;
                    _usuarios.Add(copia);
                }
            }
        }

        return Task.CompletedTask;
    }

    private static Usuario Copiar(Usuario usuario)
    {
        return new Usuario
        {
            Id = usuario.Id,
            NombreUsuario = usuario.NombreUsuario,
            Email = usuario.Email,
            PasswordHash = usuario.PasswordHash
        };
    }
}
