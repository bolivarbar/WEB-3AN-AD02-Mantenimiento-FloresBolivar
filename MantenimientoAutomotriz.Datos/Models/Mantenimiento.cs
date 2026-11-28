namespace MantenimientoAutomotriz.Datos.Models;

/// <summary>
/// Representa una fila de la tabla Mantenimientos.
/// Incluye dos propiedades extra (Placa y TipoNombre) que NO son columnas de la tabla:
/// se llenan con un JOIN para que el listado muestre nombres y no solo identificadores.
/// </summary>
public class Mantenimiento
{
    public int Id { get; set; }

    /// <summary>Clave foránea hacia Vehiculos.</summary>
    public int IdVehiculo { get; set; }

    /// <summary>Clave foránea hacia TiposMantenimiento.</summary>
    public int IdTipoMantenimiento { get; set; }

    /// <summary>Fecha programada (columna DATE).</summary>
    public DateTime Fecha { get; set; }

    /// <summary>Hora programada (columna TIME).</summary>
    public TimeSpan Hora { get; set; }

    /// <summary>Kilometraje del vehículo al momento del servicio.</summary>
    public int Kilometraje { get; set; }

    /// <summary>Pendiente, En revisión, En proceso, Finalizado o Cancelado.</summary>
    public string Estado { get; set; } = "Pendiente";

    public string? Observaciones { get; set; }

    // ---- Solo lectura: vienen del JOIN en el listado ----

    /// <summary>Placa del vehículo (se muestra en el listado).</summary>
    public string Placa { get; set; } = string.Empty;

    /// <summary>Nombre del tipo de mantenimiento (se muestra en el listado).</summary>
    public string TipoNombre { get; set; } = string.Empty;
}