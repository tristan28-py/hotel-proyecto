# Diseño de Blindaje de Backend y Base de Datos — HotelProyecto

**Fecha:** 2026-11-25  
**Fase:** 1 de 3 — Backend, Base de Datos, Seguridad API, Pruebas y Base SignalR  
**Referencia académica:** `Segundo Proyecto Programacion III.pdf` (Clean Architecture 5 capas, .NET 10, EF Core, SQL Server, ASP.NET Core Web API + SignalR, Windows Forms MVC)

---

## 1. Intención y Por Qué

El repositorio ya cuenta con una solución funcional que compila con 0 errores (`Hotel.sln`) y una base de datos creada (`hotel_db` en `localhost\SQLEXPRESS`). Sin embargo, la auditoría contra `Segundo Proyecto Programacion III.pdf` reveló brechas críticas de atomicidad transaccional, seguridad de API, validaciones de negocio defensivas, consultas `IQueryable`, reportes y restricciones SQL.

El objetivo de esta fase es construir un **backend y esquema de base de datos a prueba de errores humanos, movimientos destructivos y pruebas exigentes de defensa**, anticipando cualquier acción que pueda corromper datos, dejar huérfanos, romper estados o permitir fugas entre clientes — manteniéndose 100% alineado con la rúbrica del curso y dejando lista una base estructurada de eventos/contexto para integrar un chatbot de soporte en WinForms en la fase final.

---

## 2. Metas, No-Metas y Anti-Metas

### Metas
1. **Arquitectura Limpia estricta:** `Hotel.Dominio` con **cero dependencias NuGet externas** (`AutoMapperProfile` movido a `Hotel.LogicaNegocio`), y `HealthController` desacoplado de `HotelContext`.
2. **Atomicidad y concurrencia reales:** verificar el `Result<T>` de todas las lecturas/escrituras dentro de transacciones explícitas y controles de unicidad/colisión (`RollbackAsync` inmediato ante error o conflicto `RowVersion` HTTP 409).
3. **Blindaje defensivo anticipando movimientos destructivos:** proteger integridad referencial, máquinas de estado, cálculos financieros, fechas/horarios y límites de entrada en los 8 módulos (`TipoHabitacion`, `Habitacion`, `Cliente`, `Reservacion`, `CheckIn/CheckOut`, `Pago`, `Restaurante`, `Auth/Usuarios`).
4. **Cobertura completa de la rúbrica en backend:**
   - Las 7 consultas LINQ 100% ejecutadas en SQL Server vía `IQueryable` (eliminando materializaciones `.ToListAsync()` antes de `.Sum()` o `.FirstOrDefault()`).
   - Soporte backend completo para los 5 reportes del PDF (incluyendo nuevo reporte de Ocupación por Período, fix off-by-one en búsqueda de reservaciones y filtros faltantes en restaurante y habitaciones).
   - Generación de comprobante detallado de pago (`Recibo`/`Factura`) con desglose de servicios.
5. **Seguridad real en API:** autenticación JWT Bearer, `[Authorize]` con control por rol (`Administrador`, `Recepcionista`, `Cliente`), aislamiento estricto por propiedad (`cliente_id`) para rol `Cliente`, y hash PBKDF2-SHA256 con migración transparente de los usuarios semilla existentes.
6. **Refuerzo en SQL Server:** restricciones `CHECK`, `UNIQUE` filtrado e índices no agrupados añadidos de forma idempotente en `Database/` y aplicados sobre `hotel_db` local, corrigiendo inconsistencias de los datos semilla.
7. **Base lista para el futuro chatbot de soporte:** payloads estructurados en eventos SignalR (`HotelHub`), buffer thread-safe de actividad operativa reciente y endpoint `GET /api/reportes/contexto-operativo` filtrado por rol.
8. **Puente mínimo de compatibilidad en WinForms:** actualizar `HotelApiClient`, `HotelRealtimeService` y el flujo de login/logout en `Hotel.WindowsForms` para enviar JWT Bearer, y corregir el crash por mutación de `HttpClient.BaseAddress` y el bug de deserialización en `Result<T>`.
9. **Pruebas automatizadas (`Hotel.Tests`):** suite xUnit cubriendo reglas de dominio, casos borde defensivos en `LogicaNegocio` y autorización/ownership de la API.

### No-Metas (diferidas a fases posteriores)
- Rediseño o ampliación de formularios WinForms (`MonthCalendar`, nuevas pestañas de reportes, filtros visuales en `FrmHabitaciones`/`FrmRestauranteHuespedes`, etc.) → Fase 2 (Frontend WinForms).
- Interfaz del chatbot de soporte en WinForms → Fase final.
- Renombrado masivo de entidades del scaffolding (`Habitacione`, `Reservacione`, `TiposHabitacion`, `CategoriasPlatillo`, `PedidosRestaurante`) → descartado al elegir Enfoque 1.
- Elaboración de los 5 documentos entregables (DER, diagrama arquitectura, decisiones de diseño, manual de usuario, manual técnico) → Fase de Documentación.
- Reservas multi-habitación en una sola reservación (el diccionario de datos del PDF p. 8 define `Reservaciones.HabitacionId` como FK única).

### Anti-Metas (condiciones de fallo aunque compile)
- Romper los flujos existentes de `Hotel.WindowsForms` por renombrar propiedades JSON existentes o eliminar rutas actuales.
- Permitir eliminación/desactivación silenciosa que deje registros huérfanos o migre hijos automáticamente a otro padre.
- Hacer `Commit` parcial dentro de una transacción cuando falla `ModificarAsync` o ocurre `DbUpdateConcurrencyException`.
- Exponer mensajes internos de `SqlException` (nombres de constraints, tablas o stack traces) al cliente API.
- Deserializar un HTTP 400 `ValidationProblemDetails` como `Result<T>.Success == true`.
- Permitir que un usuario `Cliente` consulte, modifique, pague o cargue pedidos de restaurante a la reservación de otro huésped.
- Sobrescribir o revertir los 33 archivos con cambios locales sin commit del usuario.

---

## 3. Restricciones Técnicas y de Arquitectura

- **Stack:** `.NET 10` (`net10.0` / `net10.0-windows`), `Entity Framework Core 10.0.15`, `SQL Server Express` (`localhost\SQLEXPRESS`, BD `hotel_db`), `ASP.NET Core Web API`, `SignalR`, `xUnit`.
- **Dirección de dependencias (Clean Architecture):**
  - `Hotel.Utilitario`: 0 referencias de proyecto, 0 paquetes NuGet externos.
  - `Hotel.Dominio`: solo referencia `Hotel.Utilitario`, **0 paquetes NuGet externos**.
  - `Hotel.LogicaNegocio`: solo referencia `Hotel.Dominio` + paquete `AutoMapper`. Cero referencias a EF Core o `Hotel.AccesoDatos`.
  - `Hotel.AccesoDatos`: solo referencia `Hotel.Dominio` + paquetes EF Core SQL Server.
  - `Hotel.Api`: Composition Root; referencia `Hotel.Dominio`, `Hotel.LogicaNegocio`, `Hotel.AccesoDatos` + `Microsoft.AspNetCore.Authentication.JwtBearer` y `Swashbuckle.AspNetCore`.
  - `Hotel.WindowsForms`: solo referencia `Hotel.Utilitario` (cero acceso a BD o capas internas).
  - `Hotel.Tests`: proyecto xUnit separado (no forma parte de las 5 capas de producción).
