# Manual Técnico - Sistema de Reservaciones y Gestión Hotelera

Este documento reúne los requisitos técnicos, configuración de base de datos, estructura de servicios, endpoints de la API y procedimiento de pruebas para compilar, desplegar y mantener la solución.

---

## 1. Requisitos del entorno

- **Sistema operativo:** Windows 10 / Windows 11 (requerido para `Hotel.WindowsForms` en `net10.0-windows`).
- **SDK:** .NET 10 SDK (`dotnet --version` >= 10.0).
- **Motor de base de datos:** SQL Server Express (`localhost\SQLEXPRESS`) o SQL Server / Azure SQL compatible.
- **IDE recomendado:** Visual Studio 2022/2026 con carga de trabajo de escritorio .NET y ASP.NET.

### Paquetes NuGet principales

| Proyecto | Dependencias |
|---|---|
| `Hotel.Dominio` | Ninguna (0 paquetes externos). |
| `Hotel.Utilitario` | Ninguna (0 paquetes externos). |
| `Hotel.AccesoDatos` | `Microsoft.EntityFrameworkCore.SqlServer` 10.0.5 |
| `Hotel.LogicaNegocio` | `AutoMapper` 14.0.0 |
| `Hotel.Api` | `Microsoft.AspNetCore.Authentication.JwtBearer` 10.0.5, `Swashbuckle.AspNetCore` 10.1.0 |
| `Hotel.WindowsForms` | `ClosedXML` 0.105.0, `QuestPDF` 2025.12.3, `Microsoft.AspNetCore.SignalR.Client` 10.0.15, `Microsoft.Extensions.Configuration.Json` 10.0.15 |
| `Hotel.Tests` | `xunit` 2.9.3, `Microsoft.AspNetCore.Mvc.Testing` 10.0.15, `Microsoft.EntityFrameworkCore.Sqlite` 10.0.15 |

---

## 2. Instalación y configuración de SQL Server (`hotel_db`)

Los scripts se encuentran en la carpeta `Database/` y deben ejecutarse en este orden (con codificación UTF-8 `-f 65001` si usa `sqlcmd`):

1. `Database/01_crear_base_datos_local.sql`: crea la base de datos `hotel_db` si no existe.
2. `Database/02_hotel_db_tablas_y_datos.sql`: crea las 10 tablas, llaves primarias, llaves foráneas, restricciones `CHECK`, índices y datos iniciales en colones (₡).
3. `Database/03_migracion_integridad_y_indices.sql`: script idempotente que asegura todas las restricciones `CHECK`, índice único filtrado sobre `Pagos.NumeroComprobante` e índices de consulta.
4. `Database/04_migracion_precios_colones.sql`: script idempotente para migrar bases de datos previas a tarifas y registros en colones costarricenses.

Ejemplo por consola:

```powershell
sqlcmd -S localhost\SQLEXPRESS -U sa -P 123 -f 65001 -i Database\01_crear_base_datos_local.sql
sqlcmd -S localhost\SQLEXPRESS -U sa -P 123 -d hotel_db -f 65001 -i Database\02_hotel_db_tablas_y_datos.sql
sqlcmd -S localhost\SQLEXPRESS -U sa -P 123 -d hotel_db -f 65001 -i Database\03_migracion_integridad_y_indices.sql
```

---

## 3. Configuración externa (`appsettings`)

### API (`Hotel.Api/appsettings.Development.json` y `appsettings.json`)
- `ConnectionStrings:HotelConnection`: cadena de conexión a SQL Server. Nunca se guarda dentro del código C#.
- `JwtSettings`: `Key` (mínimo 32 bytes; en `Production` la API bloquea claves de plantilla), `Issuer`, `Audience` y `ExpirationMinutes` (480 min).
- `HotelSettings`:
  - `TimeZoneId`: `"Central America Standard Time"` (UTC-6, Costa Rica).
  - `PorcentajeIva`: `0.13` (13% por defecto; rango válido `0.00` a `0.30`).
  - `HoraAperturaRestaurante` / `HoraCierreRestaurante`: `06:00:00` a `23:00:00`.
  - `MinutosLimiteModificacionPedido`: `15`.
- Cultura de ejecución: tanto `Hotel.Api/Program.cs` como `Hotel.WindowsForms/Program.cs` establecen `es-CR` con símbolo `₡` (`₡#,##0.00`).

### Cliente WinForms (`Hotel.WindowsForms/appsettings.json`)
- `ApiSettings:BaseUrl`: URL base de la API (por defecto `http://localhost:5295`). También puede modificarse desde `FrmLogin` antes de iniciar sesión.

---

## 4. Catálogo de Endpoints REST y Hub SignalR

Todos los endpoints (excepto `GET /api/health`, `POST /api/auth/login` y `POST /api/auth/registro`) requieren cabecera `Authorization: Bearer <token>`.

