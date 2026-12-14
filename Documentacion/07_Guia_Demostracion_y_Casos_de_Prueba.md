# Guía de Demostración (10 Minutos), Matriz de Pruebas y Cumplimiento de Rúbrica

Este documento sirve como guion oficial para el **video demostrativo / defensa oral de 10 minutos** exigido en Programación III, y documenta la evidencia de verificación del sistema frente a los 100 puntos de la rúbrica.

---

## 1. Guion sugerido para el video demostración (10 minutos)

| Tiempo | Bloque | Qué mostrar en pantalla | Punto clave a explicar |
|---|---|---|---|
| **0:00 – 1:00** | **Arquitectura y Solución** | Abrir `Hotel.sln` en Visual Studio y mostrar las referencias `.csproj`. | Arquitectura Limpia en 5 capas: `Hotel.Dominio` tiene 0 NuGets y `Hotel.WindowsForms` solo referencia a `Hotel.Utilitario` (sin acceso directo a SQL Server ni EF Core). |
| **1:00 – 2:00** | **Base de datos SQL Server** | Mostrar `Database/01..04*.sql` y las 10 tablas en SSMS (`hotel_db`). | PK/FK, `CHECK` constraints, índices de búsqueda, `RowVersion` para concurrencia optimista y montos en colones (`₡`). |
| **2:00 – 3:00** | **EF Core, LINQ y API REST** | Mostrar `RepositorioAD.cs`, `ReporteLN.cs` y Swagger en `http://localhost:5295/swagger`. | Diferencia entre `IQueryable` (traducido a SQL) e `IEnumerable` (en memoria), JWT Bearer y transacciones `Serializable`. |
| **3:00 – 4:15** | **Login y Dashboard Admin** | Iniciar sesión en WinForms como `admin` / `admin123`. Mostrar KPIs, gráfico y menú lateral. | Cultura `es-CR` (`₡`), conexión SignalR `En línea` y menú dinámico por rol. |
| **4:15 – 5:30** | **Habitaciones, Clientes y Reserva** | Abrir `FrmHabitaciones` (mapa de colores + filtros), `FrmClientes` (historial) y `FrmNuevaReservacion` (cotización + anticipo 30% + Matriz de ocupación). | Regla anti-traslape `[FechaInicio, FechaFin)` y fórmula de tarifas (temporada + fin de semana + persona extra − cliente frecuente + IVA 13%). |
| **5:30 – 6:45** | **Check-in y Restaurante (Room Service)** | En `FrmCheckInOut` realizar Check-in; en `FrmRestauranteHuespedes` crear pedido Room Service (+10%) y avanzar comanda `Recibido → EnCocina → EnCamino → Entregado`. | Solo estadías `EnCurso` cargan al folio; cancelación/edición bloqueada al pasar a `EnCocina`. |
| **6:45 – 7:45** | **Pagos, Check-out y Factura PDF** | En `FrmCheckInOut` registrar abono parcial, generar comprobante PDF y completar Check-out con factura final. | Consolidación de hospedaje + restaurante, transición automática de la habitación a `EnLimpieza` y protección si quedan comandas abiertas. |
| **7:45 – 8:45** | **Reportes, Portal Huésped y Asistente** | En `FrmReportesOcupacion` mostrar pestañas, gráfico y exportar Excel/PDF. Cambiar a `cliente` / `cliente123` para mostrar `FrmPortalHuesped` y barreras del Asistente de Soporte. | Exportación `ClosedXML` + `QuestPDF`, aislamiento por rol en SignalR y rechazo de consultas confidenciales en el Asistente. |
| **8:45 – 10:00** | **Pruebas automatizadas y cierre** | Ejecutar `dotnet test Hotel.Tests` mostrando las **210 pruebas en verde**. | Evidencia reproducible de calidad, concurrencia, seguridad JWT y resiliencia de WinForms. |

> *Si el grupo es de 3 integrantes (12 minutos):* extender 1 minuto en la demostración de concurrencia con dos ventanas abiertas en vivo (SignalR + HTTP `409 Conflict`) y 1 minuto en el catálogo de Platillos/Categorías con reglas anti-huérfanos.

---

## 2. Cobertura de pruebas automatizadas (`Hotel.Tests`)

