using System.Data;
using MantenimientoAutomotriz.Datos.Models;
using Microsoft.Data.SqlClient;

namespace MantenimientoAutomotriz.Datos.Repositorios;

/// <summary>Acceso a la tabla TiposMantenimiento con ADO.NET (consultas parametrizadas).</summary>
public class TipoMantenimientoRepositorio : ITipoMantenimientoRepositorio
{
    private readonly IFabricaConexion _fabrica;

    public TipoMantenimientoRepositorio(IFabricaConexion fabrica)
    {
        _fabrica = fabrica;
    }

    public List<TipoMantenimiento> Listar()
    {
        var lista = new List<TipoMantenimiento>();
        const string sql = "SELECT Id, Nombre, Descripcion FROM dbo.TiposMantenimiento ORDER BY Nombre";

        using var conexion = _fabrica.Crear();
        using var comando = new SqlCommand(sql, conexion);
        conexion.Open();

        using var lector = comando.ExecuteReader();
        while (lector.Read())
        {
            lista.Add(Mapear(lector));
        }

        return lista;
    }

    public TipoMantenimiento? ObtenerPorId(int id)
    {
        const string sql = "SELECT Id, Nombre, Descripcion FROM dbo.TiposMantenimiento WHERE Id = @Id";

        using var conexion = _fabrica.Crear();
        using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.Add("@Id", SqlDbType.Int).Value = id;
        conexion.Open();

        using var lector = comando.ExecuteReader();
        return lector.Read() ? Mapear(lector) : null;
    }

    /// <summary>Convierte la fila actual en un TipoMantenimiento (Descripcion puede ser NULL).</summary>
    private static TipoMantenimiento Mapear(SqlDataReader lector) => new()
    {
        Id = lector.GetInt32(0),
        Nombre = lector.GetString(1),
        Descripcion = lector.IsDBNull(2) ? null : lector.GetString(2)
    };
}