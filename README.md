# AD02 - CRUD de Mantenimientos de Vehículos

Actividad AD02 de **Programación Web 1** (ITS Cordillera, paralelo 3AN).
Aplicación web **ASP.NET Core MVC** (C#) para gestionar mantenimientos de vehículos, con arquitectura de **tres capas** y acceso a **SQL Server mediante ADO.NET** (`Microsoft.Data.SqlClient`), sin Entity Framework.

**Autor:** Bolívar Flores

## Arquitectura

| Capa | Proyecto | Responsabilidad |
|------|----------|-----------------|
| Presentación | `MantenimientoAutomotriz.Web` | Controllers, Views (.cshtml) y recursos en wwwroot |
| Negocio | `MantenimientoAutomotriz.Negocio` | Servicios con reglas de negocio y validaciones |
| Datos | `MantenimientoAutomotriz.Datos` | Modelos y repositorios ADO.NET con consultas parametrizadas |

Referencias entre proyectos: Web -> Negocio -> Datos. Los repositorios y servicios se registran por inyección de dependencias en `Program.cs`.

## Funcionalidades

- Registrar, listar, editar, eliminar y cambiar el estado de un mantenimiento.
- El listado muestra placa, tipo de mantenimiento, fecha, hora, kilometraje, estado y observaciones.
- Confirmación antes de eliminar (SweetAlert2).
- Los combos de **Vehículo** (muestra la placa, guarda `IdVehiculo`) y **Tipo de mantenimiento** (muestra el nombre, guarda `IdTipoMantenimiento`) se cargan desde la base de datos.
- El estado se elige con radio buttons: Pendiente, En revisión, En proceso, Finalizado, Cancelado.
- Al editar se recupera el registro por Id y se seleccionan los valores actuales de los combos. Si hay errores de validación, los catálogos se vuelven a cargar.

## Reglas de negocio (validadas en el servidor)

- Placa con formato `ABC-1234`.
- Kilometraje entre 0 y 999999.
- No se atiende los domingos.
- Horario de 08:00 a 17:00 (sábados hasta las 13:00).
- La fecha no puede ser anterior a hoy al crear (al editar sí se permite).
- Observaciones de máximo 300 caracteres.
- Se valida que el vehículo y el tipo de mantenimiento existan en la base de datos.

## Requisitos

- Windows con **Visual Studio** (o la CLI de .NET).
- **SDK .NET 11** (el proyecto apunta a `net11.0`).
- **SQL Server** local (Express o superior) y **SSMS**.

## Instalación y ejecución

1. Clonar el repositorio:

   ```
   git clone https://github.com/bolivarbar/WEB-3AN-AD02-Mantenimiento-FloresBolivar.git
   ```

2. Crear la base de datos: abrir `SQL/crear-base-de-datos.sql` en SSMS y ejecutarlo completo. El script crea la base `MantenimientoAutomotrizDB`, las tablas `Vehiculos`, `TiposMantenimiento` y `Mantenimientos` con sus claves y restricciones, y carga datos iniciales (6 vehículos y 6 tipos de mantenimiento).

3. Revisar la cadena de conexión en `MantenimientoAutomotriz.Web/appsettings.json`. Por defecto usa SQL Server local con autenticación de Windows:

   ```
   "ConnectionStrings": {
     "ConexionPrincipal": "Server=localhost;Database=MantenimientoAutomotrizDB;Trusted_Connection=True;TrustServerCertificate=True"
   }
   ```

   Si tu instancia tiene otro nombre (por ejemplo `localhost\SQLEXPRESS`), cambia el valor de `Server`. El proyecto no incluye contraseñas ni credenciales personales.

4. Ejecutar la aplicación desde la carpeta de la solución:

   ```
   dotnet run --project MantenimientoAutomotriz.Web
   ```

5. Abrir en el navegador: http://localhost:5129

## Pruebas realizadas

| N.º | Prueba | Resultado |
|-----|--------|-----------|
| 1 | Insertar un tipo en SQL y recargar el formulario | El combo mostró el nuevo tipo; luego se revirtió el dato de prueba |
| 2 | Registrar un mantenimiento válido | Se guardó y apareció en el listado |
| 3 | Datos inválidos y vehículo con Id inexistente | No guardó y mostró los mensajes de error del servidor |
| 4 | Editar un mantenimiento | Cargó datos y combos, y los cambios persistieron |
| 5 | Eliminar con confirmación | El registro desapareció del listado y de la BD |
| 6 | Reiniciar la aplicación | Los registros siguieron disponibles |

## Tecnologías

ASP.NET Core MVC, C#, ADO.NET (Microsoft.Data.SqlClient), SQL Server, Bootstrap 5.3.3, SweetAlert2.