La solución incluye **210 pruebas automatizadas con xUnit**, organizadas por capa y responsabilidad:

| Archivo de pruebas | Cobertura principal |
|---|---|
| `DominioYUtilidadesTests.cs` | `CalculadoraTarifas` (temporada alta, Computus de Semana Santa, fin de semana, persona extra, descuento frecuente, IVA), `RangoFechas` (regla `[inicio, fin)`), `Result<T>` y hashing `PBKDF2-SHA256`. |
| `AccesoDatosTests.cs` | `RepositorioAD` (`IQueryable`), `UnidadTrabajoEF`, transacciones `Commit`/`Rollback`, `RowVersion` y traducción de errores relacionales sobre SQLite. |
| `CatalogosYClientesLNTests.cs` | CRUD de `TiposHabitacion`, `Habitaciones` y `Clientes`, prevención de duplicados de documento y reglas anti-destrucción. |
| `ReservacionLNTests.cs` | Prevención de traslapes, capacidad máxima, concurrencia, transiciones de estado, Check-in, Check-out y bloqueo por comandas abiertas. |
| `PagosYRestauranteLNTests.cs` | Pagos parciales, validación de saldo y referencia, bloqueo de efectivo para clientes, categorías/platillos anti-huérfanos y flujo de comandas. |
| `ReportesYSignalRTests.cs` | Los 6 reportes LINQ en origen de datos y aislamiento de grupos en `HotelHub`. |
| `ApiSeguridadIntegrationTests.cs` | Pruebas de integración HTTP con `WebApplicationFactory`: JWT, autorización por rol, aislamiento entre clientes y revocación inmediata al desactivar usuarios. |
| `Unit/HotelApiClientTests.cs` | Serialización, manejo de códigos HTTP (`400`, `401`, `403`, `409`) y resiliencia del cliente HTTP. |
| `Unit/ExportadorReportesTests.cs` | Generación válida de archivos Excel (`.xlsx`), PDFs de reportes y comprobantes/facturas en colones. |
| `Unit/AsistenteSoporteServiceTests.cs` | Reglas de privacidad del chatbot para `Administrador`, `Recepcionista` y `Cliente`, y bloqueo universal de consultas confidenciales. |
| `Unit/WinFormsShellResponsivenessTests.cs` | Pruebas STA de formularios WinForms: redimensionado, HiDPI, sincronización de `RowVersion`, filtros, gráficos y drawer del asistente. |

---

## 3. Lista de verificación frente a la rúbrica (100 puntos)

| Criterio de evaluación | Peso | Evidencia en el proyecto | Estado |
|---|:---:|---|:---:|
| **Arquitectura Limpia** | 15 pts | 5 capas estrictas (`Hotel.Dominio`, `Hotel.LogicaNegocio`, `Hotel.AccesoDatos`, `Hotel.Api`, `Hotel.WindowsForms`) + `Hotel.Utilitario`; UI sin referencias a datos ni dominio. | Completo |
| **SQL Server** | 10 pts | 10 tablas normalizadas en `hotel_db`, PK/FK, `CHECK`, índices únicos y 5 scripts `.sql` en `Database/` (incluyendo menú Playa Conchal de 30 platillos). | Completo |
| **Entity Framework + LINQ** | 20 pts | `HotelContext`, `RepositorioAD<T>` con `IQueryable`, las 7 consultas LINQ requeridas, transacciones `Serializable`, `RowVersion` y documentación `IEnumerable` vs `IQueryable`. | Completo |
| **Windows Forms** | 25 pts | 14 formularios modernos + `PanelAsistenteSoporte`, sistema de diseño en 3 capas (`UiTheme`), mapa visual por colores, matriz de ocupación, `DataGridView`, gráficos, Excel/PDF y consumo exclusivo vía `HttpClient` + `SignalR`. | Completo |
| **Calidad, documentación y presentación** | 30 pts | 210 pruebas xUnit, manejo uniforme con `Result<T>`, ERD, diagrama de arquitectura, decisiones de diseño, manual de usuario v3.0, manual técnico, diagramas de flujo (`.md` y `.pptx` de 6 diapositivas), guía de demo y presentación de clase de 11 diapositivas (`.pptx`). | Completo |
| **Total** | **100 pts** | Todos los entregables integrados dentro de la carpeta del proyecto. | **100%** |
