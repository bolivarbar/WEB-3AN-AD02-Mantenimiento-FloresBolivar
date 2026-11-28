namespace MantenimientoAutomotriz.Datos.Models;

/// <summary>
/// Representa una fila de la tabla Vehiculos.
/// Es una clase simple (POCO): solo guarda datos, sin lógica.
/// </summary>
public class Vehiculo
{
    /// <summary>Clave primaria (identity en SQL Server).</summary>
    public int Id { get; set; }

    /// <summary>Placa única del vehículo, por ejemplo ABC-1234.</summary>
    public string Placa { get; set; } = string.Empty;

    public string Marca { get; set; } = string.Empty;

    public string Modelo { get; set; } = string.Empty;

    /// <summary>Año de fabricación.</summary>
    public int Anio { get; set; }

    /// <summary>Kilometraje actual del vehículo.</summary>
    public int Kilometraje { get; set; }
}