| Módulo | Rutas principales | Roles permitidos |
|---|---|---|
| Salud | `GET /api/health` | Público |
| Autenticación | `POST /api/auth/login`, `POST /api/auth/registro` | Público |
| Usuarios | `GET/POST /api/auth/usuarios`, `PATCH /api/auth/usuarios/{id}/estado`, `DELETE /api/auth/usuarios/{id}` | `Administrador` |
| Tipos Habitación | `GET /api/tiposhabitacion`, `POST/PUT/DELETE /api/tiposhabitacion/{id}` | Lectura: autenticados; Escritura: `Administrador` |
| Habitaciones | `GET /api/habitaciones` (filtros + orden SQL), `GET /api/habitaciones/disponibles`, `POST/PUT/DELETE`, `PATCH /{id}/estado` | Lectura: autenticados; Estado: `Staff`; CRUD: `Administrador` |
| Clientes | `GET/POST/PUT /api/clientes`, `GET /api/clientes/{id}/historial` | `Staff` (el `Cliente` solo accede a su propio registro) |
| Reservaciones | `GET /api/reservaciones`, `POST /cotizar`, `POST /`, `PUT /{id}`, `POST /{id}/confirmar`, `POST /{id}/cancelar`, `POST /checkin`, `POST /checkout`, `GET /{id}/estado-cuenta`, `GET /matriz-ocupacion` | `Staff`; `Cliente` limitado estrictamente a su `ClienteId` |
| Pagos | `GET /api/pagos/reservacion/{id}`, `GET /api/pagos/{id}/comprobante`, `POST /api/pagos` | `Staff`; `Cliente` solo sus reservas y sin método `Efectivo` |
| Restaurante | `GET/POST/PUT/DELETE /api/restaurante/categorias`, `GET/POST/PUT/DELETE /api/restaurante/platillos`, `GET/POST/PUT /api/restaurante/pedidos`, `PATCH /pedidos/{id}/estado`, `POST /pedidos/{id}/cancelar` | Catálogo lectura: autenticados; Catálogo CRUD: `Administrador`; Pedidos: `Staff` o `Cliente` dueño de la reserva |
| Reportes | `GET /api/reportes/dashboard`, `/ocupacion-mensual/{anio}`, `/ocupacion-periodo`, `/ingresos`, `/platillos-top`, `/contexto-operativo` | Reportes globales: `Staff`; `/contexto-operativo`: todos los autenticados con aislamiento por rol |

### Tiempo real (`SignalR` en `/hubs/hotel`)
- Requiere JWT por query string `access_token` (estándar WebSocket de SignalR).
- Eventos emitidos por grupo (`staff`, `catalogo`, `cliente:{id}`): `DashboardActualizado`, `HabitacionesActualizadas`, `ReservacionesActualizadas`, `RestauranteActualizado` y `EventoOperativoRegistrado`.

---

## 5. Compilación, ejecución y pruebas automatizadas

### Compilar toda la solución
```powershell
dotnet build Hotel.sln -v minimal
```

### Ejecutar la API en desarrollo
```powershell
$env:ASPNETCORE_ENVIRONMENT = "Development"
dotnet run --project Hotel.Api\Hotel.Api.csproj --urls http://localhost:5295
```
Swagger queda disponible en `http://localhost:5295/swagger`.

### Ejecutar el cliente Windows Forms
```powershell
dotnet run --project Hotel.WindowsForms\Hotel.WindowsForms.csproj
```

### Ejecutar las pruebas automatizadas (`Hotel.Tests`)
```powershell
dotnet test Hotel.Tests
```
La suite incluye 210 pruebas automatizadas que cubren:
- Reglas de dominio (`CalculadoraTarifas`, `RangoFechas`, `SeguridadHelper` PBKDF2).
- Consultas EF Core, transacciones, rollbacks, concurrencia (`RowVersion`) y protección anti-huérfanos sobre SQLite relacional.
- Seguridad HTTP/JWT, aislamiento entre clientes y revocación inmediata vía `WebApplicationFactory`.
- Cliente HTTP, SignalR concurrente, exportación Excel/PDF (`ClosedXML` + `QuestPDF`), barreras de seguridad del chatbot por roles y pruebas STA de redimensionado y layout en WinForms.

---

## 6. Resolución de problemas comunes

- **La API no arranca y menciona `JwtSettings:Key`:** asegúrese de ejecutar con `ASPNETCORE_ENVIRONMENT=Development` en local, o configure una clave propia mediante variable de entorno `JwtSettings__Key` en producción.
- **Error de conexión a SQL Server:** verifique que el servicio `SQL Server (SQLEXPRESS)` esté iniciado y que `HotelConnection` en `Hotel.Api/appsettings.Development.json` coincida con su instancia y credenciales.
- **Acentos o símbolo `₡` incorrectos al correr scripts SQL:** agregue `-f 65001` en `sqlcmd` o abra los `.sql` en SQL Server Management Studio en UTF-8.
