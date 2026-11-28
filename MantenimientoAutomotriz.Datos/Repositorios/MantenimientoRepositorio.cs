using System.Data;
using MantenimientoAutomotriz.Datos.Models;
using Microsoft.Data.SqlClient;

namespace MantenimientoAutomotriz.Datos.Repositorios;

/// <summary>
/// CRUD de mantenimientos con ADO.NET (Microsoft.Data.SqlClient).
/// Todas las consultas son parametrizadas: nunca se concatena texto del usuario en el SQL.
/// </summary>
public class MantenimientoRepositorio : IMantenimientoRepositorio
{
    private readonly IFabricaConexion _fabrica;

    // Consulta base con JOIN: trae también la placa y el nombre del tipo para el listado.
    private const string SqlSeleccion = @"
        SELECT m.Id, m.IdVehiculo, m.IdTipoMantenimiento, m.Fecha, m.Hora,
               m.Kilometraje, m.Estado, m.Observaciones, v.Placa, t.Nombre
        FROM dbo.Mantenimientos m
        INNER JOIN dbo.Vehiculos v ON v.Id = m.IdVehiculo
        INNER JOIN dbo.TiposMantenimiento t ON t.Id = m.IdTipoMantenimiento";

    public MantenimientoRepositorio(IFabricaConexion fabrica)
    {
        _fabrica = fabrica;
    }

    public List<Mantenimiento> Listar()
    {
        var lista = new List<Mantenimiento>();
        const string sql = SqlSeleccion + " ORDER BY m.Fecha DESC, m.Hora DESC";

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

    public Mantenimiento? ObtenerPorId(int id)
    {
        const string sql = SqlSeleccion + " WHERE m.Id = @Id";

        using var conexion = _fabrica.Crear();
        using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.Add("@Id", SqlDbType.Int).Value = id;
        conexion.Open();

        using var lector = comando.ExecuteReader();
        return lector.Read() ? Mapear(lector) : null;
    }

    public int Insertar(Mantenimiento mantenimiento)
    {
        // OUTPUT INSERTED.Id devuelve el Id que SQL Server acaba de generar.
        const string sql = @"
            INSERT INTO dbo.Mantenimientos
                (IdVehiculo, IdTipoMantenimiento, Fecha, Hora, Kilometraje, Estado, Observaciones)
            OUTPUT INSERTED.Id
            VALUES
                (@IdVehiculo, @IdTipo, @Fecha, @Hora, @Kilometraje, @Estado, @Observaciones)";

        using var conexion = _fabrica.Crear();
        using var comando = new SqlCommand(sql, conexion);
        AgregarParametros(comando, mantenimiento);
        conexion.Open();

        return (int)comando.ExecuteScalar()!;
    }

    public bool Actualizar(Mantenimiento mantenimiento)
    {
        const string sql = @"
            UPDATE dbo.Mantenimientos
            SET IdVehiculo = @IdVehiculo,
                IdTipoMantenimiento = @IdTipo,
                Fecha = @Fecha,
                Hora = @Hora,
                Kilometraje = @Kilometraje,
                Estado = @Estado,
                Observaciones = @Observaciones
            WHERE Id = @Id";

        using var conexion = _fabrica.Crear();
        using var comando = new SqlCommand(sql, conexion);
        AgregarParametros(comando, mantenimiento);
        comando.Parameters.Add("@Id", SqlDbType.Int).Value = mantenimiento.Id;
        conexion.Open();

        // ExecuteNonQuery devuelve cuántas filas se modificaron: 0 significa que el Id no existe.
        return comando.ExecuteNonQuery() > 0;
    }

    public bool CambiarEstado(int id, string estado)
    {
        const string sql = "UPDATE dbo.Mantenimientos SET Estado = @Estado WHERE Id = @Id";

        using var conexion = _fabrica.Crear();
        using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.Add("@Estado", SqlDbType.NVarChar, 20).Value = estado;
        comando.Parameters.Add("@Id", SqlDbType.Int).Value = id;
        conexion.Open();

        return comando.ExecuteNonQuery() > 0;
    }

    public bool Eliminar(int id)
    {
        const string sql = "DELETE FROM dbo.Mantenimientos WHERE Id = @Id";

        using var conexion = _fabrica.Crear();
        using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.Add("@Id", SqlDbType.Int).Value = id;
        conexion.Open();

        return comando.ExecuteNonQuery() > 0;
    }

    /// <summary>Agrega al comando los parámetros comunes de INSERT y UPDATE.</summary>
    private static void AgregarParametros(SqlCommand comando, Mantenimiento m)
    {
        comando.Parameters.Add("@IdVehiculo", SqlDbType.Int).Value = m.IdVehiculo;
        comando.Parameters.Add("@IdTipo", SqlDbType.Int).Value = m.IdTipoMantenimiento;
        comando.Parameters.Add("@Fecha", SqlDbType.Date).Value = m.Fecha.Date;
        comando.Parameters.Add("@Hora", SqlDbType.Time).Value = m.Hora;
        comando.Parameters.Add("@Kilometraje", SqlDbType.Int).Value = m.Kilometraje;
        comando.Parameters.Add("@Estado", SqlDbType.NVarChar, 20).Value = m.Estado;
        // Si no hay observaciones se guarda NULL en la base de datos.
        comando.Parameters.Add("@Observaciones", SqlDbType.NVarChar, 300).Value =
            (object?)m.Observaciones ?? DBNull.Value;
    }

    /// <summary>Convierte la fila actual (con JOIN) en un objeto Mantenimiento.</summary>
    private static Mantenimiento Mapear(SqlDataReader lector) => new()
    {
        Id = lector.GetInt32(0),
        IdVehiculo = lector.GetInt32(1),
        IdTipoMantenimiento = lector.GetInt32(2),
        Fecha = lector.GetDateTime(3),
        Hora = lector.GetFieldValue<TimeSpan>(4),
        Kilometraje = lector.GetInt32(5),
        Estado = lector.GetString(6),
        Observaciones = lector.IsDBNull(7) ? null : lector.GetString(7),
        Placa = lector.GetString(8),
        TipoNombre = lector.GetString(9)
    };
}