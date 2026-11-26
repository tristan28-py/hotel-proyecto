# Phase 2 Design Specification — WinForms Frontend, Responsiveness & Role-Isolated Support Chatbot

**Date:** 2026-11-26  
**Branch:** `feat/frontend-winforms`  
**Base Commit:** `5e01ea0` (Phase 1 hardened backend + pre-existing editorial WinForms UI baseline)  
**Target Rubric:** `Segundo Proyecto Programacion III.pdf` (Clean Architecture 15%, SQL Server 10%, EF Core + LINQ 20%, Windows Forms 25%, Quality/Docs 30%)

---

## 1. Goals & User Requirements

1. **Fullscreen-first, bug-free responsive desktop UX:**
   - The application launches maximized (`WindowState = FormWindowState.Maximized`) on both `FrmLogin` and `FrmPrincipal` for maximum comfort.
   - If the user restores, un-maximizes, drags the window title bar to another monitor, or resizes the window down to `MinimumSize` (`900x600` for `FrmLogin`, `960x620` for `FrmPrincipal`), every view, toolbar, chart, grid, and side panel adapts cleanly without overlapping, clipping, blank voids, or `SplitContainer` exceptions.
2. **100% alignment with the PDF rubric and Phase 1 hardened API:**
   - Close every functional and API-contract gap across all 13 WinForms views, `HotelClientModels`, `HotelControllers`, `HotelRealtimeService`, `HotelApiClient`, and `ExportadorReportes`.
   - Preserve the existing editorial coastal-hotel aesthetic (`UiTheme`, `VectorIcons`, `Assets`, `ImagenPlatilloHelper`) and strict Clean Architecture (`Hotel.WindowsForms` references ONLY `Hotel.Utilitario`).
