using MantenimientoAutomotriz.Datos.Models;

namespace MantenimientoAutomotriz.Datos.Repositorios;

/// <summary>Lectura del catálogo de tipos de mantenimiento.</summary>
public interface ITipoMantenimientoRepositorio
{
    /// <summary>Devuelve todos los tipos ordenados por nombre.</summary>
    List<TipoMantenimiento> Listar();

    /// <summary>Devuelve el tipo con ese Id, o null si no existe.</summary>
    TipoMantenimiento? ObtenerPorId(int id);
}