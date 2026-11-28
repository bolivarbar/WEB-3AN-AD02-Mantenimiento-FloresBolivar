using Microsoft.AspNetCore.Mvc.Rendering;

namespace MantenimientoAutomotriz.Web.Models;

/// <summary>
/// Datos del formulario de Crear/Editar mantenimiento.
/// Incluye los campos que el usuario llena y las listas de los combobox,
/// que siempre se cargan desde la base de datos (nunca fijas en el HTML).
/// </summary>
public class MantenimientoFormularioViewModel
{
    /// <summary>0 al crear; el Id real al editar.</summary>
    public int Id { get; set; }

    // Los campos son "nullable" para que, si el usuario deja uno vacío, llegue null
    // y sea el servicio de Negocio quien lo valide con un mensaje claro.
    public int? IdVehiculo { get; set; }

    public int? IdTipoMantenimiento { get; set; }

    public DateTime? Fecha { get; set; }

    public TimeSpan? Hora { get; set; }

    public int? Kilometraje { get; set; }

    public string Estado { get; set; } = "Pendiente";

    public string? Observaciones { get; set; }

    // ---- Listas para los combobox y los radio buttons (se llenan en el controlador) ----

    /// <summary>Vehículos: muestra la placa y guarda el IdVehiculo.</summary>
    public SelectList Vehiculos { get; set; } = new SelectList(new List<string>());

    /// <summary>Tipos de mantenimiento: muestra el nombre y guarda el IdTipoMantenimiento.</summary>
    public SelectList Tipos { get; set; } = new SelectList(new List<string>());

    /// <summary>Estados permitidos para los radio buttons.</summary>
    public List<string> Estados { get; set; } = new();
}