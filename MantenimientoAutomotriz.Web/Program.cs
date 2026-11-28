using MantenimientoAutomotriz.Datos.Repositorios;
using MantenimientoAutomotriz.Negocio;

var builder = WebApplication.CreateBuilder(args);

// Agrega soporte para controladores y vistas (MVC).
builder.Services.AddControllersWithViews();

// ---------------------------------------------------------------
// Inyección de dependencias
// ---------------------------------------------------------------

// 1) Se lee la cadena de conexión desde appsettings.json (sección ConnectionStrings).
//    Si no existe, se lanza un error claro en lugar de fallar más adelante.
string cadenaConexion = builder.Configuration.GetConnectionString("ConexionPrincipal")
    ?? throw new InvalidOperationException("Falta la cadena de conexión 'ConexionPrincipal' en appsettings.json.");

// 2) La fábrica de conexiones es única para toda la aplicación (Singleton):
//    solo guarda la cadena y entrega una conexión nueva cada vez que se le pide.
builder.Services.AddSingleton<IFabricaConexion>(new FabricaConexion(cadenaConexion));

// 3) Repositorios (capa de Datos): una instancia nueva por cada petición web (Scoped).
builder.Services.AddScoped<IVehiculoRepositorio, VehiculoRepositorio>();
builder.Services.AddScoped<ITipoMantenimientoRepositorio, TipoMantenimientoRepositorio>();
builder.Services.AddScoped<IMantenimientoRepositorio, MantenimientoRepositorio>();

// 4) Servicio (capa de Negocio): el controlador pedirá IMantenimientoServicio y recibirá esta clase.
builder.Services.AddScoped<IMantenimientoServicio, MantenimientoServicio>();

var app = builder.Build();

// Configura el pipeline de peticiones HTTP.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // El valor HSTS por defecto es de 30 días.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();