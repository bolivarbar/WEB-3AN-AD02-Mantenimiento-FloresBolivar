namespace MantenimientoAutomotriz.Datos.Models;

/// <summary>
/// Representa una fila de la tabla TiposMantenimiento (catálogo de servicios).
/// Se usa para llenar el combobox "Tipo de mantenimiento".
/// </summary>
public class TipoMantenimiento
{
    public int Id { get; set; }

    /// <summary>Nombre que se muestra en el combobox.</summary>
    public string Nombre { get; set; } = string.Empty;

    /// <summary>Descripción opcional del servicio.</summary>
    public string? Descripcion { get; set; }
}