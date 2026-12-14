# Sistema de Reservaciones y Gestión Hotelera

Proyecto de Programación III desarrollado en C# (.NET 10) con Arquitectura Limpia, SQL Server, Entity Framework Core, ASP.NET Core Web API (con SignalR) y Windows Forms. Todas las tarifas y montos están configurados en colones costarricenses (₡) con IVA del 13% (configurable en `appsettings.json`).

## Proyectos de la solución

- `Database/`: scripts SQL para crear la base de datos `hotel_db`, tablas, datos iniciales, restricciones/índices y migración de precios a colones.
- `Hotel.Utilitario`: utilidades compartidas (`Result<T>`, hash PBKDF2 de contraseñas).
- `Hotel.Dominio`: entidades de base de datos, DTOs (`ET*` y DTOs de operaciones), enumeraciones, interfaces de acceso a datos y lógica de negocio, y reglas puras (`CalculadoraTarifas`, `RangoFechas`). Sin dependencias externas.
- `Hotel.AccesoDatos`: `HotelContext` (EF Core), `RepositorioAD` genérico con consultas `IQueryable` y `UnidadTrabajoEF` con manejo de transacciones y control de concurrencia (`RowVersion`).
- `Hotel.LogicaNegocio`: servicios de negocio, validaciones, manejo de traslapes, check-in/check-out, restaurante, reportes y autenticación.
- `Hotel.Api`: API REST con autenticación JWT Bearer, Swagger y `HotelHub` (SignalR) para actualizar pantallas en tiempo real.
- `Hotel.WindowsForms`: aplicación de escritorio que consume únicamente la API vía `HttpClient` y SignalR, sin referencias a base de datos ni a las capas internas.
- `Hotel.Tests`: pruebas unitarias, de integración y de interfaz WinForms con xUnit.
- `Documentacion/`: diagrama entidad-relación, diagrama de arquitectura, decisiones de diseño (`IEnumerable` vs `IQueryable`), manual de usuario, manual técnico, diagramas de flujo, guía de demostración, diagramas de flujos de comunicación en PowerPoint (`Diagrama_Flujos_Comunicacion_Sistema.pptx`) y presentación para exposición en clase (`Presentacion_Hotel_Costa_Dorada.pptx`).

## Cómo ejecutar el proyecto

1. **Crear la base de datos en SQL Server (`localhost\SQLEXPRESS`)** ejecutando en orden los scripts de `Database/`:
   - `01_crear_base_datos_local.sql`
   - `02_hotel_db_tablas_y_datos.sql`
   - `03_migracion_integridad_y_indices.sql`
   - `04_migracion_precios_colones.sql` (solo si ya existía una versión previa con montos anteriores)
   - `05_menu_playa_conchal.sql` (menú ampliado de 30 platillos inspirado en Playa Conchal con fotos locales)
2. **Revisar la cadena de conexión** en `Hotel.Api/appsettings.Development.json`.
3. **Levantar la API** en modo desarrollo:
   ```powershell
   $env:ASPNETCORE_ENVIRONMENT = "Development"
   dotnet run --project Hotel.Api\Hotel.Api.csproj --urls http://localhost:5295
   ```
4. **Ejecutar el cliente Windows Forms** desde Visual Studio o por consola:
   ```powershell
   dotnet run --project Hotel.WindowsForms\Hotel.WindowsForms.csproj
   ```

## Usuarios iniciales en `hotel_db`

| Rol | Usuario | Contraseña |
|---|---|---|
| Administrador | `admin` | `admin123` |
| Recepcionista | `recepcion` | `recep123` |
| Cliente | `cliente` | `cliente123` |
