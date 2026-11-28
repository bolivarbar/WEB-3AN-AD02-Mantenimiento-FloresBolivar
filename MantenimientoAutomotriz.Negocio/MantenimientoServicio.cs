using MantenimientoAutomotriz.Datos.Models;
using MantenimientoAutomotriz.Datos.Repositorios;
using Microsoft.Data.SqlClient;

namespace MantenimientoAutomotriz.Negocio;

/// <summary>
/// Capa de Negocio: aplica las reglas y validaciones y coordina los repositorios.
/// El controlador nunca habla directo con la base de datos, solo con este servicio.
/// </summary>
public class MantenimientoServicio : IMantenimientoServicio
{
    // Estados permitidos (deben coincidir con el CHECK de la tabla Mantenimientos).
    private static readonly string[] EstadosPermitidos =
        { "Pendiente", "En revisión", "En proceso", "Finalizado", "Cancelado" };

    // Los repositorios llegan por inyección de dependencias (constructor).
    private readonly IMantenimientoRepositorio _mantenimientos;
    private readonly IVehiculoRepositorio _vehiculos;
    private readonly ITipoMantenimientoRepositorio _tipos;

    public MantenimientoServicio(
        IMantenimientoRepositorio mantenimientos,
        IVehiculoRepositorio vehiculos,
        ITipoMantenimientoRepositorio tipos)
    {
        _mantenimientos = mantenimientos;
        _vehiculos = vehiculos;
        _tipos = tipos;
    }

    // ------------------------- Consultas -------------------------

    public List<Mantenimiento> Listar() => _mantenimientos.Listar();

    public Mantenimiento? ObtenerPorId(int id) => _mantenimientos.ObtenerPorId(id);

    // Catálogos para los combobox: siempre se leen de la base de datos.
    public List<Vehiculo> ListarVehiculos() => _vehiculos.Listar();

    public List<TipoMantenimiento> ListarTipos() => _tipos.Listar();

    public List<string> ListarEstados() => EstadosPermitidos.ToList();

    // ------------------------- Operaciones -------------------------

    public ResultadoOperacion Registrar(Mantenimiento mantenimiento)
    {
        // Al crear, la fecha no puede ser anterior a hoy.
        var errores = Validar(mantenimiento, esCreacion: true);
        if (errores.Count > 0)
        {
            return ResultadoOperacion.Fallido(errores);
        }

        try
        {
            _mantenimientos.Insertar(mantenimiento);
            return ResultadoOperacion.Correcto("Mantenimiento registrado correctamente.");
        }
        catch (SqlException ex)
        {
            // Si SQL Server rechaza algo (restricción, clave foránea, conexión), se devuelve un mensaje claro.
            return ResultadoOperacion.Fallido("No se pudo guardar en la base de datos: " + ex.Message);
        }
    }

    public ResultadoOperacion Actualizar(Mantenimiento mantenimiento)
    {
        // Debe existir el registro que se quiere editar.
        if (_mantenimientos.ObtenerPorId(mantenimiento.Id) == null)
        {
            return ResultadoOperacion.Fallido("El mantenimiento que intenta editar no existe.");
        }

        // Al editar se permite una fecha pasada.
        var errores = Validar(mantenimiento, esCreacion: false);
        if (errores.Count > 0)
        {
            return ResultadoOperacion.Fallido(errores);
        }

        try
        {
            bool actualizado = _mantenimientos.Actualizar(mantenimiento);
            return actualizado
                ? ResultadoOperacion.Correcto("Mantenimiento actualizado correctamente.")
                : ResultadoOperacion.Fallido("No se encontró el mantenimiento para actualizar.");
        }
        catch (SqlException ex)
        {
            return ResultadoOperacion.Fallido("No se pudo actualizar en la base de datos: " + ex.Message);
        }
    }

