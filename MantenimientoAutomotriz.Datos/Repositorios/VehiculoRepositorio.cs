using System.Data;
using MantenimientoAutomotriz.Datos.Models;
using Microsoft.Data.SqlClient;

namespace MantenimientoAutomotriz.Datos.Repositorios;

/// <summary>Acceso a la tabla Vehiculos con ADO.NET (consultas parametrizadas).</summary>
public class VehiculoRepositorio : IVehiculoRepositorio
{
    // Fábrica que nos entrega una conexión nueva a SQL Server (se recibe por inyección de dependencias).
    private readonly IFabricaConexion _fabrica;

    public VehiculoRepositorio(IFabricaConexion fabrica)
    {
        _fabrica = fabrica;
    }

    /// <summary>Devuelve todos los vehículos ordenados por placa (sirve para llenar el combobox).</summary>
    public List<Vehiculo> Listar()
    {
        var lista = new List<Vehiculo>();
        const string sql = "SELECT Id, Placa, Marca, Modelo, Anio, Kilometraje FROM dbo.Vehiculos ORDER BY Placa";

        // using var: la conexión, el comando y el lector se cierran solos al terminar el método.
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

    /// <summary>Busca un vehículo por su Id; devuelve null si no existe (se usa para validar la clave foránea).</summary>
    public Vehiculo? ObtenerPorId(int id)
    {
        const string sql = "SELECT Id, Placa, Marca, Modelo, Anio, Kilometraje FROM dbo.Vehiculos WHERE Id = @Id";

        using var conexion = _fabrica.Crear();
        using var comando = new SqlCommand(sql, conexion);
        // Parámetro tipado: evita inyección SQL.
        comando.Parameters.Add("@Id", SqlDbType.Int).Value = id;
        conexion.Open();

        using var lector = comando.ExecuteReader();
        return lector.Read() ? Mapear(lector) : null;
    }

    /// <summary>Convierte la fila actual del lector en un objeto Vehiculo (el orden de columnas es el del SELECT).</summary>
    private static Vehiculo Mapear(SqlDataReader lector) => new()
    {
        Id = lector.GetInt32(0),
        Placa = lector.GetString(1),
        Marca = lector.GetString(2),
        Modelo = lector.GetString(3),
        Anio = lector.GetInt32(4),
        Kilometraje = lector.GetInt32(5)
    };
}