3. **Role-isolated, real-time Support Chatbot (`AsistenteSoporteService` + `PanelAsistenteSoporte`):**
   - Embedded as a collapsible right-hand drawer in `FrmPrincipal`, wired to live `GET /api/reportes/contexto-operativo` and real-time SignalR `EventoOperativoRegistrado` events.
   - Local deterministic Spanish intent engine (zero external API keys, zero cloud cost, works offline against local `Hotel.Api`).
   - **Strict confidentiality & role isolation (defense-in-depth):**
     - **Universal denials (ALL roles):** salaries, boss/owner/manager pay (*"¿cuánto gana el jefe?"*), payroll, passwords, hashes, JWT secrets, or other users' credentials are ALWAYS politely refused.
     - **`Cliente`:** strictly limited to own reservations, own balance/payments, own restaurant orders, own recent activity, and guest navigation (`ExplorarSuites`, `MisReservas`, `Restaurante`). Explicitly denies hotel revenue/earnings, global occupancy/KPIs, other guests' rooms/data, staff/kitchen operations, and user/admin settings — even if `Kpis` were ever non-null in memory.
     - **`Recepcionista`:** front-desk operational context (occupancy, available/cleaning/maintenance/blocked rooms, today's arrivals/departures, active kitchen orders, operational alerts, live hotel event stream, and reporting/front-desk navigation). Explicitly denies user management, admin-only catalog mutations, salaries, and passwords.
     - **`Administrador`:** full operational, financial, and live-event visibility plus quick navigation across all modules, while still enforcing universal confidentiality denials (salaries/passwords).
   - **Live awareness & actionable guidance:** tracks live `EventoOperativoRegistrado` updates (with unread badge when drawer is collapsed), summarizes recent movements on demand, and returns clickable navigation pill buttons that open the target module in `FrmPrincipal`.

---

## 2. Global Constraints

1. **Clean Architecture boundary:** `Hotel.WindowsForms.csproj` MUST reference ONLY `..\Hotel.Utilitario\Hotel.Utilitario.csproj` (zero project or package references to `Hotel.Dominio`, `Hotel.AccesoDatos`, `Hotel.LogicaNegocio`, `Hotel.Api`, Entity Framework Core, or `SqlClient`).
2. **Target frameworks & build hygiene:** `Hotel.WindowsForms` stays `net10.0-windows` (`UseWindowsForms=true`, `Nullable=enable`). `Hotel.Tests` upgrades to `net10.0-windows` (`UseWindowsForms=true`) referencing `Hotel.WindowsForms.csproj` so unit and STA UI tests run inside the single `dotnet test Hotel.Tests` suite. Entire `Hotel.sln` MUST compile with **0 Errors, 0 Warnings**.
3. **No external paid APIs or unapproved scope creep:** The chatbot runs 100% locally over `ContextoOperativoModel` and SignalR `EventoOperativoModel` with zero third-party LLM SDKs or API keys.
4. **Spanish copy & theme consistency:** All user-facing labels, errors, PDF/Excel headers, and chatbot messages use clean Spanish with proper diacritics (`Año`, `Categoría`, `Método`, `Período`, `Habitación`) and reuse `UiTheme` tokens (`FondoPrincipal`, `SuperficieLino`, `SidebarFondo`, `DoradoHotel`, `Primario`, `ColoresEstado`).
5. **GDI & lifecycle hygiene:** All dynamically generated card containers MUST dispose removed controls before repopulating; all SignalR event subscriptions MUST unsubscribe on `FormClosed` and check `IsDisposed || !IsHandleCreated` before `BeginInvoke`; no per-cell `new Font(...)` leaks in `DataGridView` formatting handlers.
6. **Backend error & concurrency surfacing:** Every API call checks `res.Success` and surfaces `res.Message` to the user rather than failing silently; reservation modify, Check-in, and Check-out pass `RowVersion` and display a clear refresh hint on `409 Conflict`.

---

## 3. Architecture Overview

```mermaid
graph LR
    subgraph "Hotel.WindowsForms (net10.0-windows)"
        UI["13 Views (FrmLogin, FrmPrincipal, 11 Modules)"]
        CHATUI["PanelAsistenteSoporte (Right Drawer)"]
        BOT["AsistenteSoporteService (Local Intent + Role Guardrails)"]
        CTRL["MVC Controllers (HotelControllers.cs)"]
        API["HotelApiClient (JWT Bearer)"]
        RT["HotelRealtimeService (SignalR Client)"]
        EXP["ExportadorReportes (ClosedXML + QuestPDF)"]
        THEME["UiTheme + VectorIcons"]
    end

    subgraph "Hotel.Api (HTTP + SignalR)"
        REST["REST Controllers (Auth, Habitaciones, Clientes, Reservaciones, Pagos, Restaurante, Reportes)"]
        HUB["HotelHub (Groups: staff, catalogo, cliente:{id})"]
    end

    UI --> CTRL
    UI --> THEME
    UI --> EXP
    UI --> CHATUI
    CHATUI --> BOT
    CHATUI --> CTRL
    CHATUI --> RT
    CTRL --> API --> REST
    RT --> HUB
```

---

## 4. Component-by-Component Design

### 4.1 Client Models, Controllers, Realtime & Theme Foundation
- **`HotelClientModels.cs`:**
  - Add `byte[]? RowVersion` to `ReservacionModel`, `ModificarReservacionRequestModel`, `CheckInRequestModel`, `CheckOutRequestModel`.
  - Add `decimal PorcentajeIva` to `CotizacionResponseModel`, `string? NumeroFacturaFinal` to `EstadoCuentaModel`, and `int HabitacionesInactivas` to `DashboardKpiModel`.
  - Add 7 models matching `HotelDTOs.cs` verbatim: `ComprobantePagoModel`, `OcupacionDiaResumenModel`, `OcupacionHabitacionResumenModel`, `ReporteOcupacionPeriodoModel`, `EventoOperativoModel`, `AlertaOperativaModel`, `ContextoOperativoModel`.
- **`HotelControllers.cs`:**
  - `HabitacionesMvcController.ListarHabitacionesAsync`: optional `tipoHabitacionId`, `estado`, `capacidadMinima`, `tarifaMin`, `tarifaMax`, `ordenarPor` query params.
  - `HabitacionesMvcController.BuscarDisponiblesAsync`: optional `tarifaMin`, `tarifaMax` query params.
  - `ReservacionesMvcController.BuscarAsync`: optional `int? habitacionId = null`; add `ObtenerComprobanteAsync(int pagoId)` → `GET api/pagos/{pagoId}/comprobante`.
  - `RestauranteMvcController`: add `ActualizarCategoriaAsync` (`PUT api/restaurante/categorias/{id}`), `DesactivarCategoriaAsync` (`DELETE api/restaurante/categorias/{id}`), `ActualizarPlatilloAsync` (`PUT api/restaurante/platillos/{id}`); expand `ListarPedidosAsync` with `fecha`, `clienteId`, `habitacionId`, `desde`, `hasta`.
  - `ReportesMvcController`: add `ObtenerOcupacionPeriodoAsync(DateOnly inicio, DateOnly fin)`, `ObtenerContextoOperativoAsync(int maxEventos = 25)`; expand `ObtenerPlatillosTopAsync(int top = 10, DateOnly? fechaInicio = null, DateOnly? fechaFin = null)`.
- **`HotelRealtimeService.cs` & `HotelApiClient.cs`:**
  - Subscribe `"EventoOperativoRegistrado"` → `public event Action<EventoOperativoModel>? EventoOperativoRegistrado;`.
  - Race-safe `DesconectarAsync()`: capture `var conn = _connection; _connection = null;` before `StopAsync()`/`DisposeAsync()`.
  - `HotelApiClient.ContieneCaracteresInvalidosHeader`: reject `!char.IsAscii(c)` in addition to control/whitespace chars.
- **`UiTheme.cs` & `VectorIcons.cs`:**
  - Add `IconKind.MessageCircle` (chat bubble icon) and `IconKind.Send` (paper-plane/arrow) to `VectorIcons`.
  - Add `UiTheme.EstilizarTabControl(TabControl tab, int anchoTab)` overload so 6-tab reports fit comfortably without crowding, and handle `EstadoOperativoActual` + `Severidad` (`Critica`/`Alerta`/`Info`) in `Grid_EstadoCellPainting`.
  - Add responsive helpers: `UiTheme.ConfigurarBarraFiltros(FlowLayoutPanel flp)` (auto-sizing wrapping toolbar that updates `MaximumSize` with parent width), `UiTheme.LimpiarControlesConDispose(Control contenedor)`, and `UiTheme.AjustarSplitSeguro(SplitContainer split, int distanciaDeseada, int min1, int min2)`.

### 4.2 Fullscreen & Responsive Shell (`FrmLogin`, `FrmPrincipal`)
- **`FrmLogin`:**
  - `FormBorderStyle = FormBorderStyle.Sizable`, `MaximizeBox = true`, `MinimizeBox = true`, `WindowState = FormWindowState.Maximized`, `MinimumSize = new Size(900, 600)`.
  - Dynamic `Resize` handler recalculates `pnlMarca.Width = Math.Clamp((int)(ClientSize.Width * 0.43), 340, 560)`, repositions brand footer relative to `pnlMarca.Height`, invalidates `pnlMarca` (dynamic divider `lineY`), and centers inner auth wrappers (max width `460px`, `AutoScroll = true`) inside `tabLogin` and `tabRegistro`.
  - Guards empty `res.Data.Token` on login/register; resets `lblEstadoApi` and status banner when returning from logout.
- **`FrmPrincipal`:**
  - `WindowState = FormWindowState.Maximized`, `MinimumSize = new Size(960, 620)`.
  - `pnlMenuLateral.AutoScroll = true`; top bar `pnlSuperior` cleanly hosts menu toggle, title (`AutoEllipsis = true`), user/role pill, `"Asistente"` toggle button (with live unread dot/counter), and `"Salir"` button without overlap at `960px` width.
  - `flpAccesos`: `AutoSize = true`, `AutoSizeMode = AutoSizeMode.GrowAndShrink`, `WrapContents = true`, dynamic `MaximumSize` on `pnlDashboard.Resize`.
  - `_tlpInferior`: dynamically grows on tall screens (`Math.Max(300, pnlDashboard.ClientSize.Height - 465)`), falls back to scroll on compact screens.
  - `PnlGraficoDonut_Paint`: renders `Ocupadas`, `Reservadas`, `Disponibles`, `En limpieza`, `Mantenimiento`, plus `Bloqueadas` and `Inactivas` when > 0, with adaptive radius & non-overlapping right legend.
  - `_pnlSuiteDestacada.Resize += (_, _) => _pnlSuiteDestacada.Invalidate();`.
  - Subscribes to `RestauranteActualizado` and `EventoOperativoRegistrado` (and unsubscribes all handlers on `FormClosed`).
  - Hosts collapsible `PanelAsistenteSoporte` docked `Right` with role-aware navigation callback `NavegarAModulo(ModuloDestinoAsistente modulo)`.

### 4.3 Rooms, Room Types, Clients & Users (`FrmHabitaciones`, `FrmTipoHabitacion`, `FrmClientes`, `FrmUsuarios`)
- **`FrmHabitaciones`:**
  - Wrapping `FlowLayoutPanel` filter/sort bar: Tipo (`cboFiltroTipo`), Estado (`cboFiltroEstado`), Capacidad mín. (`numFiltroCapacidad`), Tarifa mín./máx. (`numTarifaMin`/`numTarifaMax`), `chkSoloActivas`, Ordenar por (`cboOrdenarPor`: Número, Piso, Precio ↑, Precio ↓, Estado), and optional date-range availability toggle (`chkFiltrarFechas`, `dtpDispInicio`, `dtpDispFin`) calling `BuscarDisponiblesAsync` or `ListarHabitacionesAsync`.
  - Legend explicitly includes `"Bloqueada"` (`EstadoHabitacionConst.Bloqueada`).
  - Uses `UiTheme.LimpiarControlesConDispose(flpMapa)` before redrawing cards; responsive split with `AutoScroll = true` on editor panel.
- **`FrmTipoHabitacion`:**
  - `Math.Clamp` on `numAdultos`, `numNinos`, `numPrecio` when loading a row; responsive `SplitContainer` + `AutoScroll = true` on form panel; explicit API error dialogs.
- **`FrmClientes`:**
  - Add `Email` column to `dgvClientes`; clear `dgvHistorial` and reset `lblResumenHist` in `Limpiar()`; show `MessageBox` on `ObtenerHistorialAsync` failure; responsive wrapping search bar and `SplitContainer`.
- **`FrmUsuarios`:**
  - Enable `pnlFormulario.AutoScroll = true`; inject/use `ClientesMvcController` to populate `cboCliente` (visible & mandatory whenever `cboRol` is `"Cliente"`, displaying `"NombreCompleto (TipoDoc: NumDoc)"` and filtering/flagging already-linked clients); send `ClienteId` on `CrearUsuarioRequestModel`; display `ClienteId` column in `dgvUsuarios`; surface API load/save errors.

### 4.4 Reservations, Guest Portal & Check-in/Check-out
- **`FrmNuevaReservacion`:**
  - Integrate `MonthCalendar` (`calRangoFechas`, `MaxSelectionCount = 62`) synchronized bidirectionally with `dtpEntrada`/`dtpSalida` using a `_sincronizandoFechas` re-entrancy guard.
  - Add `dtpHoraLlegada` (`Format = Custom`, `CustomFormat = "HH:mm"`, `ShowUpDown = true`, default `15:00`) sent as `HoraLlegadaPactada`.
  - Automatically invalidate/re-run quote when `dtpEntrada`, `dtpSalida`, or `numHuespedes` changes; display dynamic `PorcentajeIva` (`$"IVA ({c.PorcentajeIva * 100m:0.##}%): {c.Impuestos:C2}"`).
  - Cache shared cell `Font` (instead of allocating `new Font(...)` inside cell loop); show error on `ObtenerMatrizAsync` failure; wrapping top filter bars.
- **`FrmEditarReservacion`:**
  - Resizable modal (`FormBorderStyle = Sizable`, `MinimumSize = (560, 520)`), sends `RowVersion = _reserva.RowVersion`, renders dynamic `PorcentajeIva`, shows a clear conflict-reload message on HTTP 409.
- **`FrmPortalHuesped`:**
  - Invalidate/auto-requote when dates or guest count change; show `RecargoPersonasExtra` and dynamic `PorcentajeIva` in quote breakdown; remove duplicate `BuscarSuitesAsync()` call on suite click; `LimpiarControlesConDispose(flpSuites)`; wrapping filter bar.
- **`FrmCheckInOut` + `ExportadorReportes` (Receipts & Invoices):**
  - Wrapping search bar with text search, estado, `dtpDesde`/`dtpHasta` (`ShowCheckBox = true`), and `cboFiltroHabitacion` wired to `ReservacionesMvcController.BuscarAsync(..., habitacionId)`.
  - Default `cboComprobante` to `"Factura"` for Check-out; display `NumeroFacturaFinal` in billing summary when present.
  - Convert bottom detail pane (`pnlPagos`) into a 2-tab `TabControl`:
    1. `Pagos y abonos` (`dgvPagos` + button **"Imprimir comprobante PDF"** calling `ObtenerComprobanteAsync(pagoId)` → `ExportadorReportes.ExportarComprobantePagoPdf`).
    2. `Consumos de restaurante` (`dgvConsumos` displaying `cuenta.Pedidos` with fecha, tipo servicio, estado, subtotal, recargo, total).
  - Send `RowVersion` in `CheckInRequestModel` and `CheckOutRequestModel`; wrap PDF export in `try/catch`; surface all API errors.
  - Update `ExportadorReportes.ExportarFacturaCheckOutPdf` to print `NumeroFacturaFinal` (if present) and restaurant consumption breakdown (`cuenta.Pedidos`); add `ExportadorReportes.ExportarComprobantePagoPdf(string rutaArchivo, ComprobantePagoModel comprobante)`.

### 4.5 Restaurant & Dishes (`FrmPlatillos`, `FrmRestauranteHuespedes`)
- **`FrmPlatillos`:**
  - Left side becomes a 2-tab `TabControl`:
    - Tab 1 (`Platillos`): existing grid + `Activo` column, form exposes `chkActivo` and `txtImagenUrl`, uses `ActualizarPlatilloAsync` (PUT) when editing existing dish and `GuardarPlatilloAsync` (POST) when creating, `Math.Clamp` on `numPrecio`/`numTiempo`.
    - Tab 2 (`Categorías`): `dgvCategorias` + editor (`Nombre`, `Descripción`, `Activo`, buttons `Nueva`, `Guardar`, `Desactivar`) wired to `GuardarCategoriaAsync`, `ActualizarCategoriaAsync`, and `DesactivarCategoriaAsync` (cleanly displaying backend HTTP 409 anti-orphan message if active dishes still belong to the category).
  - Responsive layout and explicit error display.
- **`FrmRestauranteHuespedes`:**
  - Add `dtpFechaHoraDeseada` (`Format = Custom`, `CustomFormat = "dd/MM/yyyy HH:mm"`, default `DateTime.Now.AddMinutes(20)`, restored on edit from `pedido.FechaHoraDeseada.ToLocalTime()`, sent as `.ToUniversalTime()`).
  - Add comanda filter bar (`cboFiltroEstadoCmd`, `dtpCmdDesde`/`dtpCmdHasta` with `ShowCheckBox = true`, plus `cboFiltroHabCmd` for staff) wired to expanded `ListarPedidosAsync`.
  - Add `MessageBoxButtons.YesNo` confirmation before `CancelarPedidoAsync`.
  - Wire `cboEstadiaActiva.SelectedIndexChanged` and pass `clienteId` for `Cliente` role; use `LimpiarControlesConDispose(flpMenu)`; responsive `SplitContainer` for right-side order builder + comandas list.

### 4.6 Reports & Exports (`FrmReportesOcupacion`, `ExportadorReportes`)
- **6 report tabs (100% PDF rubric coverage):**
  1. `Ocupación por período` (`ObtenerOcupacionPeriodoAsync(inicio, fin)` — KPI summary strip + nested daily breakdown `ResumenPorDia` and per-room breakdown `DetallePorHabitacion`).
  2. `Ocupación mensual` (`ObtenerOcupacionMensualAsync(anio)`).
  3. `Ingresos y pagos` (`ObtenerIngresosAsync(inicio, fin)`).
  4. `Platillos más solicitados` (`ObtenerPlatillosTopAsync(10, inicio, fin)` — now filtered by date range!).
  5. `Reservaciones por estado` (`ReservacionesMvcController.BuscarAsync(estado: ..., desde: inicio, hasta: fin)`).
  6. `Pedidos de restaurante` (`RestauranteMvcController.ListarPedidosAsync(estado: ..., desde: inicio, hasta: fin)`).
- Responsive wrapping filter bar (`Anio`, `Desde`, `Hasta`, `Estado reserva`, `Estado pedido`, `Generar`, `Excel`, `PDF`), adaptive tab width (`EstilizarTabControl(tabReportes, 165)`), tab-aware chart rendering in `pnlGrafico` with `Resize -> Invalidate()`, `try/catch` on exports, corrected Spanish accents (`Año`, `Método`, `Período`), and explicit API error reporting.
- Extend `ExportadorReportes.ExportarExcel` and `ExportadorReportes.ExportarPdf` with optional parameters (backward-compatible defaults) for `ReporteOcupacionPeriodoModel?`, `List<ReservacionModel>?`, and `List<PedidoRestauranteModel>?` so all 6 reports export cleanly to multi-sheet Excel and structured PDF.

### 4.7 Role-Isolated Support Chatbot (`AsistenteSoporteService` + `PanelAsistenteSoporte`)
- **Pure Service (`Hotel.WindowsForms/Services/AsistenteSoporteService.cs`):**
  - `public enum ModuloDestinoAsistente { Ninguno, Dashboard, ExplorarSuites, MisReservas, Habitaciones, TiposHabitacion, NuevaReserva, CheckInOut, Clientes, Restaurante, Platillos, Reportes, Usuarios }`
  - `public sealed record AccionAsistente(string Etiqueta, ModuloDestinoAsistente Modulo);`
  - `public sealed record RespuestaAsistente(string Texto, bool BloqueadoPorSeguridad, List<AccionAsistente> Acciones);`
  - `public class AsistenteSoporteService`:
    - `public List<string> ObtenerSugerenciasRapidas(string rol)` — role-tailored quick prompt chips.
    - `public RespuestaAsistente GenerarBienvenida(string rol, string nombreUsuario, ContextoOperativoModel? contexto)` — concise role-aware greeting + alerts/summary.
    - `public bool EventoVisibleParaRol(string rol, int? clienteId, EventoOperativoModel evento)` — enforces `Cliente` sees ONLY events with `evento.ClienteId == clienteId` (and non-null).
    - `public RespuestaAsistente Responder(string pregunta, string rol, int? clienteId, ContextoOperativoModel? contexto, IReadOnlyList<EventoOperativoModel>? eventosEnVivo = null)` — normalizes input, runs strict security/role guardrails BEFORE any data lookup, then resolves intent (occupancy, arrivals/departures, cleaning/maintenance/blocked, kitchen/orders, revenue [staff only], guest reservations/balance/orders, live activity feed, operational alerts, help/navigation) and returns `RespuestaAsistente` with ONLY role-authorized `AccionAsistente` items.
- **UI Panel (`Hotel.WindowsForms/Views/PanelAsistenteSoporte.cs`):**
  - `UserControl` styled with `UiTheme` (Arena/Lino/Ciprés/Dorado), header with role badge & refresh/close buttons, compact live-activity strip, scrollable chat conversation panel with distinct user vs assistant bubbles + clickable action pills, quick-prompt chips, and input bar (`TextBox` + `Enter` key + Send button).
  - Events: `event Action<ModuloDestinoAsistente>? NavegacionSolicitada`, `event Action? CerrarSolicitado`, `event Action<int>? EventosSinLeerCambiados`.
  - Methods: `InicializarAsync()`, `RecargarContextoAsync()`, `RegistrarEventoEnVivo(EventoOperativoModel evento)`, `MarcarComoLeido()`.

---

## 5. Verification Strategy

1. **Automated xUnit suite (`Hotel.Tests`, `net10.0-windows`):**
   - All 95 existing backend unit & integration tests continue to pass untouched.
   - New `HotelApiClientTests` (non-ASCII token rejection, URL normalization, safe `DesconectarAsync`).
   - New `AsistenteSoporteServiceTests` (universal confidentiality denials for salaries/boss pay/passwords across all 3 roles; `Cliente` denial of hotel income/KPIs/other guests/users even if `Kpis` non-null; `Recepcionista` denial of user management; authorized queries & navigation buttons per role; `EventoVisibleParaRol` isolation).
   - New `ExportadorReportesTests` (generates valid non-empty `.xlsx` and `.pdf` files for all 6 reports, payment receipt PDF, and checkout invoice PDF with restaurant breakdown, including empty collections).
   - New `WinFormsResponsivenessTests` (STA thread tests instantiating `FrmLogin` and `FrmPrincipal`, verifying `WindowState == Maximized`, resizing down to `MinimumSize` and back to `1920x1080`, toggling `PanelAsistenteSoporte`, and verifying zero unhandled exceptions and zero child clipping/negative bounds).
2. **Clean Architecture & Solution Hygiene:**
   - Verify `Hotel.WindowsForms.csproj` has zero forbidden references.
   - `dotnet build Hotel.sln -v minimal` → `0 Errors, 0 Warnings`.
   - `dotnet test Hotel.Tests` → 100% pass.
3. **Live Smoke Verification against local `hotel_db`:**
   - Boot `Hotel.Api` on `http://localhost:5295`, exercise live `GET /api/reportes/contexto-operativo`, `GET /api/reportes/ocupacion-periodo`, `GET /api/pagos/{id}/comprobante`, and SignalR `HotelHub` connection for `admin`, `recepcion`, and `cliente` using the actual `HotelAppContext` / MVC controllers from `Hotel.WindowsForms`.