    public ResultadoOperacion CambiarEstado(int id, string estado)
    {
        if (!EstadosPermitidos.Contains(estado))
        {
            return ResultadoOperacion.Fallido("El estado seleccionado no es válido.");
        }

        try
        {
            bool cambiado = _mantenimientos.CambiarEstado(id, estado);
            return cambiado
                ? ResultadoOperacion.Correcto("Estado cambiado a \"" + estado + "\".")
                : ResultadoOperacion.Fallido("No se encontró el mantenimiento.");
        }
        catch (SqlException ex)
        {
            return ResultadoOperacion.Fallido("No se pudo cambiar el estado: " + ex.Message);
        }
    }

    public ResultadoOperacion Eliminar(int id)
    {
        try
        {
            bool eliminado = _mantenimientos.Eliminar(id);
            return eliminado
                ? ResultadoOperacion.Correcto("Mantenimiento eliminado correctamente.")
                : ResultadoOperacion.Fallido("No se encontró el mantenimiento a eliminar.");
        }
        catch (SqlException ex)
        {
            return ResultadoOperacion.Fallido("No se pudo eliminar en la base de datos: " + ex.Message);
        }
    }

    // ------------------------- Validaciones -------------------------

    /// <summary>
    /// Revisa todas las reglas y devuelve la lista de errores (vacía si todo está bien).
    /// Estas reglas se aplican en el servidor, aunque el navegador ya valide algo.
    /// </summary>
    private List<string> Validar(Mantenimiento m, bool esCreacion)
    {
        var errores = new List<string>();

        // 1) Claves foráneas: deben haberse seleccionado y existir en la base de datos.
        if (m.IdVehiculo <= 0)
        {
            errores.Add("Debe seleccionar un vehículo.");
        }
        else if (_vehiculos.ObtenerPorId(m.IdVehiculo) == null)
        {
            errores.Add("El vehículo seleccionado no existe.");
        }

        if (m.IdTipoMantenimiento <= 0)
        {
            errores.Add("Debe seleccionar un tipo de mantenimiento.");
        }
        else if (_tipos.ObtenerPorId(m.IdTipoMantenimiento) == null)
        {
            errores.Add("El tipo de mantenimiento seleccionado no existe.");
        }

        // 2) Fecha: obligatoria, no domingo y (solo al crear) no anterior a hoy.
        bool fechaValida = m.Fecha != default;
        if (!fechaValida)
        {
            errores.Add("Debe ingresar la fecha.");
        }
        else
        {
            if (esCreacion && m.Fecha.Date < DateTime.Today)
            {
                errores.Add("La fecha no puede ser anterior a hoy.");
            }

            if (m.Fecha.DayOfWeek == DayOfWeek.Sunday)
            {
                errores.Add("No se atiende los domingos.");
            }
        }

        // 3) Hora: de 08:00 a 17:00 (los sábados hasta las 13:00).
        var apertura = new TimeSpan(8, 0, 0);
        var cierre = new TimeSpan(17, 0, 0);
        var cierreSabado = new TimeSpan(13, 0, 0);

        if (m.Hora < apertura || m.Hora > cierre)
        {
            errores.Add("La hora debe estar entre las 08:00 y las 17:00.");
        }
        else if (fechaValida && m.Fecha.DayOfWeek == DayOfWeek.Saturday && m.Hora > cierreSabado)
        {
            errores.Add("Los sábados se atiende solo hasta las 13:00.");
        }

        // 4) Kilometraje: entero entre 0 y 999999 (no negativo).
        if (m.Kilometraje < 0 || m.Kilometraje > 999999)
        {
            errores.Add("El kilometraje debe estar entre 0 y 999999.");
        }

        // 5) Estado: debe ser uno de los permitidos.
        if (!EstadosPermitidos.Contains(m.Estado))
        {
            errores.Add("El estado seleccionado no es válido.");
        }

        // 6) Observaciones: opcionales, máximo 300 caracteres.
        if (m.Observaciones != null && m.Observaciones.Length > 300)
        {
            errores.Add("Las observaciones no pueden superar los 300 caracteres.");
        }

        return errores;
    }
}