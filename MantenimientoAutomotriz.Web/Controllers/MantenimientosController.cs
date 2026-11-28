using MantenimientoAutomotriz.Datos.Models;
using MantenimientoAutomotriz.Negocio;
using MantenimientoAutomotriz.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace MantenimientoAutomotriz.Web.Controllers;

/// <summary>
/// Capa de Presentación: recibe las peticiones del navegador y llama al servicio de Negocio.
/// El controlador no valida reglas ni toca la base de datos: solo coordina.
/// </summary>
public class MantenimientosController : Controller
{
    private readonly IMantenimientoServicio _servicio;

    // El servicio llega por inyección de dependencias (registrado en Program.cs).
    public MantenimientosController(IMantenimientoServicio servicio)
    {
        _servicio = servicio;
    }

    // ------------------------- Listado -------------------------

    /// <summary>GET /Mantenimientos: muestra la tabla con todos los mantenimientos.</summary>
    public IActionResult Index()
    {
        // Estados para el menú de "cambiar estado" de cada fila (vienen del servicio, no están fijos en el HTML).
        ViewBag.Estados = _servicio.ListarEstados();
        return View(_servicio.Listar());
    }

    // ------------------------- Crear -------------------------

    /// <summary>GET /Mantenimientos/Crear: muestra el formulario vacío con los combos cargados desde la BD.</summary>
    [HttpGet]
    public IActionResult Crear()
    {
        var vm = new MantenimientoFormularioViewModel { Fecha = DateTime.Today };
        CargarListas(vm);
        return View("Formulario", vm);
    }

    /// <summary>POST /Mantenimientos/Crear: valida y registra el mantenimiento.</summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Crear(MantenimientoFormularioViewModel vm)
    {
        // Errores de formato del navegador (por ejemplo, texto en vez de número).
        if (!ModelState.IsValid)
        {
            CargarListas(vm);
            return View("Formulario", vm);
        }

        var resultado = _servicio.Registrar(ConvertirAModelo(vm));

        if (resultado.Exito)
        {
            TempData["Exito"] = resultado.Mensaje;
            return RedirectToAction(nameof(Index));
        }

        // Si hay errores de negocio, se muestran y se vuelve a cargar el formulario con los combos repoblados.
        AgregarErrores(resultado);
        CargarListas(vm);
        return View("Formulario", vm);
    }

    // ------------------------- Editar -------------------------

    /// <summary>GET /Mantenimientos/Editar/5: recupera el registro por Id y selecciona los valores actuales en los combos.</summary>
    [HttpGet]
    public IActionResult Editar(int id)
    {
        var mantenimiento = _servicio.ObtenerPorId(id);
        if (mantenimiento == null)
        {
            TempData["Error"] = "El mantenimiento solicitado no existe.";
            return RedirectToAction(nameof(Index));
        }

        var vm = new MantenimientoFormularioViewModel
        {
            Id = mantenimiento.Id,
            IdVehiculo = mantenimiento.IdVehiculo,
            IdTipoMantenimiento = mantenimiento.IdTipoMantenimiento,
            Fecha = mantenimiento.Fecha,
            Hora = mantenimiento.Hora,
            Kilometraje = mantenimiento.Kilometraje,
            Estado = mantenimiento.Estado,
            Observaciones = mantenimiento.Observaciones
        };

        CargarListas(vm);
        return View("Formulario", vm);
    }

    /// <summary>POST /Mantenimientos/Editar/5: valida y guarda los cambios.</summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Editar(int id, MantenimientoFormularioViewModel vm)
    {
        // Se usa el Id de la ruta para evitar que lo cambien desde el formulario.
        vm.Id = id;

        if (!ModelState.IsValid)
        {
            CargarListas(vm);
            return View("Formulario", vm);
        }

        var resultado = _servicio.Actualizar(ConvertirAModelo(vm));

        if (resultado.Exito)
        {
            TempData["Exito"] = resultado.Mensaje;
            return RedirectToAction(nameof(Index));
        }

        AgregarErrores(resultado);
        CargarListas(vm);
        return View("Formulario", vm);
    }

    // ------------------------- Cambiar estado -------------------------

    /// <summary>POST /Mantenimientos/CambiarEstado: cambia solo el estado desde el listado.</summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult CambiarEstado(int id, string estado)
    {
        var resultado = _servicio.CambiarEstado(id, estado);
        GuardarMensaje(resultado);
        return RedirectToAction(nameof(Index));
    }

    // ------------------------- Eliminar -------------------------

    /// <summary>POST /Mantenimientos/Eliminar: elimina (la confirmación se pide antes, en el navegador).</summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Eliminar(int id)
    {
        var resultado = _servicio.Eliminar(id);
        GuardarMensaje(resultado);
        return RedirectToAction(nameof(Index));
    }

    // ------------------------- Métodos de apoyo -------------------------

    /// <summary>Carga los combobox desde la base de datos y deja seleccionado el valor actual.</summary>
    private void CargarListas(MantenimientoFormularioViewModel vm)
    {
        // SelectList(origen, campo que se guarda, campo que se muestra, valor seleccionado)
        vm.Vehiculos = new SelectList(_servicio.ListarVehiculos(), "Id", "Placa", vm.IdVehiculo);
        vm.Tipos = new SelectList(_servicio.ListarTipos(), "Id", "Nombre", vm.IdTipoMantenimiento);
        vm.Estados = _servicio.ListarEstados();
    }

    /// <summary>Convierte los datos del formulario en el modelo que entiende el servicio.</summary>
    private static Mantenimiento ConvertirAModelo(MantenimientoFormularioViewModel vm)
    {
        return new Mantenimiento
        {
            Id = vm.Id,
            // 0 significa "no seleccionó nada": el servicio lo rechaza con un mensaje claro.
            IdVehiculo = vm.IdVehiculo ?? 0,
            IdTipoMantenimiento = vm.IdTipoMantenimiento ?? 0,
            Fecha = vm.Fecha ?? default,
            Hora = vm.Hora ?? TimeSpan.Zero,
            // -1 significa "campo vacío": el servicio lo rechaza porque el kilometraje no puede ser negativo.
            Kilometraje = vm.Kilometraje ?? -1,
            Estado = vm.Estado,
            Observaciones = string.IsNullOrWhiteSpace(vm.Observaciones) ? null : vm.Observaciones.Trim()
        };
    }

    /// <summary>Pasa los errores del servicio al formulario para mostrarlos en pantalla.</summary>
    private void AgregarErrores(ResultadoOperacion resultado)
    {
        foreach (var error in resultado.Errores)
        {
            ModelState.AddModelError(string.Empty, error);
        }
    }

    /// <summary>Guarda el mensaje de éxito o error en TempData para mostrarlo tras la redirección.</summary>
    private void GuardarMensaje(ResultadoOperacion resultado)
    {
        if (resultado.Exito)
        {
            TempData["Exito"] = resultado.Mensaje;
        }
        else
        {
            TempData["Error"] = string.Join(" ", resultado.Errores);
        }
    }
}