- **Seguridad SQL:** 100% EF Core parametrizado (`IQueryable`), cero `FromSqlRaw`/`ExecuteSqlRaw`/`SqlConnection` en código C#; cadena de conexión únicamente en configuración externa (`appsettings*.json` / variables de entorno).
- **Compatibilidad de contratos JSON:** todos los campos nuevos en DTOs existentes serán estrictamente aditivos; todas las rutas HTTP existentes se mantienen activas (los nuevos endpoints o parámetros de query serán aditivos u opcionales).

---

## 4. Enfoques Considerados y Decisión Aprobada

| Enfoque | Resumen | Trade-off | Estado |
|---|---|---|---|
| **Enfoque 1: Blindaje defensivo completo + brechas del PDF** | Corrige atomicidad, casos borde destructivos, 5 reportes, `IQueryable` puro y suma los 4 extras aprobados (SQL constraints + Dominio puro, JWT+PBKDF2 con puente WinForms, eventos SignalR + contexto operativo, `Hotel.Tests` xUnit) manteniendo retrocompatibles los endpoints actuales. | Cubre el 100% de solidez exigida por la rúbrica sin romper el cliente WinForms actual ni causar churn masivo de entidades. | **Elegido** |
| **Enfoque 2: Blindaje mínimo solo en C#** | Corrige bugs y validaciones solo en `LogicaNegocio`/`Api`, sin tocar SQL, Dominio ni pruebas. | Más rápido, pero deja integridad sin respaldo en SQL Server y sin suite verificable de defensa. | Descartado |
| **Enfoque 3: Refactorización profunda con re-scaffolding** | Igual que Enfoque 1 más renombrado total de entidades (`Habitacione` → `Habitacion`, etc.). | Máxima prolijidad nominal, pero impacta decenas de archivos sin aportar valor funcional sobre la rúbrica y genera alto riesgo de regresión en los cambios locales existentes. | Descartado |

---

## 5. Diseño Detallado por Componente

### 5.1 Limpieza de Arquitectura y Utilidades Transversales

1. **`Hotel.Dominio` con cero NuGets externos:**
   - Mover `Hotel.Dominio/DTO/AutoMapperProfile.cs` → `Hotel.LogicaNegocio/Mappers/AutoMapperProfile.cs`.
   - Eliminar `<PackageReference Include="AutoMapper" />` de `Hotel.Dominio/Hotel.Dominio.csproj` y agregarlo en `Hotel.LogicaNegocio/Hotel.LogicaNegocio.csproj` (versión `16.3.0`).
   - Actualizar `Hotel.Api/Program.cs` para registrar `AutoMapperProfile` desde `Hotel.LogicaNegocio.Mappers`.

2. **`Result<T>` (`Hotel.Utilitario/Result.cs`):**
   - Cambiar el constructor sin parámetros a: `Success = false; Error = string.Empty; StatusCode = 500;` (evita falsos `Success = true` al deserializar payloads no envueltos en `Result<T>`). Los factories `Result<T>.Ok(...)` y `Result<T>.Fail(...)` mantienen su comportamiento exacto.

3. **`SeguridadHelper` (`Hotel.Utilitario/SeguridadHelper.cs`):**
   - Implementar `HashPassword(string password)` con `Rfc2898DeriveBytes.Pbkdf2` (SHA-256, `100_000` iteraciones, salt aleatorio de 16 bytes, clave de 32 bytes), formato: `PBKDF2$100000$<saltBase64>$<hashBase64>`.
   - Implementar `VerifyPassword(string password, string storedHash, out bool needsRehash)`:
     - Si `storedHash` inicia con `"PBKDF2$"`: parsea iteraciones/salt/hash y compara con `CryptographicOperations.FixedTimeEquals`; `needsRehash = false`.
     - Si es formato heredado (SHA-256 hex de 64 caracteres con salt `"HOTEL_SALT_2026"`): valida con `FixedTimeEquals` y retorna `needsRehash = true` para migración transparente al iniciar sesión.

4. **Reloj y Zona Horaria Consistente (`IRelojHotel`):**
   - Definir `IRelojHotel` en `Hotel.Dominio/InterfazLN/IRelojHotel.cs` (o `Hotel.Dominio/ReglasNegocio/IRelojHotel.cs`):
     - `DateTime UtcNow { get; }`
     - `DateTime LocalNow { get; }`
     - `DateOnly HoyHotel { get; }`
     - `(DateTime InicioUtc, DateTime FinExclusivoUtc) RangoLocalAUtc(DateOnly desde, DateOnly hasta);`
     - `DateOnly ConvertirUtcAFechaHotel(DateTime fechaUtc);`
     - `TimeOnly ConvertirUtcAHoraHotel(DateTime fechaUtc);`
   - Implementación `RelojHotel` en `Hotel.LogicaNegocio/Servicios/RelojHotel.cs`, configurable mediante `HotelSettings:TimeZoneId` (por defecto `"Central America Standard Time"`, con fallback seguro a `"America/Costa_Rica"` y luego `TimeZoneInfo.Local`).
   - Todas las marcas de tiempo de auditoría se persisten en UTC; todas las reglas de calendario ("hoy", check-in, horarios de restaurante, límites diarios de reportes) usan `IRelojHotel`.

5. **Configuración de Reglas del Hotel (`OpcionesHotel`):**
   - Clase POCO `OpcionesHotel` en `Hotel.Dominio/ReglasNegocio/OpcionesHotel.cs` enlazada a sección `HotelSettings` en `appsettings.json`:
     - `TimeZoneId` (default `"Central America Standard Time"`)
     - `PorcentajeIva` (default `0.16m`; validado en rango `0.00m..0.30m`, soporta `0.16m` o `0.21m` del PDF)
     - `HoraAperturaRestaurante` (default `06:00`)
     - `HoraCierreRestaurante` (default `23:00`)
     - `MinutosLimiteModificacionPedido` (default `15`)

6. **`IUnidadTrabajoEF`, `RepositorioAD` y `HealthController`:**
   - Agregar `Task<bool> PuedeConectarAsync();` a `IUnidadTrabajoEF` e implementarlo en `UnidadTrabajoEF` delegando a `_contexto.Database.CanConnectAsync()`.
   - Agregar `void AplicarRowVersionOriginal(TEntity entidad, byte[] rowVersion);` (o método dedicado en `IRepositorioAD<TEntity>`) implementado en `RepositorioAD<TEntity>` usando `_context.Entry(entidad).Property("RowVersion").OriginalValue = rowVersion;` para habilitar concurrencia optimista entre peticiones HTTP sin acoplar `Hotel.LogicaNegocio` a EF Core.
   - Actualizar `HealthController` para inyectar `IUnidadTrabajoEF` en lugar de `HotelContext`.
   - Corregir `UnidadTrabajoEF.DiscardChanges()` iterando `_contexto.ChangeTracker.Entries().ToList()`.
   - En `RepositorioAD<TEntity>`: traducir excepciones `DbUpdateException` / `SqlException` (códigos `2601`/`2627` → `409` "Ya existe un registro con los mismos datos únicos.", `547` → `409`/`400` "La operación viola una restricción de integridad de datos.", `1205` → `409` "Conflicto temporal de concurrencia, intente nuevamente.", resto → mensaje genérico seguro) sin filtrar detalles internos de SQL Server al cliente, registrando el error completo mediante `ILogger` (o manteniendo trazabilidad en logs del servidor).
   - Retirar referencia explícita innecesaria `System.Security.Cryptography.Pkcs` en `Hotel.AccesoDatos/Hotel.AccesoDatos.csproj` (si `dotnet list package --vulnerable` confirma 0 vulnerabilidades sin ella; si transitivamente se requiere para mantener 0 vulnerabilidades, conservarla documentadamente).

