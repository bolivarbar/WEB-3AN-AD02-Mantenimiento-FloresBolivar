using Microsoft.Data.SqlClient;

namespace MantenimientoAutomotriz.Datos.Repositorios;

/// <summary>
/// Contrato para obtener conexiones a SQL Server.
/// Los repositorios dependen de esta interfaz y no conocen la cadena de conexión.
/// </summary>
public interface IFabricaConexion
{
    /// <summary>Crea una conexión nueva (aún cerrada). Quien la use debe cerrarla (using).</summary>
    SqlConnection Crear();
}