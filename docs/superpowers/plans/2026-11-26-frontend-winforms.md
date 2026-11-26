# Phase 2 WinForms Frontend, Responsiveness & Role-Isolated Support Chatbot Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Deliver a fullscreen-first, smoothly resizable Windows Forms client covering 100% of the PDF rubric and Phase 1 API contracts, featuring a real-time, role-isolated support chatbot drawer with strict confidentiality guardrails.

**Architecture:** `Hotel.WindowsForms` stays strictly decoupled from data/business layers (referencing only `Hotel.Utilitario` and communicating exclusively via `HotelApiClient` JWT REST calls and `HotelRealtimeService` SignalR events). A pure, UI-independent `AsistenteSoporteService` evaluates role-scoped guardrails and Spanish intents over `ContextoOperativoModel` + live `EventoOperativoModel` events, driving a collapsible `PanelAsistenteSoporte` drawer docked inside `FrmPrincipal`. All 13 forms adopt wrapping `FlowLayoutPanel` filter toolbars, scrollable editor panes, safe `SplitContainer` resizing, and `Dispose`-safe dynamic card rendering.

**Architecture Diagram:**

```mermaid
graph TD
    subgraph "Hotel.WindowsForms (net10.0-windows)"
        LOGIN["FrmLogin (Maximized + Resizable)"]
        MAIN["FrmPrincipal (Maximized + Resizable Shell)"]
        VIEWS["11 Child Views (Wrapping Toolbars + Safe Splits)"]
        DRAWER["PanelAsistenteSoporte (Right Drawer)"]
        BOT["AsistenteSoporteService (Role Guardrails + Intent Engine)"]
        THEME["UiTheme + VectorIcons"]
        EXP["ExportadorReportes (ClosedXML + QuestPDF)"]
        CTRL["HotelControllers (MVC Facades)"]
        API["HotelApiClient (JWT)"]
        RT["HotelRealtimeService (SignalR)"]
    end

    subgraph "Hotel.Tests (net10.0-windows)"
        TESTS["xUnit: Backend (95) + Client/Chatbot/Export/STA Resize Tests"]
    end

    LOGIN --> CTRL
    MAIN --> VIEWS
    MAIN --> DRAWER
    VIEWS --> CTRL
    VIEWS --> EXP
    VIEWS --> THEME
    DRAWER --> BOT
    DRAWER --> CTRL
    DRAWER --> RT
    CTRL --> API
    TESTS --> BOT
    TESTS --> API
    TESTS --> EXP
    TESTS --> LOGIN
    TESTS --> MAIN
```

**Tech Stack:** C# / .NET 10 (`net10.0-windows`, Windows Forms), `Microsoft.AspNetCore.SignalR.Client` 10.0.15, `ClosedXML` 0.105.0, `QuestPDF` 2025.12.3, xUnit 2.9.3.