---

### 5.2 Reglas Defensivas y Casos Borde por Módulo (`Hotel.LogicaNegocio`)

**Regla transversal obligatoria en los 8 servicios:**
- **Fail-closed:** Todo chequeo previo (`ContarAsync`, `EjecutarConsultaAsync`, `ObtenerEntidadAsync`) verifica `if (!res.Success) return Fail(res.Error, res.StatusCode)` antes de evaluar su resultado. Nunca usar `if (res.Success && res.Data > 0)`.
- **Atomicidad estricta:** Dentro de cualquier transacción, **toda** llamada a `InsertarAsync`, `ModificarAsync`, `EliminarAsync` o consulta de validación verifica `!res.Success`; si falla, invoca `await _uow.RollbackAsync()` y retorna el fallo (incluyendo `409` por conflicto `RowVersion`).
- **Validación previa a persistencia:** Validar campos requeridos, longitudes máximas exactas del esquema SQL, rangos numéricos y formatos antes de tocar el repositorio.

#### 1. `TipoHabitacionLN`
- **Validaciones:** `Nombre` requerido (`<= 80`), `Descripcion` (`<= 300`), `CapacidadAdultos` (`1..20`), `CapacidadNinos` (`0..20`), `PrecioBasePorNoche` (`> 0` tras redondear a 2 decimales, `<= 100_000m`).
- **Movimiento anticipado — reducir capacidad:** Al modificar `CapacidadAdultos` o `CapacidadNinos`, consultar si existen reservaciones en `PendientePago`, `Confirmada` o `EnCurso` sobre habitaciones de ese tipo con `CantidadHuespedes > nuevaCapacidadTotal`. Si existen, bloquear con `409 Conflict` indicando cuántas reservaciones activas superarían la nueva capacidad.
- **Movimiento anticipado — eliminar tipo en uso:** Bloquear con `409 Conflict` si existe cualquier habitación (activa o inactiva) asociada al tipo (fail-closed).

#### 2. `HabitacionLN`
- **Validaciones:** `Numero` requerido (`<= 10`, único case-insensitive), `Piso` (`1..100`), `TipoHabitacionId` existente, `AmenidadesAdicionales` (`<= 250`), `EstadoOperativo` dentro de `EstadoHabitacion.Todos`.
- **Movimiento anticipado — alta con estado inconsistente:** En `InsertarAsync`, prohibir crear una habitación directamente en `Ocupada` o `Reservada` (`400`); devolver `201 Created` (no `200`).
- **Movimiento anticipado — cambiar `TipoHabitacionId`:** En `ModificarAsync`, si cambia el tipo, verificar que ninguna reserva activa (`PendientePago`, `Confirmada`, `EnCurso`) exceda la capacidad del nuevo tipo (`409`).
- **Movimiento anticipado — cambio manual de estado (`CambiarEstadoOperativoAsync` y `ModificarAsync`):**
  - Prohibir cambios de estado si `!habitacion.Activa` (`400`).
  - Prohibir asignar `Ocupada` manualmente (solo vía Check-in, `400`).
  - Prohibir cambiar el estado si la habitación tiene una reservación `EnCurso` (`409`).
  - Prohibir pasar a `EnMantenimiento` o `Bloqueada` si existe una reservación `Confirmada` vigente para hoy (`FechaInicio <= HoyHotel && FechaFin > HoyHotel`) (`409`).
- **Movimiento anticipado — desactivar habitación:** En `DesactivarAsync`, bloquear con `409` si tiene reservaciones en `PendientePago`, `Confirmada` **o** `EnCurso`.
- **Consultas y filtros (`IQueryable` en SQL):**
  - `ListarAsync(bool soloActivas = false, int? tipoHabitacionId = null, string? estado = null, int? capacidadMinima = null, decimal? tarifaMin = null, decimal? tarifaMax = null, string? ordenarPor = null)`: valida `tarifaMin <= tarifaMax`; `ordenarPor` soporta `"numero"` (default), `"tarifa_asc"`, `"tarifa_desc"`, `"capacidad_asc"`, `"capacidad_desc"`.
  - `BuscarDisponiblesAsync(DateOnly fechaInicio, DateOnly fechaFin, int cantidadHuespedes, int? tipoHabitacionId = null, decimal? tarifaMin = null, decimal? tarifaMax = null)`: rechaza `fechaInicio < HoyHotel`, `fechaFin <= fechaInicio`, `cantidadHuespedes <= 0`, `tarifaMin > tarifaMax`; excluye inactivas, `EnMantenimiento`, `Bloqueada` y traslapes `[FechaInicio, FechaFin)` contra `PendientePago`/`Confirmada`/`EnCurso`; ordena en SQL por tarifa y capacidad.

#### 3. `ClienteLN`
- **Normalización y validaciones:** Normalizar `TipoDocumento` (`"Cédula"` / `"cedula"` → `"Cedula"`, `"dni"` → `"DNI"`, `"pasaporte"` → `"Pasaporte"`). Aplicar `.Trim()` uniforme en `InsertarAsync` y `ModificarAsync`, asignar `"Costarricense"` si `Nacionalidad` llega vacía, normalizar `Email` en minúsculas. Validar longitudes (`NumeroDocumento <= 30`, `Nombres <= 100`, `Apellidos <= 100`, `Nacionalidad <= 60`, `Email <= 150`, `Telefono <= 30`, `TelefonoEmergencia <= 30`, `Direccion <= 250`, `Preferencias <= 250`), formato de `Email` (`MailAddress` + dominio con punto), `FechaNacimiento` si se envía (edad válida `18..120` años respecto a `HoyHotel`).
- **Unicidad fail-closed:** Documento `(TipoDocumento, NumeroDocumento)` y `Email` (case-insensitive) retornan `409 Conflict`.
- **Historial (`ObtenerHistorialAsync`):** Incluir `AjustesCheckOut` en `TotalFacturadoAcumulado` y proyectar `SaldoPendiente` real en SQL para cada reservación.

#### 4. `CalculadoraTarifas` y `RangoFechas` (`Hotel.Dominio`)
- Mantener fórmula `(Noches * TarifaBase * FactorTemporada) + RecargoPersonasExtra - DescuentoCliente + IVA`.
- Soportar `porcentajeIva` configurable (default `0.16m`, aceptando `0.21m` u otro configurado en `OpcionesHotel`) y exponer `PorcentajeIva` en `CotizacionResponseDTO`.
- Calcular Semana Santa dinámicamente para el año de la fecha (algoritmo de Computus gregoriano: Domingo de Ramos a Domingo de Resurrección), Verano (1 julio – 31 agosto) y Navidad/Año Nuevo (15 diciembre – 10 enero), más recargo fin de semana viernes/sábado (+15%).
- Validar horizonte razonable en reservas: `1..365` noches, `FechaInicio <= HoyHotel.AddYears(2)`.

