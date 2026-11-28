using MantenimientoAutomotriz.Datos.Models;

namespace MantenimientoAutomotriz.Negocio;

/// <summary>
/// Contrato de la capa de Negocio para los mantenimientos.
/// El controlador solo habla con esta interfaz: aquí se aplican las reglas y validaciones
/// y se coordinan los repositorios de la capa de Datos.
/// </summary>
public interface IMantenimientoServicio
{
    /// <summary>Lista todos los mantenimientos (con placa y nombre del tipo).</summary>
    List<Mantenimiento> Listar();

    /// <summary>Devuelve un mantenimiento por Id, o null si no existe (se usa al editar).</summary>
    Mantenimiento? ObtenerPorId(int id);

    /// <summary>Valida y registra un mantenimiento nuevo.</summary>
    ResultadoOperacion Registrar(Mantenimiento mantenimiento);

    /// <summary>Valida y actualiza un mantenimiento existente.</summary>
    ResultadoOperacion Actualizar(Mantenimiento mantenimiento);

    /// <summary>Cambia solo el estado de un mantenimiento (valida que el estado sea uno permitido).</summary>
    ResultadoOperacion CambiarEstado(int id, string estado);

    /// <summary>Elimina un mantenimiento por Id.</summary>
    ResultadoOperacion Eliminar(int id);

    /// <summary>Vehículos para llenar el combobox (se leen de la base de datos).</summary>
    List<Vehiculo> ListarVehiculos();

    /// <summary>Tipos de mantenimiento para llenar el combobox (se leen de la base de datos).</summary>
    List<TipoMantenimiento> ListarTipos();

    /// <summary>Estados permitidos, para los radio buttons.</summary>
    List<string> ListarEstados();
}