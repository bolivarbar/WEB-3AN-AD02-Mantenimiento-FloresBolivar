using Microsoft.Data.SqlClient;

namespace MantenimientoAutomotriz.Datos.Repositorios;

/// <summary>
/// Crea conexiones a SQL Server usando la cadena de conexión
/// que viene de appsettings.json (se inyecta desde Program.cs).
/// </summary>
public class FabricaConexion : IFabricaConexion
{
    private readonly string _cadenaConexion;

    public FabricaConexion(string cadenaConexion)
    {
        if (string.IsNullOrWhiteSpace(cadenaConexion))
        {
            throw new ArgumentException("La cadena de conexión no está configurada.", nameof(cadenaConexion));
        }

        _cadenaConexion = cadenaConexion;
    }

    public SqlConnection Crear() => new SqlConnection(_cadenaConexion);
}