#### 5. `ReservacionLN` (incluye Check-in, Check-out y Matriz)
- **Política de sincronización de `Habitacion.EstadoOperativo`:**
  - Confirmar una reservación futura NO cambia la habitación a `Reservada` hoy. Solo pasa `Disponible -> Reservada` si `reserva.FechaInicio <= HoyHotel && reserva.FechaFin > HoyHotel`.
  - Al cancelar o mover fechas de una reservación `Confirmada`, si la habitación estaba `Reservada` y ya no existe otra reserva `Confirmada` activa para hoy en esa habitación, se restaura a `Disponible`.
- **`BuscarAsync`:** Corregir bug off-by-one cambiando `r.FechaInicio < hasta.Value` por `r.FechaInicio <= hasta.Value` (rango inclusivo `[desde, hasta]`). Soportar filtrado opcional por `clienteId` (usado también para aislamiento de rol `Cliente`).
- **`CrearReservacionAsync` (`IsolationLevel.Serializable`):**
  - Validar fechas (`>= HoyHotel`, `1..365` noches, `<= HoyHotel + 2 años`), cliente existente, habitación activa y no `EnMantenimiento`/`Bloqueada`, capacidad (`1..CapacidadAdultos + CapacidadNinos`), longitudes (`Acompanantes <= 500`, `Observaciones <= 500`, `ReferenciaPagoAnticipo <= 100`), cero traslapes `[FechaInicio, FechaFin)` (fail-closed).
  - Si `ConfirmarConAnticipo`: validar `MontoAnticipoPagado` redondeado a 2 decimales (`> 0`, `>= MontoAnticipoRequerido`, `<= CostoTotal`), método válido, y `ReferenciaTransaccion` obligatoria si el método no es `Efectivo`.
  - Retornar **`201 Created`** (no `200`).
- **`ModificarReservacionAsync` (`IsolationLevel.Serializable`):**
  - Solo permitida en `PendientePago` o `Confirmada`.
  - Revalidar habitación activa/disponible, capacidad, fechas (`>= HoyHotel` si cambia a fecha distinta), cero traslapes excluyendo la propia reserva, recotizar con `CalculadoraTarifas`.
  - **Movimiento anticipado — trampa de sobrepago:** Calcular `pagadoPrevio` y `totalRestaurante` en SQL; si `nuevoCostoTotal + totalRestaurante < pagadoPrevio`, rechazar con `409 Conflict` (evita saldo negativo).
  - **Movimiento anticipado — evasión de anticipo al ampliar noches:** Si estaba `Confirmada` y tras recotizar `pagadoPrevio < nuevoMontoAnticipoRequerido`, revertir automáticamente a `PendientePago` (y resincronizar estado de habitación) para exigir el complemento del 30%.
  - Verificar cada `ModificarAsync` antes de `CompletarTranAsync()`.
- **`ConfirmarReservacionAsync` (`IsolationLevel.Serializable`):**
  - Solo desde `PendientePago`; verificar habitación sigue `Activa` y no `EnMantenimiento`/`Bloqueada`, `FechaFin > HoyHotel`, cero colisiones con `Confirmada`/`EnCurso` (fail-closed), y `pagadoPrevio >= MontoAnticipoRequerido` (30% obligatorio). Sincronizar habitación solo si `FechaInicio <= HoyHotel`.
- **`CancelarReservacionAsync` (`IsolationLevel.Serializable`):**
  - Solo desde `PendientePago` o `Confirmada` (bloquear `EnCurso`, `Completada`, `Cancelada`). Truncar/validar longitud al anexar motivo a `Observaciones` (`<= 500`). Resincronizar habitación si corresponde.
- **`RegistrarCheckInAsync` (`IsolationLevel.Serializable`):**
  - Solo desde `Confirmada`.
  - Habitación debe estar `Activa` y en estado `Disponible` o `Reservada` (bloquear explícitamente `Ocupada`, `EnLimpieza`, `EnMantenimiento`, `Bloqueada`).
  - Verificar cero otras reservaciones `EnCurso` en esa misma habitación (fail-closed).
  - Ventana de llegada: `HoyHotel >= reserva.FechaInicio && HoyHotel < reserva.FechaFin`.
  - Validar `LlavesAsignadas` requerida (`<= 100`), `Acompanantes` (`<= 500`), `Observaciones` (`<= 500`).
  - Actualizar `Estado = EnCurso`, `FechaCheckInReal = _reloj.UtcNow`, habitación → `Ocupada`; verificar ambos `ModificarAsync` antes del commit.
- **`RegistrarCheckOutAsync` (`IsolationLevel.Serializable`):**
  - Solo desde `EnCurso`.
  - **Movimiento anticipado — comandas abiertas:** Consultar `TPedidoRestaurante.ContarAsync` en estados `Recibido`, `EnCocina`, `EnCamino` para la reservación; si `> 0`, bloquear con `409 Conflict` indicando cuántos pedidos activos deben entregarse o cancelarse antes del check-out.
  - Calcular `totalRestaurante` y `pagadoPrevio` en SQL (fail-closed).
  - Validar `AjustesCheckOut` (`>= -100_000m && <= 100_000m`, redondeado 2 decimales) y exigir `totalGeneral = CostoTotal + totalRestaurante + ajustes >= 0m` (`400` si negativo).
  - Validar `MontoPagoFinal`: si `HasValue`, **nunca ignorar valores `<= 0`** — rechazar con `400`; redondear a 2 decimales y exigir `> 0` y `<= saldoPendiente`, método válido, `ReferenciaTransaccion` obligatoria para no-Efectivo, `TipoComprobante` válido (default `Factura`).
  - Exigir saldo exacto `saldoPendiente == 0m` (eliminar tolerancia `0.01m`).
  - **Factura en estadía 100% prepagada:** Incluir propiedad aditiva `NumeroFacturaFinal` en `EstadoCuentaReservacionDTO` (tomando el número de la factura recién emitida o la última factura de pagos, o generando `FAC-{reserva.Id:D4}-FINAL` cuando estaba 100% prepagada con recibos).
  - Actualizar `Estado = Completada`, `FechaCheckOutReal = _reloj.UtcNow`, habitación → `EnLimpieza`, promover `EsClienteFrecuente` cuando complete >= 3 estadías (fail-closed), verificando **cada** `ModificarAsync` antes de `CompletarTranAsync()`.
- **Concurrencia optimista (`RowVersion`) entre peticiones HTTP *(decisión técnica adoptada)*:**
  - Exponer `byte[]? RowVersion` (serializado en JSON Base64 por `System.Text.Json`) como propiedad aditiva opcional en `ETReservacion`, `ModificarReservacionRequestDTO`, `CheckInRequestDTO` y `CheckOutRequestDTO`.
  - Cuando el cliente envía `RowVersion`, `ReservacionLN` invoca `_uow.TReservacion.AplicarRowVersionOriginal(reserva, request.RowVersion)` antes de `ModificarAsync`; si otro usuario modificó la reserva en paralelo, EF Core lanza `DbUpdateConcurrencyException`, se ejecuta `RollbackAsync` y el API retorna `409 Conflict`. Si un cliente antiguo no envía `RowVersion` (`null`), conserva retrocompatibilidad total apoyado en `IsolationLevel.Serializable` + validación de todos los `Result<T>`.
