using MantenimientoAutomotriz.Datos.Models;

namespace MantenimientoAutomotriz.Datos.Repositorios;

/// <summary>Lectura de vehículos (se usa para el combobox y para validar la clave foránea).</summary>
public interface IVehiculoRepositorio
{
    /// <summary>Devuelve todos los vehículos ordenados por placa.</summary>
    List<Vehiculo> Listar();

    /// <summary>Devuelve el vehículo con ese Id, o null si no existe.</summary>
    Vehiculo? ObtenerPorId(int id);
}