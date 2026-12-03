namespace Proyecto.Datos.Data;

public sealed class PersistenceState
{
    private readonly object _lock = new();
    private string _mode;

    public PersistenceState(string initialMode)
    {
        _mode = Normalize(initialMode);
    }

    public string Mode
    {
        get
        {
            lock (_lock)
            {
                return _mode;
            }
        }
        set
        {
            lock (_lock)
            {
                _mode = Normalize(value);
            }
        }
    }

    public static string Normalize(string mode)
    {
        if (string.Equals(mode, "DataSet", StringComparison.OrdinalIgnoreCase))
        {
            return "DataSet";
        }

        if (string.Equals(mode, "MySql", StringComparison.OrdinalIgnoreCase))
        {
            return "MySql";
        }

        throw new ArgumentException("El modo debe ser 'DataSet' o 'MySql'.", nameof(mode));
    }
}