- **`ObtenerMatrizOcupacionAsync`:** Permitir hasta 62 días; etiquetar reservas `Completada` en el historial visual como `"Ocupada"` en lugar de `"Reservada"`; soportar parámetro opcional `bool anonimizarHuespedes = false` para no filtrar nombres/códigos de terceros cuando la consulta la hace un rol `Cliente`.

#### 6. `PagoLN`
- **Validaciones:** Redondear `Monto` a 2 decimales primero y exigir `> 0` y `<= 1_000_000m` (impide `$0.001` → `0.00`). Validar `MetodoPago`, exigir `ReferenciaTransaccion` no vacía (`<= 100`) para `TarjetaCredito`, `TarjetaDebito` y `TransferenciaBancaria`; validar `TipoComprobante`, `NumeroComprobante` (`<= 40`), `Notas` (`<= 250`).
- **Restricción de `Efectivo` para rol `Cliente` *(decisión técnica adoptada)*:** Tanto en `POST /api/pagos` como en `POST /api/reservaciones` (`ConfirmarConAnticipo = true`), si el usuario autenticado tiene rol `Cliente`, se rechaza `MetodoPago == "Efectivo"` con `403 Forbidden` ("Los pagos en efectivo solo pueden ser registrados presencialmente en recepción."), impidiendo que un huésped auto-confirme reservaciones o salde cuentas de forma remota sin comprobante bancario/tarjeta (alineado con `FrmPortalHuesped`, que solo ofrece tarjeta y transferencia).
- **Transacción (`IsolationLevel.Serializable`):**
  - Bloquear pagos sobre reservaciones `Cancelada` **o** `Completada` (`400`).
  - Sumar `totalRestaurante` y `pagadoPrevio` mediante agregación `IQueryable` en SQL (fail-closed).
  - Bloquear si `montoRedondeado > saldoPendiente` (`400`).
  - Si `NumeroComprobante` es personalizado, validar unicidad previa (`409`); si se autogenera, usar formato único basado en `reserva.Id` + secuencia/sufijo que evite colisión.
  - Al auto-confirmar (`PendientePago -> Confirmada` por alcanzar `MontoAnticipoRequerido`): verificar habitación sigue `Activa` y no `EnMantenimiento`/`Bloqueada`, `FechaFin > HoyHotel` y cero colisiones con `Confirmada`/`EnCurso` (fail-closed); sincronizar habitación a `Reservada` solo si `FechaInicio <= HoyHotel`; verificar todos los `ModificarAsync`.
- **Nuevo método/endpoint de comprobante:** `ObtenerComprobanteAsync(int pagoId)` (`GET /api/pagos/{id}/comprobante`) devuelve `ComprobantePagoDTO` con datos del pago, cliente, habitación, desglose de hospedaje, consumos de restaurante, ajustes, total pagado acumulado y saldo restante.
- **Inmutabilidad:** Cero endpoints de modificación o eliminación física de pagos.

#### 7. `RestauranteLN`
- **Categorías (`GuardarCategoriaAsync`, `DesactivarCategoriaAsync`):**
  - Validar `Nombre` requerido (`<= 80`), `Descripcion` (`<= 250`), unicidad de `Nombre` en alta **y edición** (fail-closed).
  - **Movimiento anticipado — protección anti-huérfanos/anti-migración silenciosa:** Si se intenta desactivar una categoría (`Activo = false` vía `GuardarCategoriaAsync`, `PUT /categorias/{id}` o `DELETE /categorias/{id}`), verificar si existen platillos activos (`Activo == true`) en esa categoría o platillos de esa categoría en pedidos abiertos (`Recibido`, `EnCocina`, `EnCamino`). Si existen, rechazar con `409 Conflict` explicando explícitamente cuántos platillos activos dependen de ella; **nunca** migrar ni desactivar platillos en silencio.
- **Platillos (`GuardarPlatilloAsync`, `DesactivarPlatilloAsync`):**
  - Validar `Nombre` (`<= 120`), `Descripcion` (`<= 350`), `ImagenUrl` (`<= 300`), `Precio` (`> 0` redondeado a 2 decimales, `<= 100_000m`), `TiempoPreparacionMinutos` (`1..480`), nombre único activo por categoría (`409`).
  - Al crear o guardar con `Activo == true`: exigir que la categoría exista **y** esté `Activo == true` (`400`/`409`).
  - **Movimiento anticipado — desactivar platillo con comandas abiertas:** En `DesactivarPlatilloAsync`, si el platillo aparece en pedidos en `Recibido`, `EnCocina` o `EnCamino`, bloquear con `409 Conflict` sugiriendo marcar `Disponible = false` para detener nuevos pedidos sin afectar comandas en curso.
- **Pedidos (`CrearPedidoAsync`, `ModificarPedidoAsync`, `CambiarEstadoPedidoAsync`, `CancelarPedidoAsync`, `ObtenerPedidoPorIdAsync`):**
  - Reservación debe existir y estar `EnCurso`.
  - Validar `Items` no vacío, `Cantidad` en `1..50` por línea, y **agrupar `PlatilloId` repetidos** tanto en `CrearPedidoAsync` como en `ModificarPedidoAsync`.
  - Validar cada platillo: existe, `Activo == true`, `Disponible == true`, **y** `Categoria.Activo == true`.
  - Modalidad: si `EsRoomService == false`, `NumeroMesa` es obligatoria (`<= 20`) y `RecargoServicio = 0`; si `EsRoomService == true`, `NumeroMesa = null` y `RecargoServicio = Math.Round(subtotal * 0.10m, 2)`. `InstruccionesEspeciales <= 500`.
  - **Validación de `FechaHoraDeseada`:**
    - Convertir a UTC (si llega `Unspecified`, interpretar como hora local del hotel vía `IRelojHotel`).
    - No puede ser anterior a `_reloj.UtcNow.AddMinutes(-5)` (`400`).
    - Su fecha local del hotel debe estar dentro de `[reserva.FechaInicio, reserva.FechaFin]` (`400`).
    - Su hora local del hotel debe estar dentro de `[HoraAperturaRestaurante, HoraCierreRestaurante]` (`06:00..23:00`) (`400`).
  - **Regla de modificación y cancelación (estado + tiempo restante):**
    - Permitido **solo** si `EstadoPedido == Recibido` (`409` en cualquier otro estado).
    - Si es un pedido programado (`FechaHoraDeseada > FechaPedido.AddMinutes(30)`), bloquear modificación o cancelación cuando falten menos de `MinutosLimiteModificacionPedido` (15 min) para `FechaHoraDeseada` (`409`).
  - **Máquina de estados estricta (`CambiarEstadoPedidoAsync`):**
    - `Recibido` → `EnCocina`
    - `EnCocina` → `EnCamino` (obligatorio si `EsRoomService == true`) o `Entregado` (solo si `EsRoomService == false`)
    - `EnCamino` → `Entregado`
    - `Entregado` y `Cancelado` → terminales (nunca transicionan).
  - **Consultas optimizadas (`IQueryable`):**
    - Agregar `ObtenerPedidoPorIdAsync(int id)` proyectado directamente en SQL (evita cargar todos los pedidos de la reservación tras crear/editar/cambiar estado).
    - Extender `ListarPedidosAsync(int? reservacionId = null, int? clienteId = null, int? habitacionId = null, string? estado = null, DateOnly? fecha = null, DateOnly? desde = null, DateOnly? hasta = null)` ejecutado 100% en SQL con conversión local→UTC.

