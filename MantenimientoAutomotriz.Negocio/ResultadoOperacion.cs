namespace MantenimientoAutomotriz.Negocio;

/// <summary>
/// Resultado de una operación de negocio (registrar, actualizar, eliminar...).
/// Los servicios lo devuelven para decirle al controlador si todo salió bien
/// o qué errores hubo, sin lanzar excepciones por errores de validación.
/// </summary>
public class ResultadoOperacion
{
    /// <summary>True si la operación se realizó sin errores.</summary>
    public bool Exito => Errores.Count == 0;

    /// <summary>Mensaje de éxito para mostrar al usuario (solo se llena cuando Exito es true).</summary>
    public string Mensaje { get; private set; } = string.Empty;

    /// <summary>Lista de errores de validación o de base de datos, en texto claro para el usuario.</summary>
    public List<string> Errores { get; } = new();

    /// <summary>Crea un resultado exitoso con un mensaje, por ejemplo "Mantenimiento registrado correctamente".</summary>
    public static ResultadoOperacion Correcto(string mensaje)
    {
        return new ResultadoOperacion { Mensaje = mensaje };
    }

    /// <summary>Crea un resultado fallido con un solo error.</summary>
    public static ResultadoOperacion Fallido(string error)
    {
        var resultado = new ResultadoOperacion();
        resultado.Errores.Add(error);
        return resultado;
    }

    /// <summary>Crea un resultado fallido con varios errores (por ejemplo, todas las validaciones que no se cumplieron).</summary>
    public static ResultadoOperacion Fallido(IEnumerable<string> errores)
    {
        var resultado = new ResultadoOperacion();
        resultado.Errores.AddRange(errores);
        return resultado;
    }
}
