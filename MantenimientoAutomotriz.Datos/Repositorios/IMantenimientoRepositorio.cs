using MantenimientoAutomotriz.Datos.Models;

namespace MantenimientoAutomotriz.Datos.Repositorios;

/// <summary>
/// Operaciones CRUD sobre la tabla Mantenimientos.
/// El repositorio solo ejecuta SQL: las reglas de negocio y validaciones están en la capa de Negocio.
/// </summary>
public interface IMantenimientoRepositorio
{
    /// <summary>Lista todos los mantenimientos con la placa y el nombre del tipo (JOIN).</summary>
    List<Mantenimiento> Listar();

    /// <summary>Devuelve un mantenimiento por su Id, o null si no existe.</summary>
    Mantenimiento? ObtenerPorId(int id);

    /// <summary>Inserta un mantenimiento y devuelve el Id generado.</summary>
    int Insertar(Mantenimiento mantenimiento);

    /// <summary>Actualiza un mantenimiento. Devuelve false si el Id no existe.</summary>
    bool Actualizar(Mantenimiento mantenimiento);

    /// <summary>Cambia solo el estado. Devuelve false si el Id no existe.</summary>
    bool CambiarEstado(int id, string estado);

    /// <summary>Elimina un mantenimiento. Devuelve false si el Id no existe.</summary>
    bool Eliminar(int id);
}