#### 8. `ReporteLN` (5 Reportes + KPIs + Contexto Operativo)
- **`ObtenerDashboardKpisAsync`:**
  - Calcular `IngresosDelMes` con agregación `GroupBy(_ => 1).Select(g => g.Sum(p => p.Monto))` en SQL (eliminar `.ToListAsync().Sum()`), usando límites de mes convertidos de hora local del hotel a UTC.
  - Agregar propiedades aditivas `HabitacionesBloqueadas` y `HabitacionesInactivas` a `DashboardKpiDTO`.
- **Nuevo Reporte #1 — `ObtenerOcupacionPeriodoAsync(DateOnly fechaInicio, DateOnly fechaFin)` (`GET /api/reportes/ocupacion-periodo`) *(fórmulas fijadas por decisión técnica)*:**
  - Valida `fechaInicio <= fechaFin` y máximo 366 días (`DiasPeriodo = (fechaFin.DayNumber - fechaInicio.DayNumber) + 1`).
  - **Regla de clasificación por habitación `h` y día `d` ∈ `[fechaInicio, fechaFin]` (prioridad estricta):**
    1. Si existe una reserva en `EnCurso` o `Completada` tal que `FechaInicio <= d && FechaFin > d` → **`Ocupada`** (preserva ocupación histórica real incluso si hoy la habitación está en mantenimiento).
    2. Si no, si `!h.Activa || h.EstadoOperativo is EnMantenimiento or Bloqueada` → **`FueraDeServicio`**.
    3. Si no, si existe una reserva `Confirmada` tal que `FechaInicio <= d && FechaFin > d` → **`Reservada`** (`PendientePago` no suma como reservada confirmada).
    4. Si no → **`Disponible`**.
  - **Fórmulas del agregado (`ReporteOcupacionPeriodoDTO`):**
    - `TotalHabitaciones` (catálogo total), `HabitacionesActivas` (`Activa == true`), `HabitacionesFueraDeServicio` (`!Activa || EnMantenimiento || Bloqueada`), `HabitacionesOperativas = TotalHabitaciones - HabitacionesFueraDeServicio`.
    - `NochesDisponiblesTotales = NochesOcupadas + NochesReservadas + NochesLibres` (equivale a noches-habitación que no estuvieron `FueraDeServicio`; si es 0, los porcentajes son `0m`).
    - `PorcentajeOcupacionPeriodo = Math.Round((decimal)NochesOcupadas / NochesDisponiblesTotales * 100m, 1)` (coincide con `DashboardKpiDTO.PorcentajeOcupacion`).
    - `PorcentajeCompromisoPeriodo = Math.Round((decimal)(NochesOcupadas + NochesReservadas) / NochesDisponiblesTotales * 100m, 1)` (ocupadas + reservadas confirmadas).
    - `ResumenPorDia`: lista de `OcupacionDiaResumenDTO` (`Fecha`, `Ocupadas`, `Reservadas`, `Disponibles`, `FueraDeServicio`).
    - `DetallePorHabitacion`: lista agregada de `OcupacionHabitacionResumenDTO` (`HabitacionId`, `Numero`, `Piso`, `TipoHabitacion`, `EstadoOperativoActual`, `Activa`, `NochesOcupadas`, `NochesReservadas`, `NochesDisponibles`, `NochesFueraDeServicio`, `PorcentajeOcupacion`).
- **`ObtenerResumenMensualAsync(int anio)`:** Validar `anio` en `2000..2100`.
- **`ObtenerReporteIngresosAsync(DateOnly fechaInicio, DateOnly fechaFin)`:** Convertir límites `[fechaInicio, fechaFin]` a UTC mediante `IRelojHotel.RangoLocalAUtc(...)` y calcular `TotalPagosRecibidos` de forma consistente.
- **`ObtenerPlatillosMasSolicitadosAsync(int top = 10, DateOnly? fechaInicio = null, DateOnly? fechaFin = null)`:** Validar `top` (`1..100`) y filtro de fechas opcional.

#### 9. `AuthLN`, JWT Bearer y Matriz de Autorización
- **`AuthLN`:**
  - `LoginAsync`: valida credenciales con `SeguridadHelper.VerifyPassword`; si `needsRehash`, actualiza `PasswordHash` a PBKDF2 en BD de forma transparente. Retorna `LoginResponseDTO` con `Token` JWT y `ExpiraUtc`.
  - `RegistrarHuespedAsync`: valida `Username` (`3..50`, solo `[a-zA-Z0-9._-]`), `Password` (`6..100`), formato de `Email`, normaliza `TipoDocumento` y longitudes; crea `Cliente` + `Usuario` en transacción `Serializable` con hash PBKDF2 y retorna `LoginResponseDTO` con JWT.
  - `CrearUsuarioAsync`: valida `Username`, `Password` (`6..100`), `NombreCompleto` (`<= 120`), `Rol` válido. Si `Rol == Cliente`: exige `ClienteId.HasValue`, verifica que el `Cliente` exista (`404`) y que no esté ya vinculado a otro usuario activo (`409`). Si `Rol != Cliente`: fuerza `ClienteId = null`.
  - `CambiarEstadoAsync(int usuarioId, bool activo, int? actorUsuarioId = null)`: impide que el administrador se desactive a sí mismo (`409`) y prohíbe desactivar el último `Administrador` activo del sistema (`409`).
- **Servicio JWT (`IJwtTokenService` en `Hotel.Api/Servicios/JwtTokenService.cs`):**
  - Lee `JwtSettings` (`Key` mínimo 32 caracteres, `Issuer`, `Audience`, `ExpirationMinutes = 480`).
  - Claims: `sub` (UsuarioId), `unique_name` (Username), `name` (NombreCompleto), `role` (Rol), `cliente_id` (si `ClienteId.HasValue`).
  - `Hotel.Api/Program.cs`: `AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(...)` incluyendo soporte de `access_token` por query string para `/hubs/hotel` (SignalR). Swagger configurado con esquema `Bearer`.
  - **Revocación inmediata de cuentas desactivadas *(decisión técnica adoptada)*:** En `JwtBearerEvents.OnTokenValidated`, consultar `IUnidadTrabajoEF.TUsuario` por `sub` (`UsuarioId`) con `AsNoTracking` (`Select(u => u.Activo)`); si el usuario no existe o `Activo == false`, llamar `context.Fail("La cuenta de usuario se encuentra inactiva.")` devolviendo `401 Unauthorized` de inmediato en API REST y reconexiones SignalR (no espera a que caduquen las 8 horas del token).
