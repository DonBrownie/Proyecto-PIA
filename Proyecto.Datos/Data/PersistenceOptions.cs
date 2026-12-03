namespace Proyecto.Datos.Data;

public sealed class PersistenceOptions
{
    public const string SectionName = "Persistence";

    public string InitialMode { get; set; } = "DataSet";
    public string Router { get; set; } = "Rules";
    public string MySqlServerVersion { get; set; } = "8.0.36";
}