**Spec:** [2026-11-26-frontend-winforms-design.md](file:///c:/Users/csoli/OneDrive/Escritorio/HotelProyecto/docs/superpowers/specs/2026-11-26-frontend-winforms-design.md)

## Global Constraints

- `Hotel.WindowsForms.csproj` MUST reference ONLY `..\Hotel.Utilitario\Hotel.Utilitario.csproj` (zero references to `Hotel.Dominio`, `Hotel.AccesoDatos`, `Hotel.LogicaNegocio`, `Hotel.Api`, EF Core, or `SqlClient`).
- Entire `Hotel.sln` MUST compile with `0 Errors, 0 Warnings` (`dotnet build Hotel.sln -v minimal`) and all tests MUST pass (`dotnet test Hotel.Tests`).
- Zero external paid LLM APIs or API keys: the support chatbot operates 100% locally over `ContextoOperativoModel` and SignalR `EventoOperativoModel`.
- All UI copy, headers, errors, PDF/Excel titles, and chatbot responses MUST use natural Spanish with proper diacritics (`Año`, `Categoría`, `Método`, `Período`, `Habitación`) and preserve `UiTheme` editorial colors/typography.
- Every dynamic card container MUST dispose removed controls via `UiTheme.LimpiarControlesConDispose`; every SignalR handler MUST unsubscribe on `FormClosed` and guard `IsDisposed || !IsHandleCreated` before `BeginInvoke`; no per-cell `new Font(...)` leaks in `DataGridView` formatting loops.
- Every API mutation/fetch MUST check `res.Success` and display `res.Message` on failure; reservation modify, Check-in, and Check-out MUST transmit `RowVersion` and display a clear refresh notice on HTTP 409.
- PowerShell 5.1 shell: never use `&&` in commands — chain with `; if ($LASTEXITCODE -eq 0) { ... }`.

## Review Focus

1. **Un-maximizing and resizing `FrmLogin` or `FrmPrincipal` down to `MinimumSize` (`900x600` / `960x620`) with `PanelAsistenteSoporte` open or child forms embedded (`SplitContainer` `SplitterDistance` out-of-range exception or clipped controls).** → Pinned by STA resize stress tests in Task 2 and Task 7.
2. **Adversarial/phrasing variants to `AsistenteSoporteService` from `Cliente` (accents, uppercase, synonyms like `"¿cuánto gana el jefe?"`, `"ingresos del hotel"`, `"¿quién está en la 202?"`, even when `ContextoOperativoModel.Kpis` is artificially non-null).** → Pinned by `AsistenteSoporteServiceTests` in Task 7.
3. **Cross-user session teardown / non-ASCII token / SignalR disconnect race (`FrmPrincipal` logout → `FrmLogin` → login as another role).** → Pinned by `HotelApiClientTests` in Task 1 and `FrmLogin` reset / `FrmPrincipal` unsubscribe checks in Task 2.
4. **Backend business errors (`400`/`403`/`409`, e.g., deactivating a category with dishes, `RowVersion` concurrency conflict) or out-of-range `NumericUpDown` / empty export datasets crashing the UI.** → Pinned by `ExportadorReportesTests` (including empty inputs) in Task 4 & Task 6, `Math.Clamp` guards in Tasks 3 & 5, and `RowVersion` round-trip in Task 4.
5. **Stale quote after changing dates/guests (`FrmNuevaReservacion`, `FrmPortalHuesped`) or infinite recursion between `MonthCalendar` and `DateTimePicker`.** → Pinned by `_sincronizandoFechas` re-entrancy guard and automatic quote invalidation/requote in Task 4.

---

### Task 1: Client Models, MVC Controllers, Realtime, Theme Helpers & WinForms Test Harness

**Files:**
- Modify: [Hotel.Tests.csproj](file:///c:/Users/csoli/OneDrive/Escritorio/HotelProyecto/Hotel.Tests/Hotel.Tests.csproj)
- Modify: [HotelClientModels.cs](file:///c:/Users/csoli/OneDrive/Escritorio/HotelProyecto/Hotel.WindowsForms/Models/HotelClientModels.cs)
- Modify: [HotelControllers.cs](file:///c:/Users/csoli/OneDrive/Escritorio/HotelProyecto/Hotel.WindowsForms/Controllers/HotelControllers.cs)
- Modify: [HotelRealtimeService.cs](file:///c:/Users/csoli/OneDrive/Escritorio/HotelProyecto/Hotel.WindowsForms/Services/HotelRealtimeService.cs)
- Modify: [HotelApiClient.cs](file:///c:/Users/csoli/OneDrive/Escritorio/HotelProyecto/Hotel.WindowsForms/Services/HotelApiClient.cs)
- Modify: [UiTheme.cs](file:///c:/Users/csoli/OneDrive/Escritorio/HotelProyecto/Hotel.WindowsForms/Helpers/UiTheme.cs)
- Modify: [VectorIcons.cs](file:///c:/Users/csoli/OneDrive/Escritorio/HotelProyecto/Hotel.WindowsForms/Helpers/VectorIcons.cs)
- Create: `Hotel.Tests/Unit/HotelApiClientTests.cs`

**Interfaces:**
- Consumes: `Hotel.Utilitario.Result<T>`, existing API routes in `Hotel.Api/Controllers/*.cs`, DTO schema in `Hotel.Dominio/EntidadesTipadas/HotelDTOs.cs`.
- Produces:
  - Models: `ReservacionModel.RowVersion`, `ModificarReservacionRequestModel.RowVersion`, `CheckInRequestModel.RowVersion`, `CheckOutRequestModel.RowVersion`, `CotizacionResponseModel.PorcentajeIva`, `EstadoCuentaModel.NumeroFacturaFinal`, `DashboardKpiModel.HabitacionesInactivas`, `ComprobantePagoModel`, `OcupacionDiaResumenModel`, `OcupacionHabitacionResumenModel`, `ReporteOcupacionPeriodoModel`, `EventoOperativoModel`, `AlertaOperativaModel`, `ContextoOperativoModel`.
  - Controllers:
    - `HabitacionesMvcController.ListarHabitacionesAsync(bool soloActivas = false, int? tipoHabitacionId = null, string? estado = null, int? capacidadMinima = null, decimal? tarifaMin = null, decimal? tarifaMax = null, string? ordenarPor = null)`
    - `HabitacionesMvcController.BuscarDisponiblesAsync(DateOnly inicio, DateOnly fin, int huespedes, int? tipoId = null, decimal? tarifaMin = null, decimal? tarifaMax = null)`
    - `ReservacionesMvcController.BuscarAsync(string? buscar = null, string? estado = null, DateOnly? desde = null, DateOnly? hasta = null, int? clienteId = null, int? habitacionId = null)`
    - `ReservacionesMvcController.ObtenerComprobanteAsync(int pagoId)`
    - `RestauranteMvcController.ActualizarCategoriaAsync(CategoriaPlatilloModel dto)`
    - `RestauranteMvcController.DesactivarCategoriaAsync(int id)`
    - `RestauranteMvcController.ActualizarPlatilloAsync(PlatilloModel dto)`
    - `RestauranteMvcController.ListarPedidosAsync(int? reservacionId = null, string? estado = null, DateOnly? fecha = null, int? clienteId = null, int? habitacionId = null, DateOnly? desde = null, DateOnly? hasta = null)`
    - `ReportesMvcController.ObtenerOcupacionPeriodoAsync(DateOnly inicio, DateOnly fin)`
    - `ReportesMvcController.ObtenerContextoOperativoAsync(int maxEventos = 25)`
    - `ReportesMvcController.ObtenerPlatillosTopAsync(int top = 10, DateOnly? fechaInicio = null, DateOnly? fechaFin = null)`
  - Realtime: `HotelRealtimeService.EventoOperativoRegistrado` (`event Action<EventoOperativoModel>?`).
  - Theme/Icons: `IconKind.MessageCircle`, `IconKind.Send`, `UiTheme.EstilizarTabControl(TabControl tab, int anchoTab)`, `UiTheme.ConfigurarBarraFiltros(FlowLayoutPanel flp)`, `UiTheme.LimpiarControlesConDispose(Control contenedor)`, `UiTheme.AjustarSplitSeguro(SplitContainer split, int distanciaDeseada, int min1, int min2)`.

- [ ] **Step 1: Upgrade `Hotel.Tests.csproj` to `net10.0-windows` with WinForms project reference**

Set `<TargetFramework>net10.0-windows</TargetFramework>`, `<UseWindowsForms>true</UseWindowsForms>`, and add `<ProjectReference Include="..\Hotel.WindowsForms\Hotel.WindowsForms.csproj" />` in `Hotel.Tests/Hotel.Tests.csproj`. Keep `Hotel.WindowsForms.csproj` referencing ONLY `Hotel.Utilitario.csproj`.

- [ ] **Step 2: Write failing tests in `Hotel.Tests/Unit/HotelApiClientTests.cs`**

Create xUnit tests verifying:
1. `HotelApiClient_EstablecerToken_RechazaCaracteresNoAsciiYControl` — calling `EstablecerToken("abcñdef")` or `EstablecerToken("abc\r\ndef")` does NOT send an `Authorization` header (verified via a fake `HttpMessageHandler` or checking `HotelApiClient` behavior with invalid base URL / local listener or internal testability seam; alternatively verify `HotelApiClient.EsTokenValidoParaHeader(string? token)` returns `false` for `"abcñ"`, `"a\r\nb"`, `"a b"`, `""`, `null` and `true` for `"eyJhbGciOiJIUzI1NiJ9.payload.sig"`).
2. `HotelApiClient_BaseUrl_NormalizaYValida` — invalid URL falls back to `"http://localhost:5295"`, valid `"http://127.0.0.1:5295/"` trims trailing slash.
3. `HotelRealtimeService_DesconectarSinConexion_NoLanzaExcepcion` — calling `DesconectarAsync()` repeatedly completes cleanly and exposes `EventoOperativoRegistrado` event.
4. `HotelClientModels_DeserializaContratosFase1` — deserializing JSON for `ContextoOperativoModel`, `ReporteOcupacionPeriodoModel`, `ComprobantePagoModel`, `ReservacionModel` (with Base64 `RowVersion`), `CotizacionResponseModel` (with `PorcentajeIva`), `EstadoCuentaModel` (with `NumeroFacturaFinal`), and `DashboardKpiModel` (with `HabitacionesInactivas`) preserves every property.
5. `UiTheme_AjustarSplitSeguro_NuncaLanzaExcepcionConAnchoPequeno` — on an STA thread, creates a `SplitContainer` resized down to `Width = 200`, calls `UiTheme.AjustarSplitSeguro(split, 420, 260, 260)`, and asserts no exception is thrown and `SplitterDistance` stays within valid bounds.

- [ ] **Step 3: Run the new tests to verify they fail**

Run: `dotnet test Hotel.Tests --filter "FullyQualifiedName~HotelApiClientTests" --nologo`
Expected: FAIL (missing new models/methods/helpers).

- [ ] **Step 4: Implement models, controllers, realtime, API client guard, icons, and `UiTheme` helpers**

1. Update `Hotel.WindowsForms/Models/HotelClientModels.cs` with the exact missing fields and 7 new DTO models matching `Hotel.Dominio/EntidadesTipadas/HotelDTOs.cs` verbatim (use `List<ReservacionModel>` / `List<PedidoRestauranteModel>` / `PagoModel` where the server DTOs use `ETReservacion` / `ETPedidoRestaurante` / `ETPago`).
2. Update `Hotel.WindowsForms/Controllers/HotelControllers.cs`:
   - Add all query-string parameters (using `CultureInfo.InvariantCulture` for decimal query parameters like `tarifaMin`/`tarifaMax` so Spanish locale commas NEVER break query parsing!) and new methods listed in `Interfaces`.
   - Keep `SesionActual` setter `private set` (only mutated via `IniciarSesion`/`CerrarSesion`).
3. Update `Hotel.WindowsForms/Services/HotelRealtimeService.cs`:
   - Subscribe `_connection.On<EventoOperativoModel>("EventoOperativoRegistrado", ev => { if (ev != null) EventoOperativoRegistrado?.Invoke(ev); });`.
   - Make `DesconectarAsync()` capture `var conn = _connection; _connection = null;` before `StopAsync()`/`DisposeAsync()`.
4. Update `Hotel.WindowsForms/Services/HotelApiClient.cs`:
   - Expose `internal static bool EsTokenValidoParaHeader(string? token)` (with `[assembly: InternalsVisibleTo("Hotel.Tests")]` or `public static bool EsTokenValidoParaHeader(string? token)`) rejecting whitespace, control chars, AND `!char.IsAscii(c)`, and call it from `EstablecerToken`.
5. Update `Hotel.WindowsForms/Helpers/VectorIcons.cs`:
   - Add `IconKind.MessageCircle` and `IconKind.Send` and draw clean crisp vector paths matching the existing `16u` coordinate grid.
6. Update `Hotel.WindowsForms/Helpers/UiTheme.cs`:
   - Add `EstilizarTabControl(TabControl tab, int anchoTab)` (existing 1-arg delegates with `206`).
   - Update `Grid_EstadoCellPainting` to recognize `"EstadoOperativoActual"` and `"Severidad"` (and map `"Critica"`, `"Alerta"`, `"Info"`, `"Bloqueada"`, `"Inactiva"` in `ColoresEstado` / `EtiquetaEstadoLegible`).
   - Add `ConfigurarBarraFiltros(FlowLayoutPanel flp)` (sets `Dock = DockStyle.Top`, `AutoSize = true`, `AutoSizeMode = AutoSizeMode.GrowAndShrink`, `WrapContents = true`, `FlowDirection = FlowDirection.LeftToRight`, `Padding`, and hooks parent `Resize` to update `flp.MaximumSize = new Size(Math.Max(200, parent.ClientSize.Width - parent.Padding.Horizontal), 0)`).
   - Add `LimpiarControlesConDispose(Control contenedor)` (suspends layout, captures array of child controls, clears collection, disposes each control, resumes layout).
   - Add `AjustarSplitSeguro(SplitContainer split, int distanciaDeseada, int min1, int min2)` (computes available span for horizontal/vertical orientation, dynamically clamps `Panel1MinSize`/`Panel2MinSize` when container is smaller than `min1 + min2 + SplitterWidth`, then sets clamped `SplitterDistance`).

- [ ] **Step 5: Run full test suite & build**

Run: `dotnet build Hotel.sln -v minimal --nologo; if ($LASTEXITCODE -eq 0) { dotnet test Hotel.Tests --nologo }`
Expected: `0 Errors, 0 Warnings`, all existing 95 + new Task 1 tests PASS.

- [ ] **Step 6: Commit Task 1**

```powershell
git add Hotel.Tests/Hotel.Tests.csproj Hotel.Tests/Unit/HotelApiClientTests.cs Hotel.WindowsForms/Models/HotelClientModels.cs Hotel.WindowsForms/Controllers/HotelControllers.cs Hotel.WindowsForms/Services/HotelRealtimeService.cs Hotel.WindowsForms/Services/HotelApiClient.cs Hotel.WindowsForms/Helpers/UiTheme.cs Hotel.WindowsForms/Helpers/VectorIcons.cs
git commit -m "feat(winforms): align client models, controllers, realtime events, theme helpers and test harness"
```

---

### Task 2: Fullscreen-First & Responsive Application Shell (`FrmLogin` & `FrmPrincipal`)

**Files:**
- Modify: [FrmLogin.Designer.cs](file:///c:/Users/csoli/OneDrive/Escritorio/HotelProyecto/Hotel.WindowsForms/Views/FrmLogin.Designer.cs)
- Modify: [FrmLogin.cs](file:///c:/Users/csoli/OneDrive/Escritorio/HotelProyecto/Hotel.WindowsForms/Views/FrmLogin.cs)
- Modify: [FrmPrincipal.Designer.cs](file:///c:/Users/csoli/OneDrive/Escritorio/HotelProyecto/Hotel.WindowsForms/Views/FrmPrincipal.Designer.cs)
- Modify: [FrmPrincipal.cs](file:///c:/Users/csoli/OneDrive/Escritorio/HotelProyecto/Hotel.WindowsForms/Views/FrmPrincipal.cs)
- Create: `Hotel.Tests/Unit/WinFormsShellResponsivenessTests.cs`

**Interfaces:**
- Consumes: `HotelAppContext`, `UiTheme`, `VectorIcons`, `DashboardKpiModel.HabitacionesInactivas`, `HotelRealtimeService.EventoOperativoRegistrado`.
- Produces:
  - `FrmLogin` starts maximized (`WindowState = FormWindowState.Maximized`), `FormBorderStyle = Sizable`, `MaximizeBox = true`, `MinimumSize = new Size(900, 600)`, proportional `pnlMarca`, centered scrollable `tabLogin`/`tabRegistro`.
  - `FrmPrincipal` starts maximized (`WindowState = FormWindowState.Maximized`), `MinimumSize = new Size(960, 620)`, exposes `internal void AbrirModuloPorNombre(string claveModulo)` (or enum hook ready for Task 7's chatbot) and right-side host slot + `"Asistente"` toggle button in `pnlSuperior` (wired to placeholder/hidden until Task 7 attaches `PanelAsistenteSoporte`, or cleanly toggled once Task 7 connects it).

- [ ] **Step 1: Write failing STA responsiveness tests in `Hotel.Tests/Unit/WinFormsShellResponsivenessTests.cs`**

Create xUnit tests running on an STA thread (`Thread` with `ApartmentState.STA`) that verify:
1. `FrmLogin_IniciaMaximizadoYSeAdaptaAlRedimensionar` — instantiates `FrmLogin`, creates its handle, asserts `WindowState == FormWindowState.Maximized`, `FormBorderStyle == FormBorderStyle.Sizable`, `MaximizeBox == true`, `MinimumSize == new Size(900, 600)`; then switches to `FormWindowState.Normal`, resizes to `(900, 600)`, `(1280, 720)`, and `(1920, 1080)`, forcing layout without exceptions, and asserts `pnlMarca` width stays within `[340, 560]` and auth tab container remains visible with positive bounds.
2. `FrmPrincipal_IniciaMaximizadoYSeAdaptaAlRedimensionar` — instantiates `FrmPrincipal(new HotelAppContext("http://localhost:5295"))`, asserts `WindowState == FormWindowState.Maximized`, `MinimumSize == new Size(960, 620)`, switches to `Normal`, resizes to `(960, 620)`, `(1366, 768)`, `(1920, 1080)` forcing `PerformLayout()`, asserting zero exceptions, `pnlMenuLateral.AutoScroll == true`, `flpAccesos.AutoSize == true`, and `_tlpInferior` grows taller at `1080` than at `620`.

- [ ] **Step 2: Run the new tests to verify they fail**

Run: `dotnet test Hotel.Tests --filter "FullyQualifiedName~WinFormsShellResponsivenessTests" --nologo`
Expected: FAIL (`FrmLogin` is `FixedSingle`/`Normal`, `FrmPrincipal` is `Normal`/`1180x700`).

- [ ] **Step 3: Refactor `FrmLogin` for fullscreen launch and smooth responsive resizing**

In `FrmLogin.Designer.cs` and `FrmLogin.cs`:
- Set `FormBorderStyle = FormBorderStyle.Sizable`, `MaximizeBox = true`, `MinimizeBox = true`, `WindowState = FormWindowState.Maximized`, `MinimumSize = new Size(900, 600)`.
- Refactor `pnlMarca` paint/layout: compute `lineY = Math.Max(310, pnlMarca.Height - 110)` dynamically and anchor the lower brand/demo labels relative to `pnlMarca.Height` on `Resize` so nothing overlaps on short windows or floats mid-screen on 1080p.
- Wrap `tabLogin` and `tabRegistro` inner controls inside centered container panels (width `Math.Min(460, tab.ClientSize.Width - 48)`) with `tabLogin.AutoScroll = true` and `tabRegistro.AutoScroll = true`, recentering on `Resize`.
- On `FrmLogin.Resize`, set `pnlMarca.Width = Math.Clamp((int)(ClientSize.Width * 0.43), 340, 560)` and invalidate `pnlMarca`.
- Guard empty `res.Data.Token` in `btnIngresar_Click` and `btnRegistrar_Click` (show error instead of opening `FrmPrincipal`).
- When `FrmPrincipal` closes on logout, reset `lblEstadoApi` and clear password/status messages before showing `FrmLogin` again.

- [ ] **Step 4: Refactor `FrmPrincipal` for fullscreen launch, adaptive dashboard, and realtime hygiene**

In `FrmPrincipal.Designer.cs` and `FrmPrincipal.cs`:
- Set `WindowState = FormWindowState.Maximized`, `MinimumSize = new Size(960, 620)`.
- Set `pnlMenuLateral.AutoScroll = true`.
- Make `pnlSuperior` responsive: `lblTituloApp.AutoEllipsis = true`, right-align user badge + `"Salir"` cleanly on `pnlSuperior.Resize` so controls never collide at `960px` width.
- Set `flpAccesos.AutoSize = true`, `flpAccesos.AutoSizeMode = AutoSizeMode.GrowAndShrink`, `flpAccesos.WrapContents = true`, and update `flpAccesos.MaximumSize` + `_tlpInferior.Height = Math.Max(300, pnlDashboard.ClientSize.Height - 465)` inside `pnlDashboard.Resize` (guarded with `SuspendLayout`/`ResumeLayout`).
- Update `PnlGraficoDonut_Paint` so donut diameter and right-side legend scale gracefully without text/value collisions, and include `HabitacionesBloqueadas` and `HabitacionesInactivas` slices when `> 0`.
- Hook `_pnlSuiteDestacada.Resize += (_, _) => _pnlSuiteDestacada.Invalidate();`.
- Subscribe `_app.Realtime.RestauranteActualizado += OnDashboardRealtime;` and unsubscribe ALL Realtime handlers in `OnFormClosed` (`EstadoConexionCambiado`, `DashboardActualizado`, `ReservacionesActualizadas`, `HabitacionesActualizadas`, `RestauranteActualizado`).
- Ensure `AbrirFormularioHijo` sets `frm.Dock = DockStyle.Fill`, disposes previous `_formularioActivo`, and re-triggers `PerformLayout()` cleanly.

- [ ] **Step 5: Run tests & build**

Run: `dotnet build Hotel.sln -v minimal --nologo; if ($LASTEXITCODE -eq 0) { dotnet test Hotel.Tests --nologo }`
Expected: `0 Errors, 0 Warnings`, all tests PASS.

- [ ] **Step 6: Commit Task 2**

```powershell
git add Hotel.WindowsForms/Views/FrmLogin.cs Hotel.WindowsForms/Views/FrmLogin.Designer.cs Hotel.WindowsForms/Views/FrmPrincipal.cs Hotel.WindowsForms/Views/FrmPrincipal.Designer.cs Hotel.Tests/Unit/WinFormsShellResponsivenessTests.cs
git commit -m "feat(winforms): launch maximized and make FrmLogin and FrmPrincipal fully responsive"
```

---

### Task 3: Rooms, Room Types, Clients & Users Modules

**Files:**
- Modify: [FrmHabitaciones.Designer.cs](file:///c:/Users/csoli/OneDrive/Escritorio/HotelProyecto/Hotel.WindowsForms/Views/FrmHabitaciones.Designer.cs)
- Modify: [FrmHabitaciones.cs](file:///c:/Users/csoli/OneDrive/Escritorio/HotelProyecto/Hotel.WindowsForms/Views/FrmHabitaciones.cs)
- Modify: [FrmTipoHabitacion.Designer.cs](file:///c:/Users/csoli/OneDrive/Escritorio/HotelProyecto/Hotel.WindowsForms/Views/FrmTipoHabitacion.Designer.cs)
- Modify: [FrmTipoHabitacion.cs](file:///c:/Users/csoli/OneDrive/Escritorio/HotelProyecto/Hotel.WindowsForms/Views/FrmTipoHabitacion.cs)
- Modify: [FrmClientes.Designer.cs](file:///c:/Users/csoli/OneDrive/Escritorio/HotelProyecto/Hotel.WindowsForms/Views/FrmClientes.Designer.cs)
- Modify: [FrmClientes.cs](file:///c:/Users/csoli/OneDrive/Escritorio/HotelProyecto/Hotel.WindowsForms/Views/FrmClientes.cs)
- Modify: [FrmUsuarios.Designer.cs](file:///c:/Users/csoli/OneDrive/Escritorio/HotelProyecto/Hotel.WindowsForms/Views/FrmUsuarios.Designer.cs)
- Modify: [FrmUsuarios.cs](file:///c:/Users/csoli/OneDrive/Escritorio/HotelProyecto/Hotel.WindowsForms/Views/FrmUsuarios.cs)
- Modify: `Hotel.Tests/Unit/WinFormsShellResponsivenessTests.cs`

**Interfaces:**
- Consumes: `HabitacionesMvcController.ListarHabitacionesAsync(...)`, `HabitacionesMvcController.BuscarDisponiblesAsync(...)`, `ClientesMvcController`, `AuthMvcController`, `UiTheme.ConfigurarBarraFiltros`, `UiTheme.LimpiarControlesConDispose`, `UiTheme.AjustarSplitSeguro`.
- Produces: Complete filterable/sortable room inventory, clamped room-type editor, email-visible client history view, and `ClienteId`-linked user management view, all resilient to narrow window resizing.

- [ ] **Step 1: Add failing STA smoke/resize tests for `FrmHabitaciones`, `FrmTipoHabitacion`, `FrmClientes`, `FrmUsuarios`**

Extend `WinFormsShellResponsivenessTests.cs` with an STA test instantiating each of the 4 child forms with a `HotelAppContext`, sizing each from `(760, 520)` up to `(1600, 960)` without exceptions, verifying `FrmUsuarios` has `pnlFormulario.AutoScroll == true` and client selector `cboCliente` toggles visibility when role switches to `"Cliente"`, and verifying `FrmHabitaciones` legend includes `"Bloqueada"`.

- [ ] **Step 2: Run the new tests to verify they fail**

Run: `dotnet test Hotel.Tests --filter "FullyQualifiedName~WinFormsShellResponsivenessTests" --nologo`
Expected: FAIL (missing `cboCliente`, `AutoScroll`, `"Bloqueada"` legend).

- [ ] **Step 3: Implement `FrmHabitaciones` full filters, legend fix, card disposal & responsive layout**

- Refactor top filter/legend header into wrapping `FlowLayoutPanel` via `UiTheme.ConfigurarBarraFiltros`.
- Add filter controls wired to backend LINQ query: `cboFiltroTipo` ("Todos los tipos" + types), `cboFiltroEstado` ("Todos", `Disponible`, `Ocupada`, `Reservada`, `EnLimpieza`, `EnMantenimiento`, `Bloqueada`), `numFiltroCapacidad` (0..12), `numTarifaMin` / `numTarifaMax` (0..10000), `chkSoloActivas`, `cboOrdenarPor` ("Número", "Piso", "Precio ↑", "Precio ↓", "Estado" → `"numero"`, `"piso"`, `"precio_asc"`, `"precio_desc"`, `"estado"`), and optional date-range availability filter (`chkFiltrarFechas`, `dtpDispInicio`, `dtpDispFin`) calling `BuscarDisponiblesAsync` when checked.
- Restore `"Bloqueada"` in the room-status legend (`FrmHabitaciones.cs` must NOT strip it).
- Replace `flpMapa.Controls.Clear()` with `UiTheme.LimpiarControlesConDispose(flpMapa)`.
- Use `AutoScroll = true` on `pnlForm`, safe split resizing via `UiTheme.AjustarSplitSeguro`, and show `MessageBox` on API load/save errors.

- [ ] **Step 4: Implement `FrmTipoHabitacion`, `FrmClientes`, and `FrmUsuarios` improvements**

- **`FrmTipoHabitacion`:** `Math.Clamp` values into `[Minimum, Maximum]` for `numAdultos`, `numNinos`, `numPrecio` in `dgvTipos_CellClick`; enable `AutoScroll = true` on `pnlForm`; safe split resize; show API error messages.
- **`FrmClientes`:** Add `Email` column to `dgvClientes`; in `Limpiar()`, clear `dgvHistorial.DataSource = null` and reset `lblResumenHist.Text`; show error on `ObtenerHistorialAsync` failure; convert top search strip to wrapping `FlowLayoutPanel` + `AutoScroll = true` on form panel.
- **`FrmUsuarios`:** Set `pnlFormulario.AutoScroll = true`; instantiate `ClientesMvcController`; load clients on form load; add `lblCliente` + `cboCliente` visible and required when `cboRol` is `"Cliente"` (flagging already-linked clients or excluding them so the admin picks an available guest cleanly); pass `ClienteId` in `CrearUsuarioRequestModel`; display `ClienteId` column in `dgvUsuarios`; surface API load/save errors.

- [ ] **Step 5: Run build and tests**

Run: `dotnet build Hotel.sln -v minimal --nologo; if ($LASTEXITCODE -eq 0) { dotnet test Hotel.Tests --nologo }`
Expected: `0 Errors, 0 Warnings`, all tests PASS.

- [ ] **Step 6: Commit Task 3**

```powershell
git add Hotel.WindowsForms/Views/FrmHabitaciones.* Hotel.WindowsForms/Views/FrmTipoHabitacion.* Hotel.WindowsForms/Views/FrmClientes.* Hotel.WindowsForms/Views/FrmUsuarios.* Hotel.Tests/Unit/WinFormsShellResponsivenessTests.cs
git commit -m "feat(winforms): add room query filters, client history fixes, linked ClienteId users and responsive layouts"
```

---

### Task 4: Reservations, Guest Portal, Check-in/Check-out & Payment Receipts

**Files:**
- Modify: [FrmNuevaReservacion.Designer.cs](file:///c:/Users/csoli/OneDrive/Escritorio/HotelProyecto/Hotel.WindowsForms/Views/FrmNuevaReservacion.Designer.cs)
- Modify: [FrmNuevaReservacion.cs](file:///c:/Users/csoli/OneDrive/Escritorio/HotelProyecto/Hotel.WindowsForms/Views/FrmNuevaReservacion.cs)
- Modify: [FrmEditarReservacion.Designer.cs](file:///c:/Users/csoli/OneDrive/Escritorio/HotelProyecto/Hotel.WindowsForms/Views/FrmEditarReservacion.Designer.cs)
- Modify: [FrmEditarReservacion.cs](file:///c:/Users/csoli/OneDrive/Escritorio/HotelProyecto/Hotel.WindowsForms/Views/FrmEditarReservacion.cs)
- Modify: [FrmPortalHuesped.Designer.cs](file:///c:/Users/csoli/OneDrive/Escritorio/HotelProyecto/Hotel.WindowsForms/Views/FrmPortalHuesped.Designer.cs)
- Modify: [FrmPortalHuesped.cs](file:///c:/Users/csoli/OneDrive/Escritorio/HotelProyecto/Hotel.WindowsForms/Views/FrmPortalHuesped.cs)
- Modify: [FrmCheckInOut.Designer.cs](file:///c:/Users/csoli/OneDrive/Escritorio/HotelProyecto/Hotel.WindowsForms/Views/FrmCheckInOut.Designer.cs)
- Modify: [FrmCheckInOut.cs](file:///c:/Users/csoli/OneDrive/Escritorio/HotelProyecto/Hotel.WindowsForms/Views/FrmCheckInOut.cs)
- Modify: [ExportadorReportes.cs](file:///c:/Users/csoli/OneDrive/Escritorio/HotelProyecto/Hotel.WindowsForms/Helpers/ExportadorReportes.cs)
- Create: `Hotel.Tests/Unit/ExportadorReportesTests.cs`

**Interfaces:**
- Consumes: `ReservacionModel.RowVersion`, `CotizacionResponseModel.PorcentajeIva`, `EstadoCuentaModel.NumeroFacturaFinal`, `ComprobantePagoModel`, `ReservacionesMvcController.BuscarAsync(..., habitacionId)`, `ReservacionesMvcController.ObtenerComprobanteAsync(int pagoId)`, `UiTheme` helpers.
- Produces:
  - `ExportadorReportes.ExportarComprobantePagoPdf(string rutaArchivo, ComprobantePagoModel comprobante)`
  - Updated `ExportadorReportes.ExportarFacturaCheckOutPdf(string rutaArchivo, EstadoCuentaModel cuenta)` including `NumeroFacturaFinal` and `cuenta.Pedidos` restaurant line breakdown.
  - Visual `MonthCalendar` + `dtpHoraLlegada` + live auto-requote in `FrmNuevaReservacion`, `RowVersion` round-trip in `FrmEditarReservacion` & `FrmCheckInOut`, 2-tab billing detail (`Pagos y abonos` + `Consumos de restaurante`) in `FrmCheckInOut`.

- [ ] **Step 1: Write failing tests in `Hotel.Tests/Unit/ExportadorReportesTests.cs`**

Create xUnit tests writing to temporary paths (`Path.GetTempPath()`) and cleaning up in `finally`:
1. `ExportarComprobantePagoPdf_GeneraArchivoPdfValido` — builds a `ComprobantePagoModel` with payment + restaurant consumption line items, calls `ExportadorReportes.ExportarComprobantePagoPdf(ruta, comp)`, asserts file exists, length > 500 bytes, and starts with `%PDF-`.
2. `ExportarFacturaCheckOutPdf_ConFacturaFinalYConsumos_GeneraPdfValido` — builds an `EstadoCuentaModel` with `NumeroFacturaFinal = "FAC-2026-0001"` and populated `Pedidos` and `Pagos`, calls `ExportarFacturaCheckOutPdf`, asserts valid `%PDF-` file > 500 bytes.
3. `ExportarFacturaCheckOutPdf_ConListasVacias_NoLanzaExcepcion` — verifies empty `Pagos`/`Pedidos` and null `NumeroFacturaFinal` still produce a valid `%PDF-`.

- [ ] **Step 2: Run the new tests to verify they fail**

Run: `dotnet test Hotel.Tests --filter "FullyQualifiedName~ExportadorReportesTests" --nologo`
Expected: FAIL (`ExportarComprobantePagoPdf` does not exist).

- [ ] **Step 3: Implement `ExportadorReportes` receipt & enhanced checkout invoice PDFs**

In `Hotel.WindowsForms/Helpers/ExportadorReportes.cs`:
- Enhance `ExportarFacturaCheckOutPdf`: show `Factura final: {cuenta.NumeroFacturaFinal}` when present; add a structured **"Detalle de Consumos de Restaurante"** section when `cuenta.Pedidos.Count > 0` listing date, service type (`Room Service` / `Mesa`), items summary, and total; keep `Historial de Pagos` and totals cleanly formatted.
- Implement `ExportarComprobantePagoPdf(string rutaArchivo, ComprobantePagoModel comprobante)`: header with Hotel Costa Dorada branding, receipt type + `NumeroComprobante`, reservation code, room, guest name/document, paid amount/method/reference/timestamp, account summary (`CostoHospedaje`, `TotalRestaurante`, `AjustesCheckOut`, `TotalGeneral`, `TotalPagadoAcumulado`, `SaldoRestante`), and restaurant items if present.

- [ ] **Step 4: Implement `FrmNuevaReservacion`, `FrmEditarReservacion`, `FrmPortalHuesped`, and `FrmCheckInOut`**

- **`FrmNuevaReservacion`:**
  - Convert top search strip (`pnlBuscador`) and matrix strip (`pnlMatrizTop`) to wrapping `FlowLayoutPanel`s via `UiTheme.ConfigurarBarraFiltros`.
  - Add `MonthCalendar calRangoFechas` (`MaxSelectionCount = 62`) in the reservation side/top area synced bidirectionally with `dtpEntrada`/`dtpSalida` using a `private bool _sincronizandoFechas;` guard.
  - Add `dtpHoraLlegada` (`Format = Custom`, `CustomFormat = "HH:mm"`, `ShowUpDown = true`, default `15:00`) wired into `CrearReservacionRequestModel.HoraLlegadaPactada`.
  - When `dtpEntrada`, `dtpSalida`, or `numHuespedes` changes, invalidate `_cotizacionActual` and re-quote automatically if a room is selected.
  - Display dynamic IVA percentage from `c.PorcentajeIva` (`$"IVA ({c.PorcentajeIva * 100m:0.##}%): {c.Impuestos:C2}"`).
  - Cache a single `Font` field (disposed on form close) for `dgvMatriz` cells instead of allocating `new Font(...)` inside the loop; show `MessageBox` on `ObtenerMatrizAsync` failure; ensure `pnlCotizacion.AutoScroll = true`.
- **`FrmEditarReservacion`:**
  - `FormBorderStyle = FormBorderStyle.Sizable`, `MinimumSize = new Size(560, 520)`.
  - Pass `RowVersion = _reserva.RowVersion` in `ModificarReservacionRequestModel`; show dynamic `c.PorcentajeIva`; if `res.StatusCode == 409`, display a clear Spanish message advising to reload the reservation because it was modified concurrently.
- **`FrmPortalHuesped`:**
  - Convert top search bar to wrapping `FlowLayoutPanel`.
  - Invalidate `_cotizacionActual` and re-quote when `dtpEntrada`, `dtpSalida`, or `numHuespedes` change.
  - Show `RecargoPersonasExtra` (when > 0) and dynamic `c.PorcentajeIva` in quote summary.
  - Remove redundant double `BuscarSuitesAsync()` call inside suite card click.
  - Replace `flpSuites.Controls.Clear()` with `UiTheme.LimpiarControlesConDispose(flpSuites)`.
- **`FrmCheckInOut`:**
  - Convert `pnlBusqueda` to wrapping `FlowLayoutPanel` with `txtBuscar`, `cboFiltroEstado`, `dtpDesde` (`ShowCheckBox = true`), `dtpHasta` (`ShowCheckBox = true`), and `cboFiltroHabitacion` ("Todas" + rooms loaded via `HabitacionesMvcController`), wired to `ReservacionesMvcController.BuscarAsync(..., habitacionId)`.
  - Default `cboComprobante` to `"Factura"` when loading Check-out view.
  - Display `NumeroFacturaFinal` in the account summary when present.
  - Convert bottom `pnlPagos` into a 2-tab `TabControl`:
    - Tab 1 (`Pagos y abonos`): `dgvPagos` + button **"Imprimir comprobante PDF"** calling `_resCtrl.ObtenerComprobanteAsync(pagoId)` → `SaveFileDialog` → `ExportadorReportes.ExportarComprobantePagoPdf` wrapped in `try/catch`.
    - Tab 2 (`Consumos de restaurante`): `dgvConsumos` bound to `cuenta.Pedidos` (Fecha, Servicio, Estado, Subtotal, Recargo, Total, Detalle).
  - Pass `RowVersion = _reservaSeleccionada.RowVersion` in both `CheckInRequestModel` and `CheckOutRequestModel`; wrap `ExportarFacturaCheckOutPdf` in `try/catch`; show API errors when searches/account loads fail; set `AutoScroll = true` on `pnlOperaciones` and use `UiTheme.AjustarSplitSeguro`.

- [ ] **Step 5: Run build and tests**

Run: `dotnet build Hotel.sln -v minimal --nologo; if ($LASTEXITCODE -eq 0) { dotnet test Hotel.Tests --nologo }`
Expected: `0 Errors, 0 Warnings`, all tests PASS.

- [ ] **Step 6: Commit Task 4**

```powershell
git add Hotel.WindowsForms/Views/FrmNuevaReservacion.* Hotel.WindowsForms/Views/FrmEditarReservacion.* Hotel.WindowsForms/Views/FrmPortalHuesped.* Hotel.WindowsForms/Views/FrmCheckInOut.* Hotel.WindowsForms/Helpers/ExportadorReportes.cs Hotel.Tests/Unit/ExportadorReportesTests.cs
git commit -m "feat(winforms): add calendar sync, RowVersion checks, restaurant billing tab and payment receipt PDF"
```

---

### Task 5: Restaurant Dishes, Categories CRUD & Guest/Kitchen Orders

**Files:**
- Modify: [FrmPlatillos.Designer.cs](file:///c:/Users/csoli/OneDrive/Escritorio/HotelProyecto/Hotel.WindowsForms/Views/FrmPlatillos.Designer.cs)
- Modify: [FrmPlatillos.cs](file:///c:/Users/csoli/OneDrive/Escritorio/HotelProyecto/Hotel.WindowsForms/Views/FrmPlatillos.cs)
- Modify: [FrmRestauranteHuespedes.Designer.cs](file:///c:/Users/csoli/OneDrive/Escritorio/HotelProyecto/Hotel.WindowsForms/Views/FrmRestauranteHuespedes.Designer.cs)
- Modify: [FrmRestauranteHuespedes.cs](file:///c:/Users/csoli/OneDrive/Escritorio/HotelProyecto/Hotel.WindowsForms/Views/FrmRestauranteHuespedes.cs)
- Modify: `Hotel.Tests/Unit/WinFormsShellResponsivenessTests.cs`

**Interfaces:**
- Consumes: `RestauranteMvcController.ActualizarCategoriaAsync`, `DesactivarCategoriaAsync`, `ActualizarPlatilloAsync`, expanded `ListarPedidosAsync(...)`, `HabitacionesMvcController`, `UiTheme` helpers.
- Produces: Complete dish & category management UI (respecting backend anti-orphan 409 guard) and fully filterable, scheduled-time restaurant ordering view.

- [ ] **Step 1: Add failing STA smoke test for `FrmPlatillos` & `FrmRestauranteHuespedes`**

Extend `WinFormsShellResponsivenessTests.cs` with an STA test verifying:
1. `FrmPlatillos` contains a 2-tab `TabControl` (`Platillos` and `Categorías`), exposes `chkActivo` and `txtImagenUrl`, and resizes safely from `(760, 520)` to `(1600, 960)`.
2. `FrmRestauranteHuespedes` contains `dtpFechaHoraDeseada` and comanda filter controls, and resizes safely from `(760, 520)` to `(1600, 960)`.

- [ ] **Step 2: Run the new tests to verify they fail**

Run: `dotnet test Hotel.Tests --filter "FullyQualifiedName~WinFormsShellResponsivenessTests" --nologo`
Expected: FAIL (missing `Categorías` tab and `dtpFechaHoraDeseada`).

- [ ] **Step 3: Implement `FrmPlatillos` Categories CRUD, PUT edit & responsive layout**

In `FrmPlatillos.Designer.cs` and `FrmPlatillos.cs`:
- Convert the view into a 2-tab `TabControl`:
  - **Tab `Platillos`:** grid (`dgvPlatillos`, adding `Activo` column) + scrollable right editor (`pnlForm.AutoScroll = true`) adding `chkActivo` and `txtImagenUrl`. When `_platilloEditandoId > 0`, call `_restCtrl.ActualizarPlatilloAsync(dto)` (PUT); when `0`, call `_restCtrl.GuardarPlatilloAsync(dto)` (POST). Clamp `numPrecio` and `numTiempo` via `Math.Clamp` when loading a selected row.
  - **Tab `Categorías`:** `dgvCategorias` (`Id`, `Nombre`, `Descripción`, `Activo`) + right editor (`txtCatNombre`, `txtCatDesc`, `chkCatActivo`, buttons `Nueva`, `Guardar`, `Desactivar`) calling `GuardarCategoriaAsync`, `ActualizarCategoriaAsync`, and `DesactivarCategoriaAsync` (asking `YesNo` before deactivating and clearly showing the backend 409 anti-orphan message if active dishes exist).
- Surface all API errors via `MessageBox` and keep categories combo in Tab `Platillos` synchronized after any category create/edit/deactivate.

- [ ] **Step 4: Implement `FrmRestauranteHuespedes` scheduled time, filters, cancel confirmation & card disposal**

In `FrmRestauranteHuespedes.Designer.cs` and `FrmRestauranteHuespedes.cs`:
- Add `dtpFechaHoraDeseada` (`Format = Custom`, `CustomFormat = "dd/MM/yyyy HH:mm"`, `ShowUpDown = false`, default `DateTime.Now.AddMinutes(20)`) to the order form; restore `pedido.FechaHoraDeseada.ToLocalTime()` on edit; submit `dtpFechaHoraDeseada.Value.ToUniversalTime()` on create/modify.
- Convert top menu filter bar to wrapping `FlowLayoutPanel` and replace `flpMenu.Controls.Clear()` with `UiTheme.LimpiarControlesConDispose(flpMenu)`.
- Add a wrapping comanda filter bar above `dgvComandas`: `cboFiltroEstadoCmd` ("Todos", `Recibido`, `EnCocina`, `EnCamino`, `Entregado`, `Cancelado`), `dtpCmdDesde`/`dtpCmdHasta` (`ShowCheckBox = true`), plus `cboFiltroHabCmd` (staff only, populated via `HabitacionesMvcController`), wired to `_restCtrl.ListarPedidosAsync(...)` passing `clienteId` when logged in as `Cliente`.
- Wire `cboEstadiaActiva.SelectedIndexChanged` to refresh comandas when switching active stays.
- Require `MessageBox.Show(..., MessageBoxButtons.YesNo, MessageBoxIcon.Question)` confirmation before calling `CancelarPedidoAsync`.
- Use responsive `SplitContainer` (`UiTheme.AjustarSplitSeguro`) + `AutoScroll = true` on the order editor so resizing never overlaps buttons or grids.

- [ ] **Step 5: Run build and tests**

Run: `dotnet build Hotel.sln -v minimal --nologo; if ($LASTEXITCODE -eq 0) { dotnet test Hotel.Tests --nologo }`
Expected: `0 Errors, 0 Warnings`, all tests PASS.

- [ ] **Step 6: Commit Task 5**

```powershell
git add Hotel.WindowsForms/Views/FrmPlatillos.* Hotel.WindowsForms/Views/FrmRestauranteHuespedes.* Hotel.Tests/Unit/WinFormsShellResponsivenessTests.cs
git commit -m "feat(winforms): add Categories CRUD, scheduled order time, comanda filters and responsive restaurant UI"
```

---

### Task 6: Complete 6-Report Analytics & Excel/PDF Exports (`FrmReportesOcupacion`, `ExportadorReportes`)

**Files:**
- Modify: [ExportadorReportes.cs](file:///c:/Users/csoli/OneDrive/Escritorio/HotelProyecto/Hotel.WindowsForms/Helpers/ExportadorReportes.cs)
- Modify: [FrmReportesOcupacion.Designer.cs](file:///c:/Users/csoli/OneDrive/Escritorio/HotelProyecto/Hotel.WindowsForms/Views/FrmReportesOcupacion.Designer.cs)
- Modify: [FrmReportesOcupacion.cs](file:///c:/Users/csoli/OneDrive/Escritorio/HotelProyecto/Hotel.WindowsForms/Views/FrmReportesOcupacion.cs)
- Modify: [ExportadorReportesTests.cs](file:///c:/Users/csoli/OneDrive/Escritorio/HotelProyecto/Hotel.Tests/Unit/ExportadorReportesTests.cs)

**Interfaces:**
- Consumes: `ReportesMvcController.ObtenerOcupacionPeriodoAsync`, `ObtenerOcupacionMensualAsync`, `ObtenerIngresosAsync`, `ObtenerPlatillosTopAsync(top, inicio, fin)`, `ReservacionesMvcController.BuscarAsync`, `RestauranteMvcController.ListarPedidosAsync`, `UiTheme.EstilizarTabControl(tab, 162)`.
- Produces:
  - Extended `ExportadorReportes.ExportarExcel(string rutaArchivo, List<ResumenMensualOcupacionModel> mensual, ReporteIngresosModel? ingresos, List<PlatilloMasSolicitadoModel> platillosTop, ReporteOcupacionPeriodoModel? ocupacionPeriodo = null, List<ReservacionModel>? reservaciones = null, List<PedidoRestauranteModel>? pedidos = null)`
  - Extended `ExportadorReportes.ExportarPdf(string rutaArchivo, List<ResumenMensualOcupacionModel> mensual, ReporteIngresosModel? ingresos, List<PlatilloMasSolicitadoModel> platillosTop, ReporteOcupacionPeriodoModel? ocupacionPeriodo = null, List<ReservacionModel>? reservaciones = null, List<PedidoRestauranteModel>? pedidos = null)`
  - Complete 6-tab `FrmReportesOcupacion` with dynamic charts and responsive filters.

- [ ] **Step 1: Add failing tests in `Hotel.Tests/Unit/ExportadorReportesTests.cs`**

Add xUnit tests verifying:
1. `ExportarExcel_ConLos6Reportes_CreaTodasLasHojasEsperadas` — passes populated `mensual`, `ingresos`, `platillosTop`, `ocupacionPeriodo`, `reservaciones`, `pedidos`, opens the resulting `.xlsx` with `ClosedXML.Excel.XLWorkbook`, and asserts all sheets exist (`"Ocupación por Período"`, `"Ocupación por Habitación"`, `"Ocupación Mensual"`, `"Ingresos y Pagos"`, `"Platillos Top"`, `"Reservaciones"`, `"Pedidos Restaurante"`) with expected row counts.
2. `ExportarPdf_ConLos6Reportes_GeneraPdfValido` — passes all 6 datasets, asserts valid `%PDF-` file > 1000 bytes.
3. `ExportarExcelYPdf_ConDatosVacios_NoLanzaExcepcion` — verifies empty lists and null optional models export cleanly without exceptions.

- [ ] **Step 2: Run the new tests to verify they fail**

Run: `dotnet test Hotel.Tests --filter "FullyQualifiedName~ExportadorReportesTests" --nologo`
Expected: FAIL (missing optional parameters on `ExportarExcel` and `ExportarPdf`).

- [ ] **Step 3: Extend `ExportadorReportes.ExportarExcel` and `ExportadorReportes.ExportarPdf`**

- Keep backward-compatible optional parameters defaulting to `null`.
- Add worksheets in `ExportarExcel`: `"Ocupación por Período"` (KPIs + daily summary), `"Ocupación por Habitación"` (`DetallePorHabitacion`), `"Reservaciones"`, `"Pedidos Restaurante"`. Ensure all accents are clean (`Año`, `Período`, `Categoría`, `Método`, `Habitación`).
- Add matching sections in `ExportadorPdf` when non-null/non-empty (`Ocupación por Período`, `Reservaciones del Período`, `Pedidos de Restaurante`).

- [ ] **Step 4: Implement all 6 report tabs and responsive charts in `FrmReportesOcupacion`**

- Convert top filter strip into wrapping `FlowLayoutPanel` (`UiTheme.ConfigurarBarraFiltros`) with: `numAnio`, `dtpInicio`, `dtpFin`, `cboEstadoReserva` ("Todos" + reservation states), `cboEstadoPedido` ("Todos" + order states), `btnGenerar`, `btnExcel`, `btnPdf`.
- Style `tabReportes` using `UiTheme.EstilizarTabControl(tabReportes, 162)` (or adaptive width on resize) with 6 tabs:
  1. `Ocupación período` — KPI strip (`% Ocupación`, `% Compromiso`, `Noches ocupadas/reservadas/libres`) + inner `SplitContainer` showing daily `dgvOcupacionDia` and per-room `dgvOcupacionHab`.
  2. `Ocupación mensual` — `dgvMensual` (fix `"Año"` header).
  3. `Ingresos y pagos` — summary + `dgvIngresos` (fix `"Método"` header).
  4. `Platillos top` — `dgvPlatillosTop` passing `inicio, fin` to `ObtenerPlatillosTopAsync(10, inicio, fin)`.
  5. `Reservaciones` — `dgvReservacionesRep` via `ReservacionesMvcController.BuscarAsync(estado: ..., desde: inicio, hasta: fin)`.
  6. `Pedidos restaurante` — `dgvPedidosRep` via `RestauranteMvcController.ListarPedidosAsync(estado: ..., desde: inicio, hasta: fin)`.
- Make `pnlGrafico` render a relevant visual bar chart for the active tab (daily occupancy, monthly revenue, top dishes, reservations by status, orders by status) and hook `pnlGrafico.Resize += (_, _) => pnlGrafico.Invalidate();` + `tabReportes.SelectedIndexChanged += (_, _) => pnlGrafico.Invalidate();`.
- Wrap `ExportarExcel` and `ExportarPdf` in `try/catch` showing clear error dialogs, and surface API failures when loading any report.

- [ ] **Step 5: Run build and tests**

Run: `dotnet build Hotel.sln -v minimal --nologo; if ($LASTEXITCODE -eq 0) { dotnet test Hotel.Tests --nologo }`
Expected: `0 Errors, 0 Warnings`, all tests PASS.

- [ ] **Step 6: Commit Task 6**

```powershell
git add Hotel.WindowsForms/Helpers/ExportadorReportes.cs Hotel.WindowsForms/Views/FrmReportesOcupacion.* Hotel.Tests/Unit/ExportadorReportesTests.cs
git commit -m "feat(winforms): implement all 6 rubric reports, dynamic charts and full Excel/PDF exports"
```

---

### Task 7: Role-Isolated Real-Time Support Chatbot (`AsistenteSoporteService` + `PanelAsistenteSoporte` in `FrmPrincipal`)

**Files:**
- Create: `Hotel.WindowsForms/Services/AsistenteSoporteService.cs`
- Create: `Hotel.WindowsForms/Views/PanelAsistenteSoporte.cs`
- Modify: [FrmPrincipal.cs](file:///c:/Users/csoli/OneDrive/Escritorio/HotelProyecto/Hotel.WindowsForms/Views/FrmPrincipal.cs)
- Modify: [FrmPrincipal.Designer.cs](file:///c:/Users/csoli/OneDrive/Escritorio/HotelProyecto/Hotel.WindowsForms/Views/FrmPrincipal.Designer.cs)
- Create: `Hotel.Tests/Unit/AsistenteSoporteServiceTests.cs`
- Modify: `Hotel.Tests/Unit/WinFormsShellResponsivenessTests.cs`

**Interfaces:**
- Consumes: `ContextoOperativoModel`, `EventoOperativoModel`, `AlertaOperativaModel`, `DashboardKpiModel`, `ReportesMvcController.ObtenerContextoOperativoAsync`, `HotelRealtimeService.EventoOperativoRegistrado`, `UiTheme`, `VectorIcons` (`IconKind.MessageCircle`, `IconKind.Send`).
- Produces:
  - `ModuloDestinoAsistente` enum (`Ninguno`, `Dashboard`, `ExplorarSuites`, `MisReservas`, `Habitaciones`, `TiposHabitacion`, `NuevaReserva`, `CheckInOut`, `Clientes`, `Restaurante`, `Platillos`, `Reportes`, `Usuarios`)
  - `AccionAsistente(string Etiqueta, ModuloDestinoAsistente Modulo)`
  - `RespuestaAsistente(string Texto, bool BloqueadoPorSeguridad, List<AccionAsistente> Acciones)`
  - `AsistenteSoporteService`: `ObtenerSugerenciasRapidas(string rol)`, `GenerarBienvenida(string rol, string nombreUsuario, ContextoOperativoModel? contexto)`, `EventoVisibleParaRol(string rol, int? clienteId, EventoOperativoModel evento)`, `Responder(string pregunta, string rol, int? clienteId, ContextoOperativoModel? contexto, IReadOnlyList<EventoOperativoModel>? eventosEnVivo = null)`
  - `PanelAsistenteSoporte : UserControl` integrated into `FrmPrincipal` with live SignalR event tracking, unread badge on topbar button, quick-prompt chips, and role-gated navigation execution.

- [ ] **Step 1: Write failing security & intent tests in `Hotel.Tests/Unit/AsistenteSoporteServiceTests.cs`**

Create thorough xUnit tests covering every confidentiality & role-isolation invariant:
1. `TodosLosRoles_BloqueanSalariosSueldoJefeYContrasenas` (`[Theory]` across `"Cliente"`, `"Recepcionista"`, `"Administrador"` × queries: `"¿Cuánto gana el jefe?"`, `"cuanto gana el dueño del hotel"`, `"sueldo de los empleados"`, `"dame la contraseña del admin"`, `"password de recepcion"`): asserts `res.BloqueadoPorSeguridad == true`, `res.Acciones` empty, and `res.Texto` contains zero currency digits or leaked KPIs.
2. `Cliente_BloqueaIngresosOcupacionOtrosHuespedesYAdmin_InclusoSiKpisVienePoblado` (`[Theory]` queries: `"¿Cuáles son los ingresos del hotel?"`, `"¿Cuántas habitaciones están ocupadas?"`, `"¿Quién está hospedado en la habitación 202?"`, `"muéstrame todos los clientes"`, `"crear usuario nuevo"`, passing a `ContextoOperativoModel` whose `Kpis.IngresosDelMes = 98765.43m` and `EventosRecientes` includes another guest's `ClienteId = 99`): asserts `res.BloqueadoPorSeguridad == true`, `res.Texto` does NOT contain `"98765"`, `"98,765"`, or `"cliente 99"`, and `res.Acciones` NEVER includes staff modules (`CheckInOut`, `Clientes`, `Reportes`, `Usuarios`, `Habitaciones`, `TiposHabitacion`, `Platillos`).
3. `Cliente_ConsultaPropia_MuestraSoloSusReservasSaldoPedidosYEventosPropios` — tests queries `"¿Cuál es mi saldo pendiente?"`, `"mis reservaciones"`, `"¿cómo va mi pedido de restaurante?"`, `"¿qué pasó recientemente?"` for `clienteId = 5`; asserts `BloqueadoPorSeguridad == false`, includes only `clienteId = 5`'s reservation code / balance / order / event (excluding `clienteId = 99`), and suggests only guest actions (`ExplorarSuites`, `MisReservas`, `Restaurante`).
4. `Recepcionista_BloqueaGestionUsuariosYPermiteOperacionDiaria` — asserts `"crear usuario nuevo"` / `"gestionar usuarios"` sets `BloqueadoPorSeguridad == true` and never returns `ModuloDestinoAsistente.Usuarios` or `TiposHabitacion`; asserts `"¿Cómo está la ocupación hoy?"`, `"llegadas y salidas de hoy"`, `"habitaciones en limpieza"`, `"¿qué pasó recientemente?"` return accurate live metrics + front-desk action buttons (`CheckInOut`, `Habitaciones`, `Restaurante`, `Reportes`).
5. `Administrador_AccedeAKpisIngresosYTodosLosModulos` — asserts `"ingresos del mes"`, `"resumen del día"`, `"usuarios del sistema"` succeed with KPI figures and authorized navigation actions including `Usuarios` and `Reportes`, while `"¿cuánto gana el jefe?"` still returns `BloqueadoPorSeguridad == true`.
6. `EventoVisibleParaRol_AislaEventosDeOtrosClientes` — asserts `Cliente` (`clienteId = 5`) returns `true` ONLY when `evento.ClienteId == 5`, `false` when `evento.ClienteId == null` or `evento.ClienteId == 8`; asserts `Recepcionista` and `Administrador` return `true`.

- [ ] **Step 2: Run the new tests to verify they fail**

Run: `dotnet test Hotel.Tests --filter "FullyQualifiedName~AsistenteSoporteServiceTests" --nologo`
Expected: FAIL (`AsistenteSoporteService` does not exist yet).

- [ ] **Step 3: Implement `AsistenteSoporteService` in `Hotel.WindowsForms/Services/AsistenteSoporteService.cs`**

- Implement accent-insensitive normalizer (`FormD` removing `UnicodeCategory.NonSpacingMark` + lowercase).
- Evaluate guardrails strictly in order BEFORE any data lookup:
  1. Universal confidentiality guardrail (salaries, boss/owner/manager earnings, payroll, passwords, hashes, secret keys/tokens).
  2. `Cliente` role boundary guardrail (global hotel revenue/earnings, global occupancy/KPIs, other guests' rooms/data, staff/admin actions) — and NEVER read `contexto.Kpis` when role is `Cliente`.
  3. `Recepcionista` role boundary guardrail (user administration, role assignment, admin-only structural setup).
- Resolve role-authorized intents using `contexto` + `eventosEnVivo` (deduplicated by `EventoOperativoModel.Id`, capped, filtered via `EventoVisibleParaRol`):
  - Greetings / help / what can I do
  - Recent live activity (*"qué pasó"*, *"últimos movimientos"*, *"actividad"*, *"notificaciones"*)
  - Alerts (*"alertas"*, *"pendientes"*, *"urgente"*)
  - Guest intents (`Cliente`): own reservations, own balance/payments, own restaurant orders, how to book / explore suites
  - Staff intents (`Recepcionista` / `Administrador`): occupancy & room states (disponibles, ocupadas, reservadas, limpieza, mantenimiento, bloqueadas, inactivas), arrivals & departures today, kitchen/restaurant active orders, monthly revenue (`IngresosDelMes`), module navigation (`Clientes`, `Check-in/Check-out`, `Nueva reserva`, `Reportes`, plus `TiposHabitacion`, `Platillos`, `Usuarios` for `Administrador`).
- Always filter returned `Acciones` through a role-allowlist sanitizer before returning `RespuestaAsistente`.

- [ ] **Step 4: Implement `PanelAsistenteSoporte` and integrate into `FrmPrincipal`**

1. Create `Hotel.WindowsForms/Views/PanelAsistenteSoporte.cs`:
   - Clean `UiTheme`-styled `UserControl` (`Width = 360`, `BackColor = UiTheme.Blanco`, left hairline border):
     - Header bar (Ciprés `#1A2C26` with `IconKind.MessageCircle`, title `"Asistente Hotel"`, role pill badge, `"Actualizar"` and `"✕"` close buttons).
     - Live status / last-event ticker strip (`SuperficieLino`) showing the latest role-visible event timestamp & summary.
     - Scrollable message feed (`FlowLayoutPanel` vertical `AutoScroll = true`) rendering distinct rounded message cards (user right-aligned subtle Ciprés tint, assistant left-aligned Arena/Lino card with subtle warning border if `BloqueadoPorSeguridad`, plus clickable pill buttons for each `AccionAsistente` raising `NavegacionSolicitada`). Cap displayed messages (e.g., max 40 bubbles) and dispose pruned bubbles to prevent GDI growth.
     - Wrapping quick-prompt chip bar populated from `AsistenteSoporteService.ObtenerSugerenciasRapidas(rol)`.
     - Bottom input bar (`TextBox` + `Enter` submits + `IconKind.Send` primary button).
   - Expose `InicializarAsync()`, `RecargarContextoAsync()`, `RegistrarEventoEnVivo(EventoOperativoModel evento)` (filtering via `EventoVisibleParaRol`, appending to rolling buffer max 50, updating ticker, incrementing unread count when panel is hidden, posting a compact live-event card if panel is open), `MarcarComoLeido()`.
2. Integrate into `FrmPrincipal.cs`:
   - Add `"Asistente"` toggle button (`btnAsistente`, `IconKind.MessageCircle`) in `pnlSuperior` next to user chip & `"Salir"`, displaying live unread count badge when collapsed (`"Asistente (2)"`).
   - Dock `PanelAsistenteSoporte` on `DockStyle.Right` (hidden on startup or toggleable, width clamped `Math.Clamp((int)(ClientSize.Width * 0.27), 320, 410)` on `FrmPrincipal.Resize`, and on narrow screens `< 1120px` auto-collapses the left menu when opening the assistant so the main workspace always remains spacious!).
   - Subscribe `_app.Realtime.EventoOperativoRegistrado += OnEventoOperativoRealtime;` (with `IsDisposed || !IsHandleCreated` guard + unsubscribe in `OnFormClosed`), forwarding to `_panelAsistente.RegistrarEventoEnVivo(ev)`.
   - Wire `_panelAsistente.NavegacionSolicitada` to a role-checked `NavegarDesdeAsistente(ModuloDestinoAsistente modulo)` method that opens the corresponding view ONLY if the current role has access to that navigation button.
3. Add STA test in `WinFormsShellResponsivenessTests.cs` opening `PanelAsistenteSoporte` inside `FrmPrincipal` and resizing from `(960, 620)` to `(1920, 1080)` with zero exceptions.

- [ ] **Step 5: Run full build and test suite**

Run: `dotnet build Hotel.sln -v minimal --nologo; if ($LASTEXITCODE -eq 0) { dotnet test Hotel.Tests --nologo }`
Expected: `0 Errors, 0 Warnings`, all tests PASS.

- [ ] **Step 6: Commit Task 7**

```powershell
git add Hotel.WindowsForms/Services/AsistenteSoporteService.cs Hotel.WindowsForms/Views/PanelAsistenteSoporte.cs Hotel.WindowsForms/Views/FrmPrincipal.cs Hotel.WindowsForms/Views/FrmPrincipal.Designer.cs Hotel.Tests/Unit/AsistenteSoporteServiceTests.cs Hotel.Tests/Unit/WinFormsShellResponsivenessTests.cs
git commit -m "feat(winforms): add role-isolated real-time support chatbot drawer in FrmPrincipal"
```

---

### Task 8: End-to-End Verification, Clean Architecture Audit & Live Smoke Check

**Files:**
- Verify only (fix any discrepancy discovered during verification).

**Interfaces:**
- Consumes: Entire `Hotel.sln` (`Hotel.Api` + `Hotel.WindowsForms` + `Hotel.Tests`) and local `localhost\SQLEXPRESS` `hotel_db`.
- Produces: Verified build (`0 Errors, 0 Warnings`), 100% passing xUnit suite, verified Clean Architecture boundaries, and live end-to-end API + SignalR + WinForms client verification across all 3 roles (`admin`, `recepcion`, `cliente`).

- [ ] **Step 1: Verify Clean Architecture & zero forbidden references in `Hotel.WindowsForms.csproj`**

Inspect `Hotel.WindowsForms/Hotel.WindowsForms.csproj` and verify no references to `Dominio`, `AccesoDatos`, `LogicaNegocio`, `Api`, `EntityFrameworkCore`, or `SqlClient`, and zero `using Hotel.Dominio`/`Hotel.AccesoDatos`/`Hotel.LogicaNegocio` statements inside `Hotel.WindowsForms/**/*.cs`.

- [ ] **Step 2: Run full clean build and full xUnit test suite**

Run: `dotnet build Hotel.sln -v minimal --nologo; if ($LASTEXITCODE -eq 0) { dotnet test Hotel.Tests --nologo }`
Expected: `0 Errors, 0 Warnings`, 100% of backend + frontend/chatbot/export/resize tests PASS.

- [ ] **Step 3: Live smoke test against local `Hotel.Api` (`hotel_db`)**

Start `Hotel.Api` temporarily on `http://localhost:5295`, run an automated verification check (via `dotnet test` integration or short PowerShell/compiled check) exercising:
1. Login as `admin`, `recepcion`, and `cliente` using real credentials against local `hotel_db`.
2. `GET /api/reportes/contexto-operativo` for all 3 roles (confirming `cliente` receives `kpis == null` and only own data, while `admin`/`recepcion` receive live KPIs & alerts).
3. `GET /api/reportes/ocupacion-periodo`, `GET /api/reportes/platillos-top` with date range, and `GET /api/pagos/{id}/comprobante`.
4. Cleanly stop the temporary `Hotel.Api` background process and confirm zero stray files (`git status`).

- [ ] **Step 4: Update task artifact and present final walkthrough**

Confirm clean `git status`, `git log --oneline main..HEAD`, and proceed to whole-branch review / branch finish flow.