- **Matriz de Autorización por Endpoint:**
  - **Públicos (`[AllowAnonymous]`):** `GET /api/health`, `POST /api/auth/login`, `POST /api/auth/registro`.
  - **Solo `Administrador`:** `/api/auth/usuarios*`, mutaciones de `/api/tiposhabitacion` (`POST`/`PUT`/`DELETE`), mutaciones de `/api/habitaciones` (`POST`/`PUT`/`DELETE`), mutaciones de catálogo `/api/restaurante/categorias*` y `/api/restaurante/platillos*`.
  - **`Administrador` y `Recepcionista`:** `GET /api/clientes`, `POST /api/clientes`, **`PUT /api/clientes/{id}` (estrictamente staff-only para evitar que un huésped se auto-asigne `EsClienteFrecuente = true` o altere su documento — decisión técnica adoptada)**, `PATCH /api/habitaciones/{id}/estado`, `POST /api/reservaciones/{id}/confirmar`, `POST /api/reservaciones/checkin`, `POST /api/reservaciones/checkout`, `PATCH /api/restaurante/pedidos/{id}/estado`, reportes administrativos (`dashboard`, `ocupacion-mensual`, `ocupacion-periodo`, `ingresos`, `platillos-top`).
  - **Autenticados (`Administrador`, `Recepcionista`, `Cliente`) con aislamiento estricto por propiedad para `Cliente`:**
    - Catálogos de lectura: `GET /api/tiposhabitacion*`, `GET /api/habitaciones`, `GET /api/habitaciones/{id}`, `GET /api/habitaciones/disponibles`, `GET /api/restaurante/categorias`, `GET /api/restaurante/platillos`.
    - Operaciones del huésped (si `Rol == Cliente`, se fuerza `clienteId = claim cliente_id` y cualquier intento de leer/modificar/cancelar/pagar/pedir sobre otro `ClienteId` responde `403 Forbidden`):
      - `GET /api/clientes/{id}` y `GET /api/clientes/{id}/historial`
      - `POST /api/reservaciones/cotizar`, `GET /api/reservaciones/matriz-ocupacion` (anonimizando nombres/códigos ajenos)
      - `GET/POST/PUT /api/reservaciones*`, `POST /api/reservaciones/{id}/cancelar`, `GET /api/reservaciones/{id}/estado-cuenta` (con `MetodoPago != "Efectivo"` para `Cliente`)
      - `GET /api/pagos/reservacion/{id}`, `GET /api/pagos/{id}/comprobante`, `POST /api/pagos` (con `MetodoPago != "Efectivo"` para `Cliente`)
      - `GET/POST/PUT /api/restaurante/pedidos*`, `POST /api/restaurante/pedidos/{id}/cancelar`
      - `GET /api/reportes/contexto-operativo` (filtrado según rol y `cliente_id`).

---

### 5.3 Base de Eventos SignalR y Contexto para el Futuro Chatbot

- **DTO de evento estructurado (`EventoOperativoDTO` en `Hotel.Dominio/EntidadesTipadas/HotelDTOs.cs`):**
  - `string Id`, `string Evento`, `string Modulo`, `string Accion`, `int? EntidadId`, `int? ClienteId`, `string Resumen`, `string? Usuario`, `string? Rol`, `DateTime FechaUtc`, `object? Datos`.
- **Aislamiento SignalR por grupos *(decisión técnica adoptada)*:**
  - `HotelHub` (`[Authorize]`) registra automáticamente cada conexión en `OnConnectedAsync`:
    - Si `Rol` es `Administrador` o `Recepcionista` → grupo `"staff"` + grupo `"catalogo"`.
    - Si `Rol` es `Cliente` (con claim `cliente_id`) → grupo `"cliente:{clienteId}"` + grupo `"catalogo"`.
  - **Enrutamiento seguro en `INotificadorTiempoReal` / `SignalRNotificador`:**
    - `DashboardActualizado` → solo grupo `"staff"`.
    - `HabitacionesActualizadas` y cambios de catálogo de menú (`Categorias`/`Platillos`) → grupo `"catalogo"` con payload sin PII (resumen neutro).
    - `ReservacionesActualizadas`, pagos y pedidos de restaurante (`RestauranteActualizado`) → grupo `"staff"` + únicamente `"cliente:{clienteId}"` dueño de esa reservación (nunca `Clients.All`!).
    - `EventoOperativoRegistrado` (`EventoOperativoDTO`): enviado a `"staff"` siempre, y a `"cliente:{clienteId}"` solo si el evento corresponde a ese `ClienteId` y sin notas internas de staff.
  - Mantiene 100% de retrocompatibilidad con los listeners actuales de WinForms (`_connection.On<object>(..., _ => ...)`).
- **Buffer de actividad reciente (`IRegistroActividadOperativa`):**
  - Singleton thread-safe en memoria (cola acotada de los últimos 100 eventos) alimentado automáticamente por `SignalRNotificador` cada vez que una operación tiene éxito.
- **Endpoint de contexto operativo (`GET /api/reportes/contexto-operativo`):**
  - Devuelve `ContextoOperativoDTO`:
    - Para `Administrador`/`Recepcionista`: resumen KPI en vivo, lista de alertas operativas accionables (`habitacionesEnLimpieza`, `llegadasPendientesHoy`, `salidasProgramadasHoy`, `pedidosActivosCocina`, `reservasPendientesPago`) y los últimos 25 `EventoOperativoDTO`.
    - Para `Cliente`: únicamente sus reservaciones activas/próximas, saldo pendiente propio, pedidos en curso propios, eventos propios filtrados por `ClienteId` y sugerencias de acciones permitidas (cero información de otros huéspedes ni actividad interna de staff).

---

### 5.4 Manejo de Errores HTTP y Validación de API (`Hotel.Api`)

- **`ApiControllerBase`:** mapear explícitamente `200`, `201`, `400`, `401`, `403`, `404`, `409`, `422`, `500`.
- **`ApiBehaviorOptions.InvalidModelStateResponseFactory`:** interceptar errores automáticos de binding/validación de ASP.NET Core y responder `400 Bad Request` envuelto en `Result<object>.Fail(mensajeUnificado, 400)`.
- **Manejador global de excepciones (`Program.cs`):** serializar siempre en **camelCase** (`JsonSerializerDefaults.Web`) devolviendo `Result<object>.Fail("Ocurrió un error interno inesperado en el servidor.", 500)`.
- **HTTPS redirection y CORS:** aplicar `UseHttpsRedirection()` solo fuera de `Development` (para no interferir con `http://localhost:5295`); mantener CORS configurable desde `appsettings.json` (con default permisivo solo en desarrollo).

---

### 5.5 Refuerzo de SQL Server (`Database/`)

