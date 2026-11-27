# Decisiones de Diseño

Este documento explica las principales decisiones técnicas tomadas durante el desarrollo del sistema hotelero, incluyendo el uso de consultas con Entity Framework Core, la diferencia entre `IEnumerable` e `IQueryable`, la protección ante concurrencia y el diseño del asistente por roles.

## 1. Diferencia entre `IEnumerable<T>` e `IQueryable<T>`

En Entity Framework Core esta diferencia tiene impacto directo en el rendimiento de la base de datos:

- **`IQueryable<T>`** construye un árbol de expresiones (`Expression<Func<T, bool>>`). Cuando se encadenan operadores como `.Where(...)`, `.OrderBy(...)`, `.GroupBy(...)`, `.SumAsync(...)` o `.Take(...)`, Entity Framework traduce toda la consulta a SQL y la ejecuta directamente en SQL Server. Solo viajan por la red los registros o totales resultantes.
- **`IEnumerable<T>`** trabaja con delegados en memoria (`Func<T, bool>`). Si una consulta se convierte antes de tiempo a `IEnumerable` (por ejemplo llamando a `.ToList()` o `.AsEnumerable()` antes del `.Where()`), SQL Server envía toda la tabla a la memoria del servidor de la API y el filtrado ocurre en C#, consumiendo memoria y ancho de banda innecesarios.

### Cómo se aplicó en este proyecto

En `RepositorioAD` se expone `Consultar()` devolviendo `IQueryable<T>` con `AsNoTracking()` para lecturas. Gracias a esto:

1. **Disponibilidad de habitaciones (`HabitacionLN.BuscarDisponiblesAsync`):** el cruce de fechas `[FechaInicio, FechaFin)` y los filtros de tipo, capacidad y tarifa se traducen a un único `SELECT` con `WHERE NOT EXISTS (...)` en SQL Server.
2. **Filtros y ordenamiento de inventario (`HabitacionLN.ListarAsync`):** el filtrado por estado, tipo, rango de tarifas y ordenamiento (`tarifa_asc`, `tarifa_desc`, `capacidad_asc`, `capacidad_desc`) se ejecutan en SQL antes de materializar la lista.
3. **Reportes y agregaciones (`ReporteLN`):**
   - `ObtenerPlatillosMasSolicitadosAsync` usa `GroupBy`, `Sum`, `OrderByDescending` y `Take` directamente sobre `IQueryable` en SQL.
   - `ObtenerResumenMensualAsync` y los ingresos del mes calculan sumas y conteos en la base de datos.
   - El saldo pendiente de pagos y consumos en `PagoLN` y `ReservacionLN` utiliza `SumAsync` en SQL en lugar de cargar todos los pagos a memoria.

## 2. Prevención de traslapes, concurrencia y transacciones

Una consulta previa de disponibilidad no garantiza que la habitación siga libre medio segundo después si dos recepcionistas confirman al mismo tiempo. Para evitar dobles reservas o cobros inconsistentes se combinaron tres mecanismos:

1. **Transacciones con nivel `IsolationLevel.Serializable`** en las operaciones que escriben varias tablas a la vez:
   - Crear o modificar una reservación (re-valida disponibilidad y capacidad dentro de la transacción y guarda reserva + pago inicial de forma atómica).
   - Check-in (actualiza estado de reserva, llaves/hora real y pasa habitación a `Ocupada`).
   - Check-out (verifica que no haya comandas abiertas, registra el pago final, marca `Completada`, emite número de factura y pasa habitación a `EnLimpieza`).
   - Registrar pedido de restaurante (valida estadía `EnCurso`, precios vigentes y guarda encabezado + detalles en una sola transacción).
2. **Concurrencia optimista con `RowVersion`:** la tabla `Reservaciones` posee una columna `ROWVERSION`. Al modificar una reserva o ejecutar check-in/check-out, WinForms envía el `RowVersion` original; si otro usuario modificó ese registro antes, EF Core detecta `DbUpdateConcurrencyException` y la API devuelve HTTP `409 Conflict` para que la pantalla recargue los datos reales.
3. **Regla de intervalos semiabiertos `[FechaInicio, FechaFin)`:** implementada en `RangoFechas.HayTraslape`. Una estadía que sale el día 15 no choca con una que entra el mismo día 15 (`nuevaEntrada < salidaExistente && nuevaSalida > entradaExistente`).

## 3. Reglas anti-destrucción e integridad de datos

Para evitar errores comunes de operación (como borrar una categoría y dejar registros huérfanos), se aplicaron protecciones en la lógica de negocio y en SQL Server:

- **Categorías de platillos:** no se permite desactivar una categoría si todavía tiene platillos activos asociados (retorna HTTP `409` indicando que primero deben reasignarse o desactivarse los platillos).
- **Platillos:** no se permite desactivar un platillo que figure en pedidos abiertos (`Recibido`, `EnCocina` o `EnCamino`).
- **Tipos de habitación y habitaciones:** no se elimina un tipo de habitación si tiene habitaciones vinculadas (activas o inactivas), ni se desactiva una habitación con reservaciones vigentes. Tampoco se puede cambiar una habitación a un tipo con menor capacidad si una reserva futura supera ese límite.
- **Pagos:** los pagos confirmados no se eliminan físicamente; se valida que el monto sea positivo, que no exceda el saldo pendiente y que los pagos con tarjeta o transferencia incluyan número de referencia. Además, los clientes no pueden auto-registrarse pagos en efectivo desde su portal.
- **Usuarios:** no se puede desactivar el último administrador activo ni auto-desactivar la propia sesión activa.

## 4. Moneda local (colones ₡) y cálculo de tarifas

El hotel opera en Guanacaste, Costa Rica, por lo que tanto `Hotel.Api` como `Hotel.WindowsForms` configuran la cultura `es-CR` con símbolo `₡`, IVA por defecto del 13% (configurable entre 0% y 30% en `appsettings.json` para soportar tasas como 13%, 16% o 21%) y recargo por persona extra de `₡12,500` por noche. La Semana Santa se calcula dinámicamente cada año mediante el algoritmo gregoriano (Computus) en `CalculadoraTarifas`, sumando recargos de temporada alta (+25%) y fin de semana viernes/sábado (+15%), menos descuento del 10% para clientes frecuentes.

## 5. Seguridad, tiempo real y asistente de soporte por roles

- **Autenticación JWT y revocación inmediata:** las contraseñas se almacenan con PBKDF2-SHA256 (100,000 iteraciones y salt aleatorio, con migración automática de hashes SHA-256 antiguos). En cada petición JWT, el middleware verifica que el usuario siga activo en base de datos.
- **SignalR aislado por grupos:** `HotelHub` requiere autenticación y suscribe al personal a los grupos `staff` y `catalogo`, mientras que un `Cliente` solo se une a `cliente:{id}` y `catalogo`. Nunca se envía información privada con `Clients.All`.
- **Asistente de soporte local por roles:** se implementó en `AsistenteSoporteService` sin depender de APIs externas de pago. Combina dos capas de aislamiento: el servidor (`GET /api/reportes/contexto-operativo`) jamás entrega KPIs ni eventos de otros huéspedes a un `Cliente`, y el servicio local aplica reglas estrictas antes de consultar datos (bloqueando preguntas confidenciales como salarios o contraseñas para todos los roles, bloqueando ingresos/ocupación/otros clientes para `Cliente`, y bloqueando reportes financieros y gestión de usuarios para `Recepcionista`).