- Actualizar `Database/02_hotel_db_tablas_y_datos.sql` y crear script idempotente `Database/03_migracion_integridad_y_indices.sql` (para aplicar sobre `hotel_db` existente sin borrar datos):
  - **Restricciones `CHECK` adicionales:**
    - `Reservaciones`: `SubtotalHospedaje >= 0`, `RecargoTemporada >= 0`, `RecargoPersonasExtra >= 0`, `DescuentoCliente >= 0`, `Impuestos >= 0`, `MontoAnticipoRequerido >= 0`, `FechaCheckOutReal IS NULL OR FechaCheckInReal IS NOT NULL`.
    - `PedidosRestaurante`: `Subtotal >= 0`, `RecargoServicio >= 0`, `EsRoomService = 1 OR (NumeroMesa IS NOT NULL AND LEN(LTRIM(RTRIM(NumeroMesa))) > 0)`.
    - `Usuarios`: `Rol <> N'Cliente' OR ClienteId IS NOT NULL`.
  - **Índices nuevos:**
    - `UX_Pagos_NumeroComprobante` (`UNIQUE NONCLUSTERED` filtrado `WHERE NumeroComprobante IS NOT NULL`).
    - `IX_Reservaciones_Cliente_Estado` (`ClienteId, Estado`).
    - `IX_Pagos_ReservacionId` (`ReservacionId`), `IX_Pagos_FechaPago` (`FechaPago`).
    - `IX_PedidosRestaurante_Reservacion_Estado` (`ReservacionId, EstadoPedido`), `IX_PedidosRestaurante_FechaPedido` (`FechaPedido`).
    - `IX_DetallePedidos_PedidoId` (`PedidoId`), `IX_DetallePedidos_PlatilloId` (`PlatilloId`).
    - `IX_Habitaciones_Activa_Estado` (`Activa, EstadoOperativo`).
  - **Corrección de datos semilla (`02_hotel_db_tablas_y_datos.sql`):**
    - Habitación `304` (Id 12): `EstadoOperativo = N'Disponible'` (su única reserva `RES-2026-0004` está en `PendientePago` para dentro de 3 días).
    - `RES-2026-0003`: `FechaInicio = @Hoy`, `FechaFin = DATEADD(DAY, 3, @Hoy)` para que coincida con Habitación `201 = Reservada`, refleje `LlegadasPendientesHoy = 1` en KPIs y permita probar Check-in de inmediato bajo la regla estricta de ventana de llegada.
  - **Limpieza en `hotel_db` local:** `03_migracion_integridad_y_indices.sql` también normaliza `Habitación 304` si corresponde y verifica que no existan usuarios `Cliente` con `ClienteId IS NULL` antes de crear `CK_Usuarios_ClienteId`.

---

### 5.6 Puente Mínimo de Autenticación y Estabilidad en `Hotel.WindowsForms`

Únicamente los ajustes mínimos indispensables para que el cliente WinForms siga operando con el backend JWT sin crashear:
- `Hotel.WindowsForms/Models/HotelClientModels.cs`: agregar `Token` y `ExpiraUtc` a `LoginResponseModel`, más `HabitacionesBloqueadas` a `DashboardKpiModel`.
- `Hotel.WindowsForms/Services/HotelApiClient.cs`:
  - Corregir el crash de `ActualizarBaseUrl`: recrear `_http` de forma segura solo si la URL cambia (validando `Uri.TryCreate`), y gestionar header `Authorization: Bearer <token>` mediante `EstablecerToken(string?)` / `LimpiarToken()`.
  - Corregir `DeserializarRespuestaAsync`: comprobar `response.IsSuccessStatusCode` y presencia real de propiedades de `Result<T>` antes de aceptar el JSON deserializado; capturar `TaskCanceledException` también en `PutAsync`, `PatchAsync` y `DeleteAsync`.
- `Hotel.WindowsForms/Services/HotelRealtimeService.cs`: aceptar `string? jwtToken` en `ConectarAsync` y pasarlo vía `options.AccessTokenProvider = () => Task.FromResult(jwtToken)`.
- `Hotel.WindowsForms/Controllers/HotelControllers.cs`, `FrmLogin.cs` y `FrmPrincipal.cs`: propagar `Token` al autenticarse/registrarse, pasarlo a SignalR, y limpiar token al cerrar sesión.

---

### 5.7 Estrategia de Pruebas (`Hotel.Tests`)

Crear proyecto xUnit `Hotel.Tests` agregado a `Hotel.sln` usando **EF Core SQLite In-Memory** (que sí soporta transacciones SQL reales, claves foráneas, restricciones y traducción `IQueryable` real, a diferencia del proveedor `InMemory` sin SQL) y pruebas de autorización de controladores:
1. **Pruebas de Dominio y Utilidades:** `RangoFechas` (back-to-back, traslapes, fechas invertidas), `CalculadoraTarifas` (fines de semana, Semana Santa dinámica, verano, Navidad, personas extra, cliente frecuente, IVA 16% y 21%, anticipo 30%), `SeguridadHelper` (PBKDF2 y migración de SHA-256 heredado).
2. **Pruebas Defensivas de `LogicaNegocio`:**
   - Bloqueo de eliminación/desactivación de `CategoriaPlatillo` con platillos activos (sin migración silenciosa) y bloqueo de `Platillo` con comandas abiertas.
   - Bloqueo de reducción de capacidad de `TipoHabitacion` y cambio de tipo de `Habitacion` si rompe reservas vigentes; bloqueo de eliminación de `TipoHabitacion` en uso.
   - Bloqueo de desactivación de `Habitacion` con reserva `PendientePago`/`Confirmada`/`EnCurso` y bloqueo de cambio manual de estado durante `EnCurso` o hacia `Ocupada`.
   - Reservaciones: traslapes, reserva futura no marca habitación `Reservada` hoy, edición que rebaja debajo de lo pagado (409), edición que incrementa costo revierte a `PendientePago`, `BuscarAsync` inclusivo en `hasta`.
   - Check-in bloqueado en `EnLimpieza`/inactiva/fuera de ventana; Check-out bloqueado con comandas abiertas, ajuste negativo que vuelve total `< 0`, pago negativo, saldo residual `$0.01`, y factura emitida cuando ya estaba 100% prepagada.
   - Pagos: `$0.001` rechazado, tarjeta/transferencia sin referencia rechazada, sobrepago rechazado, pago en `Completada`/`Cancelada` rechazado, comprobante detallado.
   - Restaurante: categoría inactiva rechazada, platillos duplicados agrupados, `FechaHoraDeseada` pasada/fuera de estadía/fuera de horario rechazada, modificación/cancelación bloqueada tras `Recibido` o dentro de 15 min, Room Service exige `EnCamino`.
   - Auth: usuario `Cliente` sin `ClienteId` rechazado, desactivación del último `Administrador` bloqueada, migración transparente a PBKDF2.
3. **Pruebas de API / Seguridad / Reportes:** `[Authorize]` 401 anónimo, 401 inmediato tras desactivar usuario con JWT activo, 403 por rol (incluyendo `PUT /api/clientes/{id}` bloqueado para `Cliente` y `MetodoPago = "Efectivo"` bloqueado para `Cliente`), 403 por aislamiento de `ClienteId` ajeno, `409 Conflict` por `RowVersion` desactualizado entre peticiones HTTP, enrutamiento SignalR por grupos sin fuga hacia `Cliente`, `ModelState` 400 envuelto en `Result<T>`, fórmulas exactas del reporte de ocupación por período y `contexto-operativo` filtrado por rol.

---

## 6. Lo que Queda a Criterio del Implementador

- Estructura interna exacta de helpers de validación (por ejemplo, clase estática `ValidadorDominio` en `Hotel.LogicaNegocio` o atributos `DataAnnotations` complementarios en DTOs).
- Organización de archivos/carpetas dentro de `Hotel.Tests`.
- Mensajes exactos de error en español, siempre que sean claros, orientados al usuario y no filtren detalles técnicos de SQL Server.
- Estrategia interna de generación del sufijo único de `NumeroComprobante` siempre que garantice unicidad bajo concurrencia.
