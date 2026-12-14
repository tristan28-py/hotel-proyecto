(() => {
  "use strict";

  const SESSION_KEY = "hotel_costa_dorada_session_v2";
  const SIDEBAR_KEY = "hotel_costa_dorada_sidebar_collapsed";

  const state = {
    session: null,
    activeView: "inicio",
    // Suites / Portal huésped
    suites: [],
    selectedSuite: null,
    quote: null,
    misReservas: [],
    selectedMiReservaId: null,
    // Recepción
    recReservas: [],
    selectedRecId: null,
    recTab: "pagos",
    // Nueva reservación (staff)
    nrRooms: [],
    nrSelectedRoom: null,
    nrQuote: null,
    // Habitaciones
    habitaciones: [],
    // Restaurante
    categorias: [],
    platillos: [],
    selectedCategoriaId: null,
    cart: [],
    pedidos: [],
    // Admin / gestión
    clientes: [],
    tiposHabitacion: [],
    usuarios: [],
    // Tiempo real silencioso
    hubConnection: null,
    pollTimer: null
  };

  // ---------- Iconos vectoriales SVG (espejo de IconKind) ----------
  const ICONS = {
    home: '<path d="M3 9l9-7 9 7v11a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2z"/><polyline points="9 22 9 12 15 12 15 22"/>',
    compass: '<circle cx="12" cy="12" r="10"/><polygon points="16.24 7.76 14.12 14.12 7.76 16.24 9.88 9.88 16.24 7.76"/>',
    calendar: '<rect x="3" y="4" width="18" height="18" rx="2"/><line x1="16" y1="2" x2="16" y2="6"/><line x1="8" y1="2" x2="8" y2="6"/><line x1="3" y1="10" x2="21" y2="10"/>',
    key: '<path d="M21 2l-2 2m-7.61 7.61a5.5 5.5 0 1 1-7.778 7.778 5.5 5.5 0 0 1 7.777-7.777zm0 0L15.5 7.5m0 0l3 3L22 7l-3-3m-3.5 3.5L19 4"/>',
    plus: '<circle cx="12" cy="12" r="10"/><line x1="12" y1="8" x2="12" y2="16"/><line x1="8" y1="12" x2="16" y2="12"/>',
    bed: '<path d="M2 4v16"/><path d="M2 8h18a2 2 0 0 1 2 2v10"/><path d="M2 17h20"/><path d="M6 8v9"/>',
    utensils: '<path d="M3 2v7c0 1.1.9 2 2 2h4a2 2 0 0 0 2-2V2"/><path d="M7 2v20"/><path d="M21 15V2v0a5 5 0 0 0-5 5v6c0 1.1.9 2 2 2h3Zm0 0v7"/>',
    book: '<path d="M2 3h6a4 4 0 0 1 4 4v14a3 3 0 0 0-3-3H2z"/><path d="M22 3h-6a4 4 0 0 0-4 4v14a3 3 0 0 1 3-3h7z"/>',
    users: '<path d="M17 21v-2a4 4 0 0 0-4-4H5a4 4 0 0 0-4 4v2"/><circle cx="9" cy="7" r="4"/><path d="M23 21v-2a4 4 0 0 0-3-3.87"/><path d="M16 3.13a4 4 0 0 1 0 7.75"/>',
    layers: '<polygon points="12 2 2 7 12 12 22 7 12 2"/><polyline points="2 17 12 22 22 17"/><polyline points="2 12 12 17 22 12"/>',
    chart: '<line x1="18" y1="20" x2="18" y2="10"/><line x1="12" y1="20" x2="12" y2="4"/><line x1="6" y1="20" x2="6" y2="14"/>',
    clock: '<circle cx="12" cy="12" r="10"/><polyline points="12 6 12 12 16 14"/>',
    shield: '<path d="M12 22s8-4 8-10V5l-8-3-8 3v7c0 6 8 10 8 10z"/>'
  };

  const VIEW_TITLES = {
    inicio: "Inicio",
    suites: "Explorar suites y reservar",
    "mis-reservas": "Mis reservaciones",
    recepcion: "Recepción · Entradas y salidas",
    "nueva-reserva": "Nueva reservación",
    habitaciones: "Habitaciones",
    restaurante: "Restaurante · Pedidos y comandas",
    platillos: "Catálogo de platillos",
    clientes: "Clientes y huéspedes",
    tipos: "Tipos de habitación",
    reportes: "Reportes de ocupación e ingresos",
    auditoria: "Auditoría operativa",
    usuarios: "Usuarios y permisos"
  };

  function $(id) {
    return document.getElementById(id);
  }

  function escapeHtml(v) {
    if (v === null || v === undefined) return "";
    return String(v)
      .replace(/&/g, "&amp;")
      .replace(/</g, "&lt;")
      .replace(/>/g, "&gt;")
      .replace(/"/g, "&quot;")
      .replace(/'/g, "&#39;");
  }

  function formatCRC(amount) {
    const n = Number(amount || 0);
    return "₡" + n.toLocaleString("es-CR", { minimumFractionDigits: 2, maximumFractionDigits: 2 });
  }

  function formatDateInput(dateObj) {
    const y = dateObj.getFullYear();
    const m = String(dateObj.getMonth() + 1).padStart(2, "0");
    const d = String(dateObj.getDate()).padStart(2, "0");
    return `${y}-${m}-${d}`;
  }

  function isStaffRole(rol) {
    return rol === "Administrador" || rol === "Recepcionista";
  }

  const recentToasts = new Map();

  function humanizarTexto(texto) {
    if (!texto) return "";
    return String(texto)
      .replace(/^Check-in\b/gi, "Registro de llegada")
      .replace(/\bCheck-in\b/gi, "registro de llegada")
      .replace(/^Check-out\b/gi, "Registro de salida")
      .replace(/\bCheck-out\b/gi, "registro de salida")
      .replace(/'Confirmada'/g, "'En espera de llegada'")
      .replace(/'PendientePago'/g, "'Pendiente de pago'")
      .replace(/'EnCurso'/g, "'En curso'")
      .replace(/\bTarjetaCredito\b/g, "Tarjeta de crédito")
      .replace(/\bTarjetaDebito\b/g, "Tarjeta de débito")
      .replace(/\bTransferenciaBancaria\b/g, "Transferencia bancaria")
      .replace(/\bEnLimpieza\b/g, "En limpieza")
      .replace(/\bEnMantenimiento\b/g, "En mantenimiento");
  }

  function showToast(msg, isError = false, dedupeKey = null) {
    const limpio = humanizarTexto(msg);
    if (!limpio) return;
    if (dedupeKey) {
      const now = Date.now();
      const prev = recentToasts.get(dedupeKey);
      if (prev && now - prev < 2500) return;
      recentToasts.set(dedupeKey, now);
    }
    const box = $("toast-container");
    const el = document.createElement("div");
    el.className = "toast" + (isError ? " error" : "");
    el.textContent = limpio;
    box.appendChild(el);
    setTimeout(() => el.remove(), 4200);
  }

  function generarReferencia(prefijo) {
    const d = new Date();
    const hh = String(d.getHours()).padStart(2, "0");
    const mm = String(d.getMinutes()).padStart(2, "0");
    const ss = String(d.getSeconds()).padStart(2, "0");
    return `${prefijo}-${hh}${mm}${ss}`;
  }

  function flattenValidationErrors(errors) {
    if (!errors || typeof errors !== "object") return "";
    const msgs = [];
    Object.keys(errors).forEach((k) => {
      const v = errors[k];
      if (Array.isArray(v)) msgs.push(...v);
      else if (typeof v === "string") msgs.push(v);
    });
    return msgs.join(" ");
  }

  function setInlineAlert(id, msg) {
    const el = $(id);
    if (!msg) {
      el.textContent = "";
      el.classList.add("hidden");
    } else {
      el.textContent = msg;
      el.classList.remove("hidden");
    }
  }

  function reservaStatusChip(estado) {
    switch (estado) {
      case "Confirmada": return { label: "En espera de llegada", cls: "chip-info" };
      case "PendientePago": return { label: "Pendiente", cls: "chip-warn" };
      case "EnCurso": return { label: "En curso", cls: "chip-ok" };
      case "Completada": return { label: "Completada", cls: "chip-muted" };
      case "Cancelada": return { label: "Cancelada", cls: "chip-danger" };
      default: return { label: estado || "—", cls: "chip-muted" };
    }
  }

  function pedidoStatusChip(estado) {
    switch (estado) {
      case "Recibido": return { label: "Recibido", cls: "chip-info", next: "EnCocina", nextLabel: "En cocina" };
      case "EnCocina": return { label: "En cocina", cls: "chip-warn", next: "EnCamino", nextLabel: "En camino" };
      case "EnCamino": return { label: "En camino", cls: "chip-info", next: "Entregado", nextLabel: "Entregado" };
      case "Entregado": return { label: "Entregado", cls: "chip-ok", next: null, nextLabel: null };
      case "Cancelado": return { label: "Cancelado", cls: "chip-danger", next: null, nextLabel: null };
      default: return { label: estado || "—", cls: "chip-muted", next: null, nextLabel: null };
    }
  }

  function habitacionStatusChip(estado) {
    switch (estado) {
      case "Disponible": return "chip-ok";
      case "Ocupada":
      case "Reservada": return "chip-info";
      case "EnLimpieza":
      case "Limpieza": return "chip-warn";
      case "EnMantenimiento":
      case "Mantenimiento":
      case "Bloqueada": return "chip-danger";
      default: return "chip-muted";
    }
  }

  function habitacionEstadoLabel(estado) {
    switch (estado) {
      case "EnLimpieza": return "En limpieza";
      case "EnMantenimiento": return "En mantenimiento";
      default: return estado || "—";
    }
  }

  // ---------- Cliente HTTP API ----------
  async function apiRequest(path, options = {}) {
    const headers = Object.assign({ "Content-Type": "application/json" }, options.headers || {});
    if (state.session && state.session.token) {
      headers["Authorization"] = `Bearer ${state.session.token}`;
    }

    let res;
    try {
      res = await fetch(path, {
        method: options.method || "GET",
        headers,
        body: options.body !== undefined ? JSON.stringify(options.body) : undefined
      });
    } catch {
      throw new Error("No se pudo conectar con el servidor. Verifique la conexión.");
    }

    if (res.status === 401 && !options.skipAuthReset) {
      cerrarSesion("Su sesión expiró. Ingrese nuevamente.");
      throw new Error("Sesión expirada.");
    }

    let payload = null;
    try {
      payload = await res.json();
    } catch {
      payload = null;
    }

    if (!res.ok || (payload && payload.success === false)) {
      const msg =
        (payload && (payload.error || payload.message || flattenValidationErrors(payload.errors) || payload.title)) ||
        `Error HTTP ${res.status}`;
      throw new Error(humanizarTexto(msg));
    }

    return payload && payload.data !== undefined ? payload.data : payload;
  }

  // ---------- Sesión y Login ----------
  function guardarSesion(dto) {
    state.session = dto;
    localStorage.setItem(SESSION_KEY, JSON.stringify(dto));
  }

  function cargarSesionGuardada() {
    try {
      const raw = localStorage.getItem(SESSION_KEY);
      if (!raw) return null;
      const parsed = JSON.parse(raw);
      if (!parsed || !parsed.token) return null;
      if (parsed.expiraUtc && new Date(parsed.expiraUtc) <= new Date()) {
        localStorage.removeItem(SESSION_KEY);
        return null;
      }
      return parsed;
    } catch {
      return null;
    }
  }

  function cerrarSesion(aviso) {
    if (state.hubConnection) {
      state.hubConnection.stop().catch(() => {});
      state.hubConnection = null;
    }
    if (state.pollTimer) {
      clearInterval(state.pollTimer);
      state.pollTimer = null;
    }
    state.session = null;
    state.cart = [];
    state.selectedSuite = null;
    state.quote = null;
    localStorage.removeItem(SESSION_KEY);
    $("app-shell").classList.add("hidden");
    $("auth-view").classList.remove("hidden");
    if (aviso) showToast(aviso, true);
  }

  function switchAuthTab(tab) {
    document.querySelectorAll("[data-auth-tab]").forEach((b) => {
      b.classList.toggle("active", b.dataset.authTab === tab);
    });
    $("login-form").classList.toggle("hidden", tab !== "login");
    $("registro-form").classList.toggle("hidden", tab !== "registro");
    setInlineAlert("login-alert", "");
    setInlineAlert("reg-alert", "");
  }

  async function onLoginSubmit(e) {
    e.preventDefault();
    setInlineAlert("login-alert", "");
    const username = $("login-username").value.trim();
    const password = $("login-password").value;

    $("err-login-username").textContent = username ? "" : "Ingrese su usuario.";
    $("err-login-password").textContent = password ? "" : "Ingrese su contraseña.";
    if (!username || !password) return;

    const btn = $("btn-login");
    btn.disabled = true;
    try {
      const session = await apiRequest("./api/auth/login", {
        method: "POST",
        body: { username, password },
        skipAuthReset: true
      });
      guardarSesion(session);
      await iniciarPortalAutenticado();
    } catch (err) {
      setInlineAlert("login-alert", err.message || "Credenciales inválidas.");
    } finally {
      btn.disabled = false;
    }
  }

  async function onRegistroSubmit(e) {
    e.preventDefault();
    setInlineAlert("reg-alert", "");

    const body = {
      nombres: $("reg-nombres").value.trim(),
      apellidos: $("reg-apellidos").value.trim(),
      tipoDocumento: $("reg-tipo-doc").value,
      numeroDocumento: $("reg-num-doc").value.trim(),
      nacionalidad: $("reg-nacionalidad").value.trim(),
      telefono: $("reg-telefono").value.trim(),
      email: $("reg-email").value.trim(),
      username: $("reg-username").value.trim(),
      password: $("reg-password").value
    };

    const rules = [
      ["reg-nombres", "err-reg-nombres", body.nombres.length > 0, "Obligatorio."],
      ["reg-apellidos", "err-reg-apellidos", body.apellidos.length > 0, "Obligatorio."],
      ["reg-num-doc", "err-reg-num-doc", body.numeroDocumento.length > 0, "Obligatorio."],
      ["reg-nacionalidad", "err-reg-nacionalidad", body.nacionalidad.length > 0, "Obligatorio."],
      ["reg-telefono", "err-reg-telefono", body.telefono.length > 0, "Obligatorio."],
      ["reg-email", "err-reg-email", /^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(body.email), "Correo inválido."],
      ["reg-username", "err-reg-username", body.username.length >= 3, "Mínimo 3 caracteres."],
      ["reg-password", "err-reg-password", body.password.length >= 6, "Mínimo 6 caracteres."]
    ];

    let ok = true;
    rules.forEach(([inputId, errId, valid, msg]) => {
      $(inputId).classList.toggle("input-error", !valid);
      $(errId).textContent = valid ? "" : msg;
      if (!valid) ok = false;
    });
    if (!ok) return;

    const btn = $("btn-registro");
    btn.disabled = true;
    try {
      const session = await apiRequest("./api/auth/registro", {
        method: "POST",
        body,
        skipAuthReset: true
      });
      guardarSesion(session);
      await iniciarPortalAutenticado();
    } catch (err) {
      setInlineAlert("reg-alert", err.message || "No se pudo completar el registro.");
    } finally {
      btn.disabled = false;
    }
  }

  // ---------- Menú lateral agrupado por rol (FrmPrincipal.cs) ----------
  function construirSidebarPorRol(rol) {
    let grupos = [];
    if (rol === "Cliente") {
      grupos = [
        {
          titulo: "MI ESTADÍA",
          items: [
            { id: "inicio", label: "Inicio", icon: "home" },
            { id: "suites", label: "Explorar suites", icon: "compass" },
            { id: "mis-reservas", label: "Mis reservaciones", icon: "calendar" }
          ]
        },
        {
          titulo: "SERVICIOS",
          items: [
            { id: "restaurante", label: "Restaurante", icon: "utensils" }
          ]
        }
      ];
    } else if (rol === "Recepcionista") {
      grupos = [
        {
          titulo: "OPERACIÓN",
          items: [
            { id: "inicio", label: "Inicio", icon: "home" },
            { id: "recepcion", label: "Recepción", icon: "key" },
            { id: "nueva-reserva", label: "Nueva reservación", icon: "plus" },
            { id: "habitaciones", label: "Habitaciones", icon: "bed" }
          ]
        },
        {
          titulo: "RESTAURANTE",
          items: [
            { id: "restaurante", label: "Pedidos y comandas", icon: "utensils" }
          ]
        },
        {
          titulo: "GESTIÓN",
          items: [
            { id: "clientes", label: "Clientes", icon: "users" },
            { id: "reportes", label: "Reportes", icon: "chart" }
          ]
        }
      ];
    } else {
      grupos = [
        {
          titulo: "OPERACIÓN",
          items: [
            { id: "inicio", label: "Inicio", icon: "home" },
            { id: "recepcion", label: "Recepción", icon: "key" },
            { id: "nueva-reserva", label: "Nueva reservación", icon: "plus" },
            { id: "habitaciones", label: "Habitaciones", icon: "bed" }
          ]
        },
        {
          titulo: "RESTAURANTE",
          items: [
            { id: "restaurante", label: "Pedidos y comandas", icon: "utensils" },
            { id: "platillos", label: "Catálogo de platillos", icon: "book" }
          ]
        },
        {
          titulo: "ADMINISTRACIÓN",
          items: [
            { id: "clientes", label: "Clientes", icon: "users" },
            { id: "tipos", label: "Tipos de habitación", icon: "layers" },
            { id: "reportes", label: "Reportes", icon: "chart" },
            { id: "auditoria", label: "Auditoría", icon: "clock" },
            { id: "usuarios", label: "Usuarios", icon: "shield" }
          ]
        }
      ];
    }

    const nav = $("sidebar-nav");
    nav.innerHTML = grupos.map((g) => `
      <div class="nav-section">
        <div class="nav-section-label">${escapeHtml(g.titulo)}</div>
        ${g.items.map((it) => `
          <button type="button" class="nav-item" data-view="${it.id}" title="${escapeHtml(it.label)}">
            <svg class="nav-icon" viewBox="0 0 24 24">${ICONS[it.icon]}</svg>
            <span class="nav-item-text">${escapeHtml(it.label)}</span>
          </button>`).join("")}
      </div>`).join("");

    nav.querySelectorAll(".nav-item").forEach((btn) => {
      btn.addEventListener("click", () => cambiarVista(btn.dataset.view));
    });
  }

  async function iniciarPortalAutenticado() {
    $("auth-view").classList.add("hidden");
    $("app-shell").classList.remove("hidden");

    const s = state.session;
    $("user-display-name").textContent = s.nombreCompleto || s.username;
    $("user-role-name").textContent = s.rol;

    if (localStorage.getItem(SIDEBAR_KEY) === "1") {
      $("sidebar").classList.add("collapsed");
    }

    construirSidebarPorRol(s.rol);

    const hoy = new Date();
    const salida = new Date(hoy);
    salida.setDate(hoy.getDate() + 2);
    const f1 = formatDateInput(hoy);
    const f2 = formatDateInput(salida);
    $("filtro-inicio").value = f1;
    $("filtro-fin").value = f2;
    $("nr-inicio").value = f1;
    $("nr-fin").value = f2;
    $("rep-desde").value = formatDateInput(new Date(hoy.getFullYear(), hoy.getMonth(), 1));
    $("rep-hasta").value = f2;
    $("rep-anio").value = String(hoy.getFullYear());

    conectarTiempoRealSilencioso();
    await cambiarVista("inicio");
  }

  // ---------- SignalR silencioso ----------
  function conectarTiempoRealSilencioso() {
    if (state.pollTimer) clearInterval(state.pollTimer);
    state.pollTimer = setInterval(() => refrescarVistaActual(), 12000);

    if (!window.signalR) return;
    if (state.hubConnection) state.hubConnection.stop().catch(() => {});

    const conn = new window.signalR.HubConnectionBuilder()
      .withUrl("./hubs/hotel", {
        accessTokenFactory: () => (state.session ? state.session.token : "")
      })
      .withAutomaticReconnect()
      .build();

    ["ReservacionesActualizadas", "HabitacionesActualizadas", "RestauranteActualizado", "DashboardActualizado", "EventoOperativoRegistrado"].forEach((ev) => {
      conn.on(ev, (payload) => {
        if (payload && payload.resumen) {
          const key = `${payload.modulo || ev}:${payload.accion || ""}:${payload.entidadId || ""}:${payload.resumen}`;
          showToast(payload.resumen, false, key);
        }
        try {
          refrescarVistaActual();
        } catch {
          // Ignorar errores transitorios durante refresco en segundo plano
        }
      });
    });

    conn.start().catch(() => {});
    state.hubConnection = conn;
  }

  function refrescarVistaActual() {
    if (!state.session) return;
    const v = state.activeView;
    if (v === "inicio") cargarInicio();
    else if (v === "mis-reservas") cargarMisReservas();
    else if (v === "recepcion") cargarRecepcion();
    else if (v === "habitaciones") cargarHabitaciones();
    else if (v === "restaurante") { cargarEstadiasActivas(); cargarPedidos(); }
  }

  async function cambiarVista(viewId) {
    state.activeView = viewId;
    $("topbar-module-title").textContent = VIEW_TITLES[viewId] || "Hotel Costa Dorada";

    document.querySelectorAll(".nav-item").forEach((b) => {
      b.classList.toggle("active", b.dataset.view === viewId);
    });
    document.querySelectorAll(".view-panel").forEach((p) => {
      p.classList.toggle("hidden", p.id !== `view-${viewId}`);
    });

    switch (viewId) {
      case "inicio": await cargarInicio(); break;
      case "suites": await buscarSuitesDisponibles(); break;
      case "mis-reservas": await cargarMisReservas(); break;
      case "recepcion": await cargarRecepcionInicial(); break;
      case "nueva-reserva": await cargarNuevaReservaInicial(); break;
      case "habitaciones": await cargarHabitaciones(); break;
      case "restaurante": await cargarRestaurante(); break;
      case "platillos": await cargarAdminPlatillos(); break;
      case "clientes": await cargarClientes(); break;
      case "tipos": await cargarTiposHabitacion(); break;
      case "reportes": await cargarReportes(); break;
      case "auditoria": await cargarAuditoria(); break;
      case "usuarios": await cargarUsuarios(); break;
    }
  }

  // ---------- 1. INICIO / DASHBOARD ----------
  async function cargarInicio() {
    const rol = state.session.rol;
    const isStaff = isStaffRole(rol);

    $("hero-title").textContent = isStaff
      ? "Panel Operativo · Hotel Costa Dorada"
      : `Bienvenido, ${state.session.nombreCompleto || state.session.username}`;
    $("hero-subtitle").textContent = isStaff
      ? "Control diario de ocupación, llegadas, salidas y comandas."
      : "Consulte disponibilidad de suites, su folio de estadía y el servicio de restaurante.";

    const actions = $("inicio-quick-actions");
    if (!isStaff) {
      actions.innerHTML = `
        <button type="button" class="btn btn-primary" data-go="suites">Explorar y reservar suite</button>
        <button type="button" class="btn btn-secondary" data-go="mis-reservas">Ver mis reservaciones</button>
        <button type="button" class="btn btn-secondary" data-go="restaurante">Pedir al restaurante</button>`;
    } else {
      actions.innerHTML = `
        <button type="button" class="btn btn-primary" data-go="recepcion">Ir a Recepción</button>
        <button type="button" class="btn btn-secondary" data-go="nueva-reserva">Nueva reservación</button>
        <button type="button" class="btn btn-secondary" data-go="habitaciones">Mapa de habitaciones</button>
        <button type="button" class="btn btn-secondary" data-go="restaurante">Ver comandas</button>`;
    }
    actions.querySelectorAll("[data-go]").forEach((b) => {
      b.addEventListener("click", () => cambiarVista(b.dataset.go));
    });

    if (isStaff) {
      try {
        const [kpi, reservas] = await Promise.all([
          apiRequest("./api/reportes/dashboard"),
          apiRequest("./api/reservaciones")
        ]);
        $("inicio-kpis").innerHTML = [
          ["Ocupación actual", `${Number(kpi.porcentajeOcupacion || 0).toFixed(1)}%`, false],
          ["Llegadas pendientes hoy", kpi.llegadasPendientesHoy, false],
          ["Salidas programadas hoy", kpi.salidasProgramadasHoy, false],
          ["Ingresos del mes", formatCRC(kpi.ingresosDelMes), true]
        ].map(([lbl, val, acc]) => `
          <div class="kpi-card">
            <div class="kpi-label">${escapeHtml(lbl)}</div>
            <div class="kpi-value ${acc ? "accent" : ""}">${escapeHtml(val)}</div>
          </div>`).join("");

        const limpieza = kpi.habitacionesEnLimpieza || 0;
        const cocina = kpi.pedidosActivosCocina || 0;
        $("inicio-status-dot").classList.toggle("warn", limpieza > 0 || cocina > 0);
        $("inicio-status-text").textContent = `${kpi.habitacionesDisponibles} disponibles · ${kpi.habitacionesOcupadas} ocupadas · ${limpieza} en limpieza · ${cocina} pedidos activos en cocina`;

        renderTablaReservasCompacta((reservas || []).slice(0, 6));
        $("inicio-right-title").textContent = "Distribución de habitaciones";
        renderDonutHabitaciones(kpi);
      } catch (err) {
        showToast(err.message, true);
      }
    } else {
      try {
        const [reservas, suites, pedidos] = await Promise.all([
          apiRequest("./api/reservaciones"),
          apiRequest("./api/habitaciones?soloActivas=true"),
          apiRequest("./api/restaurante/pedidos")
        ]);
        const lista = Array.isArray(reservas) ? reservas : [];
        const enCurso = lista.filter((r) => r.estado === "EnCurso").length;
        const espera = lista.filter((r) => r.estado === "Confirmada" || r.estado === "PendientePago").length;
        const saldo = lista.reduce((a, r) => a + (r.estado !== "Cancelada" ? Number(r.saldoPendiente || 0) : 0), 0);
        const activosRest = (pedidos || []).filter((p) => p.estadoPedido !== "Entregado" && p.estadoPedido !== "Cancelado").length;

        $("inicio-kpis").innerHTML = [
          ["Estadías en curso", enCurso, false],
          ["En espera de llegada", espera, false],
          ["Pedidos en restaurante", activosRest, false],
          ["Saldo pendiente", formatCRC(saldo), true]
        ].map(([lbl, val, acc]) => `
          <div class="kpi-card">
            <div class="kpi-label">${escapeHtml(lbl)}</div>
            <div class="kpi-value ${acc ? "accent" : ""}">${escapeHtml(val)}</div>
          </div>`).join("");

        $("inicio-status-dot").classList.toggle("warn", espera > 0 && enCurso === 0);
        $("inicio-status-text").textContent = enCurso > 0
          ? "Su estadía está activa. Puede ordenar del restaurante directamente a su habitación."
          : (espera > 0 ? "Tiene reservación en espera de llegada. Recepción activará sus consumos al confirmar su ingreso." : `${(suites || []).length} suites disponibles en Playa Conchal.`);

        renderTablaReservasCompacta(lista.slice(0, 6));
        $("inicio-right-title").textContent = "Suite destacada";
        $("inicio-right-body").innerHTML = `
          <div class="featured-suite-box">
            <img src="./assets/habitaciones/hab_303.jpg" alt="Suite Presidencial 303" onerror="this.onerror=null;this.src='./assets/suite_presidencial.jpg';" />
            <div class="featured-suite-meta">
              <strong>Suite Presidencial · Hab. 303</strong>
              Vista panorámica al mar, jacuzzi privado y servicio directo a la habitación.
            </div>
          </div>`;
      } catch (err) {
        showToast(err.message, true);
      }
    }
  }

  function renderTablaReservasCompacta(lista) {
    const wrap = $("inicio-recent-table");
    if (!lista.length) {
      wrap.innerHTML = `<div class="empty-box">No hay reservaciones recientes.</div>`;
      return;
    }
    wrap.innerHTML = `
      <table class="wf-table">
        <thead><tr><th>Código</th><th>Huésped</th><th>Hab.</th><th>Entrada</th><th>Estado</th><th>Saldo</th></tr></thead>
        <tbody>
          ${lista.map((r) => {
            const c = reservaStatusChip(r.estado);
            return `<tr>
              <td><strong>${escapeHtml(r.codigo)}</strong></td>
              <td>${escapeHtml(r.clienteNombreCompleto || "")}</td>
              <td>${escapeHtml(r.habitacionNumero || "—")}</td>
              <td>${escapeHtml(r.fechaInicio)}</td>
              <td><span class="status-chip ${c.cls}">${escapeHtml(c.label)}</span></td>
              <td>${formatCRC(r.saldoPendiente)}</td>
            </tr>`;
          }).join("")}
        </tbody>
      </table>`;
  }

  function renderDonutHabitaciones(kpi) {
    const items = [
      { label: "Disponibles", val: kpi.habitacionesDisponibles || 0, color: "#2D7A59" },
      { label: "Ocupadas", val: kpi.habitacionesOcupadas || 0, color: "#3A6F8A" },
      { label: "Reservadas", val: kpi.habitacionesReservadas || 0, color: "#A67C52" },
      { label: "Limpieza", val: kpi.habitacionesEnLimpieza || 0, color: "#C07D24" },
      { label: "Mant./Bloq.", val: (kpi.habitacionesEnMantenimiento || 0) + (kpi.habitacionesBloqueadas || 0), color: "#B8473F" }
    ];
    const total = Math.max(1, items.reduce((a, b) => a + b.val, 0));
    let offset = 0;
    const r = 42;
    const circ = 2 * Math.PI * r;

    const segs = items.filter((i) => i.val > 0).map((i) => {
      const len = (i.val / total) * circ;
      const svg = `<circle cx="60" cy="60" r="${r}" fill="transparent" stroke="${i.color}" stroke-width="18" stroke-dasharray="${len} ${circ - len}" stroke-dashoffset="${-offset}" transform="rotate(-90 60 60)"/>`;
      offset += len;
      return svg;
    }).join("");

    $("inicio-right-body").innerHTML = `
      <div class="donut-wrap">
        <svg width="120" height="120" viewBox="0 0 120 120">
          <circle cx="60" cy="60" r="${r}" fill="transparent" stroke="#EFECE5" stroke-width="18"/>
          ${segs}
          <text x="60" y="64" text-anchor="middle" font-size="16" font-weight="700" fill="#23211E">${kpi.totalHabitacionesActivas || total}</text>
        </svg>
        <div class="donut-legend">
          ${items.map((i) => `
            <div class="legend-item">
              <span class="legend-swatch" style="background:${i.color}"></span>
              <span>${escapeHtml(i.label)}: <strong>${i.val}</strong></span>
            </div>`).join("")}
        </div>
      </div>`;
  }

  // ---------- 2. EXPLORAR SUITES Y RESERVAR (Cliente) ----------
  async function buscarSuitesDisponibles() {
    const inicio = $("filtro-inicio").value;
    const fin = $("filtro-fin").value;
    const huespedes = Number($("filtro-huespedes").value || 2);
    if (!inicio || !fin || fin <= inicio) {
      showToast("La salida debe ser posterior a la entrada.", true);
      return;
    }

    const grid = $("suites-grid");
    grid.innerHTML = `<div class="empty-box">Consultando disponibilidad...</div>`;
    try {
      const data = await apiRequest(`./api/habitaciones/disponibles?fechaInicio=${encodeURIComponent(inicio)}&fechaFin=${encodeURIComponent(fin)}&huespedes=${huespedes}`);
      state.suites = Array.isArray(data) ? data : [];
      renderSuites();
    } catch (err) {
      grid.innerHTML = `<div class="empty-box">${escapeHtml(err.message)}</div>`;
    }
  }

  function renderSuites() {
    const grid = $("suites-grid");
    if (!state.suites.length) {
      grid.innerHTML = `<div class="empty-box">No hay suites disponibles para ese rango de fechas.</div>`;
      return;
    }

    grid.innerHTML = state.suites.map((h) => {
      const sel = state.selectedSuite && state.selectedSuite.id === h.id;
      const amen = [];
      if (h.tieneVistaMar) amen.push("Vista al mar");
      if (h.tieneJacuzzi) amen.push("Jacuzzi");
      if (h.tieneWifi6) amen.push("Wi-Fi 6");
      if (h.tieneFrigobar) amen.push("Frigobar");

      return `
        <article class="suite-card ${sel ? "selected" : ""}">
          <div class="card-media">
            <img src="./assets/habitaciones/hab_${encodeURIComponent(h.numero)}.jpg" alt="Hab. ${escapeHtml(h.numero)}" onerror="this.onerror=null;this.src='./assets/suite_ejecutiva.jpg';" />
            <span class="badge-tl">Hab. ${escapeHtml(h.numero)} · Piso ${h.piso}</span>
            <span class="badge-br">${formatCRC(h.precioBasePorNoche)} / noche</span>
          </div>
          <div class="card-body">
            <h3 class="card-title">${escapeHtml(h.tipoHabitacionNombre || "Suite")}</h3>
            <div class="card-meta">Hasta ${h.capacidadAdultos} adultos · ${h.capacidadNinos} niños</div>
            <div class="card-meta">${escapeHtml(amen.join(" · ") || "Estándar")}</div>
            <div class="card-footer">
              <button type="button" class="btn ${sel ? "btn-primary" : "btn-secondary"} btn-block btn-select-suite" data-id="${h.id}">
                ${sel ? "Seleccionada" : "Cotizar y seleccionar"}
              </button>
            </div>
          </div>
        </article>`;
    }).join("");

    grid.querySelectorAll(".btn-select-suite").forEach((b) => {
      b.addEventListener("click", () => seleccionarYCotizarSuite(Number(b.dataset.id)));
    });
  }

  async function seleccionarYCotizarSuite(habitacionId) {
    const suite = state.suites.find((x) => x.id === habitacionId);
    if (!suite) return;
    state.selectedSuite = suite;
    renderSuites();

    try {
      const q = await apiRequest("./api/reservaciones/cotizar", {
        method: "POST",
        body: {
          habitacionId: suite.id,
          clienteId: state.session.clienteId,
          fechaInicio: $("filtro-inicio").value,
          fechaFin: $("filtro-fin").value,
          cantidadHuespedes: Number($("filtro-huespedes").value || 2)
        }
      });
      state.quote = q;
      $("quote-empty").classList.add("hidden");
      $("quote-details").classList.remove("hidden");
      $("q-suite-title").textContent = `Hab. ${q.habitacionNumero} (${q.tipoHabitacion})`;
      $("q-temporada").textContent = q.detalleTemporada || "Estándar";
      $("q-fechas").textContent = `${$("filtro-inicio").value} → ${$("filtro-fin").value} (${q.noches} noches)`;
      $("q-tarifa-base").textContent = formatCRC(q.tarifaBasePorNoche);
      $("q-subtotal").textContent = formatCRC(q.subtotalHospedaje);
      $("row-recargo-temp").classList.toggle("hidden", !(q.recargoTemporada > 0));
      $("q-recargo-temp").textContent = formatCRC(q.recargoTemporada);
      $("row-personas-extra").classList.toggle("hidden", !(q.recargoPersonasExtra > 0));
      $("q-personas-extra").textContent = formatCRC(q.recargoPersonasExtra);
      $("row-descuento").classList.toggle("hidden", !(q.descuentoCliente > 0));
      $("q-descuento").textContent = "-" + formatCRC(q.descuentoCliente);
      $("q-impuestos").textContent = formatCRC(q.impuestos);
      $("q-total").textContent = formatCRC(q.costoTotal);
      $("q-anticipo").textContent = formatCRC(q.montoAnticipoRequerido);
    } catch (err) {
      showToast(err.message, true);
    }
  }

  async function confirmarReservacionCliente() {
    if (!state.selectedSuite || !state.quote) return;
    const pagar = $("chk-pagar-anticipo").checked;
    const metodo = $("reserva-metodo-pago").value;
    const refInput = $("reserva-referencia").value.trim();
    const referencia = pagar && metodo !== "Efectivo" ? (refInput || generarReferencia("WEB")) : null;

    const btn = $("btn-confirmar-reserva");
    btn.disabled = true;
    try {
      const res = await apiRequest("./api/reservaciones", {
        method: "POST",
        body: {
          clienteId: state.session.clienteId,
          habitacionId: state.selectedSuite.id,
          fechaInicio: $("filtro-inicio").value,
          fechaFin: $("filtro-fin").value,
          cantidadHuespedes: Number($("filtro-huespedes").value || 2),
          observaciones: $("reserva-observaciones").value.trim() || null,
          confirmarConAnticipo: pagar,
          montoAnticipoPagado: pagar ? state.quote.montoAnticipoRequerido : null,
          metodoPagoAnticipo: pagar ? metodo : null,
          referenciaPagoAnticipo: referencia
        }
      });
      showToast(`Reservación ${res.codigo} creada (En espera de llegada).`);
      state.selectedSuite = null;
      state.quote = null;
      $("quote-details").classList.add("hidden");
      $("quote-empty").classList.remove("hidden");
      $("reserva-referencia").value = "";
      $("reserva-observaciones").value = "";
      await cambiarVista("mis-reservas");
    } catch (err) {
      showToast(err.message, true);
    } finally {
      btn.disabled = false;
    }
  }

  // ---------- 3. MIS RESERVACIONES (Cliente) ----------
  async function cargarMisReservas() {
    const est = $("filtro-mis-res-estado").value;
    const qs = est ? `?estado=${encodeURIComponent(est)}` : "";
    try {
      const data = await apiRequest(`./api/reservaciones${qs}`);
      state.misReservas = Array.isArray(data) ? data : [];
      const wrap = $("mis-reservas-table");
      if (!state.misReservas.length) {
        wrap.innerHTML = `<div class="empty-box">No tiene reservaciones en este estado.</div>`;
        $("mis-res-folio").classList.add("hidden");
        $("mis-res-empty").classList.remove("hidden");
        return;
      }

      wrap.innerHTML = `
        <table class="wf-table">
          <thead><tr><th>Código</th><th>Hab.</th><th>Entrada</th><th>Salida</th><th>Estado</th><th>Total</th><th>Saldo</th></tr></thead>
          <tbody>
            ${state.misReservas.map((r) => {
              const c = reservaStatusChip(r.estado);
              const sel = r.id === state.selectedMiReservaId ? "selected" : "";
              return `<tr class="selectable ${sel}" data-id="${r.id}">
                <td><strong>${escapeHtml(r.codigo)}</strong></td>
                <td>${escapeHtml(r.habitacionNumero || "—")}</td>
                <td>${escapeHtml(r.fechaInicio)}</td>
                <td>${escapeHtml(r.fechaFin)}</td>
                <td><span class="status-chip ${c.cls}">${escapeHtml(c.label)}</span></td>
                <td>${formatCRC(r.costoTotal)}</td>
                <td>${formatCRC(r.saldoPendiente)}</td>
              </tr>`;
            }).join("")}
          </tbody>
        </table>`;

      wrap.querySelectorAll("tr.selectable").forEach((tr) => {
        tr.addEventListener("click", () => seleccionarMiReserva(Number(tr.dataset.id)));
      });

      const currentId = state.misReservas.some((x) => x.id === state.selectedMiReservaId)
        ? state.selectedMiReservaId
        : state.misReservas[0].id;
      await seleccionarMiReserva(currentId);
    } catch (err) {
      showToast(err.message, true);
    }
  }

  async function seleccionarMiReserva(id) {
    state.selectedMiReservaId = id;
    $("mis-reservas-table").querySelectorAll("tr.selectable").forEach((tr) => {
      tr.classList.toggle("selected", Number(tr.dataset.id) === id);
    });

    const r = state.misReservas.find((x) => x.id === id);
    if (!r) return;

    try {
      const f = await apiRequest(`./api/reservaciones/${id}/estado-cuenta`);
      $("mis-res-empty").classList.add("hidden");
      $("mis-res-folio").classList.remove("hidden");

      $("mis-res-folio-box").innerHTML = `
        <div><strong>${escapeHtml(f.codigo)}</strong> · Hab. ${escapeHtml(f.habitacionNumero)}</div>
        <div>Hospedaje: <strong>${formatCRC(f.costoHospedaje)}</strong> · Restaurante: <strong>${formatCRC(f.totalRestaurante)}</strong></div>
        <div>Total: <strong>${formatCRC(f.totalGeneral)}</strong> · Pagado: <strong>${formatCRC(f.totalPagado)}</strong></div>
        <div>Saldo pendiente: <strong>${formatCRC(f.saldoPendiente)}</strong></div>`;

      const pagos = f.pagos || [];
      $("mis-res-pagos-table").innerHTML = pagos.length
        ? `<table class="wf-table"><thead><tr><th>Comprobante</th><th>Método</th><th>Monto</th></tr></thead><tbody>
            ${pagos.map((p) => `<tr><td>${escapeHtml(p.numeroComprobante || p.tipoComprobante)}</td><td>${escapeHtml(p.metodoPago)}</td><td>${formatCRC(p.monto)}</td></tr>`).join("")}
          </tbody></table>`
        : `<div class="empty-box">Sin pagos registrados.</div>`;

      const canCancel = r.estado === "Confirmada" || r.estado === "PendientePago";
      $("btn-mis-res-cancelar").classList.toggle("hidden", !canCancel);
    } catch (err) {
      showToast(err.message, true);
    }
  }

  // ---------- 4. RECEPCIÓN ENTRADAS Y SALIDAS (FrmCheckInOut.cs) ----------
  async function cargarRecepcionInicial() {
    try {
      const habs = await apiRequest("./api/habitaciones?soloActivas=true");
      const sel = $("rec-hab");
      sel.innerHTML = `<option value="">Todas</option>` + (habs || []).map((h) => `<option value="${h.id}">Hab. ${escapeHtml(h.numero)} (${escapeHtml(h.tipoHabitacionNombre || "")})</option>`).join("");
    } catch {}
    await cargarRecepcion();
  }

  async function cargarRecepcion() {
    const params = new URLSearchParams();
    const b = $("rec-buscar").value.trim();
    const e = $("rec-estado").value;
    const h = $("rec-hab").value;
    if (b) params.set("buscar", b);
    if (e) params.set("estado", e);
    if (h) params.set("habitacionId", h);

    const qs = params.toString() ? `?${params.toString()}` : "";
    try {
      const data = await apiRequest(`./api/reservaciones${qs}`);
      state.recReservas = Array.isArray(data) ? data : [];
      const wrap = $("recepcion-table");
      if (!state.recReservas.length) {
        wrap.innerHTML = `<div class="empty-box">No se encontraron reservaciones.</div>`;
        return;
      }

      wrap.innerHTML = `
        <table class="wf-table">
          <thead><tr><th>Código</th><th>Huésped</th><th>Hab.</th><th>Entrada</th><th>Salida</th><th>Estado</th><th>Saldo</th></tr></thead>
          <tbody>
            ${state.recReservas.map((r) => {
              const c = reservaStatusChip(r.estado);
              const sel = r.id === state.selectedRecId ? "selected" : "";
              return `<tr class="selectable ${sel}" data-id="${r.id}">
                <td><strong>${escapeHtml(r.codigo)}</strong></td>
                <td>${escapeHtml(r.clienteNombreCompleto || "")}</td>
                <td>${escapeHtml(r.habitacionNumero || "—")}</td>
                <td>${escapeHtml(r.fechaInicio)}</td>
                <td>${escapeHtml(r.fechaFin)}</td>
                <td><span class="status-chip ${c.cls}">${escapeHtml(c.label)}</span></td>
                <td>${formatCRC(r.saldoPendiente)}</td>
              </tr>`;
            }).join("")}
          </tbody>
        </table>`;

      wrap.querySelectorAll("tr.selectable").forEach((tr) => {
        tr.addEventListener("click", () => seleccionarReservaRecepcion(Number(tr.dataset.id)));
      });

      const targetId = state.recReservas.some((x) => x.id === state.selectedRecId)
        ? state.selectedRecId
        : state.recReservas[0].id;
      await seleccionarReservaRecepcion(targetId);
    } catch (err) {
      showToast(err.message, true);
    }
  }

  async function seleccionarReservaRecepcion(id) {
    state.selectedRecId = id;
    $("recepcion-table").querySelectorAll("tr.selectable").forEach((tr) => {
      tr.classList.toggle("selected", Number(tr.dataset.id) === id);
    });

    const r = state.recReservas.find((x) => x.id === id);
    if (!r) return;

    $("rec-llaves").value = r.llavesAsignadas || `LLAVE-${r.habitacionNumero || id}A`;
    $("rec-acomp").value = r.acompanantes || "";
    $("rec-abono-monto").value = Number(r.saldoPendiente || 0).toFixed(2);

    const hoyStr = formatDateInput(new Date());
    const enVentana = hoyStr >= r.fechaInicio && hoyStr < r.fechaFin;
    const banner = $("rec-step-banner");
    banner.classList.remove("hidden");

    if (r.estado === "PendientePago") {
      banner.textContent = "Paso siguiente: registre un abono o confirme la reserva antes de confirmar la llegada.";
    } else if (r.estado === "Confirmada" && !enVentana) {
      banner.textContent = `Fuera de fechas de llegada (${r.fechaInicio} al ${r.fechaFin}). El registro de ingreso solo se habilita dentro de esas fechas.`;
    } else if (r.estado === "Confirmada") {
      banner.textContent = "Listo para registrar ingreso: verifique llaves magnéticas y pulse 'Confirmar llegada'.";
    } else if (r.estado === "EnCurso") {
      banner.textContent = "Estadía en curso: puede registrar abonos o completar la salida cuando todos los pedidos estén entregados.";
    } else {
      banner.textContent = `Reservación ${reservaStatusChip(r.estado).label.toLowerCase()} (solo lectura).`;
    }

    $("btn-rec-confirmar").disabled = r.estado !== "PendientePago";
    $("btn-rec-checkin").disabled = r.estado !== "Confirmada";
    $("btn-rec-cancelar").disabled = !(r.estado === "Confirmada" || r.estado === "PendientePago");
    $("btn-rec-abono").disabled = r.estado === "Cancelada" || r.estado === "Completada";
    $("btn-rec-checkout").disabled = r.estado !== "EnCurso";

    try {
      const f = await apiRequest(`./api/reservaciones/${id}/estado-cuenta`);
      $("rec-folio-box").innerHTML = `
        <div><strong>Reserva: ${escapeHtml(f.codigo)}</strong> | Hab.: ${escapeHtml(f.habitacionNumero)} | Estado: ${escapeHtml(reservaStatusChip(f.estado).label)}</div>
        <div>Huésped: ${escapeHtml(f.clienteNombre)}</div>
        <div>Hospedaje: ${formatCRC(f.costoHospedaje)} | Rest.: ${formatCRC(f.totalRestaurante)} | Ajustes: ${formatCRC(f.ajustesCheckOut)}</div>
        <div><strong>TOTAL: ${formatCRC(f.totalGeneral)}</strong> | PAGADO: ${formatCRC(f.totalPagado)}</div>
        <div><strong>SALDO PENDIENTE: ${formatCRC(f.saldoPendiente)}</strong></div>`;

      const pagos = f.pagos || [];
      $("rec-tab-pagos").innerHTML = pagos.length
        ? `<table class="wf-table"><thead><tr><th>Fecha</th><th>Monto</th><th>Método</th><th>Tipo</th><th>Comprobante</th></tr></thead><tbody>
            ${pagos.map((p) => `<tr><td>${escapeHtml(String(p.fechaPago || "").slice(0, 16).replace("T", " "))}</td><td>${formatCRC(p.monto)}</td><td>${escapeHtml(p.metodoPago)}</td><td>${escapeHtml(p.tipoComprobante)}</td><td>${escapeHtml(p.numeroComprobante || "—")}</td></tr>`).join("")}
          </tbody></table>`
        : `<div class="empty-box">Sin pagos registrados.</div>`;

      const pedidos = f.pedidos || [];
      $("rec-tab-consumos").innerHTML = pedidos.length
        ? `<table class="wf-table"><thead><tr><th>#</th><th>Entrega</th><th>Estado</th><th>Total</th></tr></thead><tbody>
            ${pedidos.map((p) => `<tr><td>#${p.id}</td><td>${p.esRoomService ? "Habitación" : "Mesa " + escapeHtml(p.numeroMesa || "")}</td><td>${escapeHtml(pedidoStatusChip(p.estadoPedido).label)}</td><td>${formatCRC(p.total)}</td></tr>`).join("")}
          </tbody></table>`
        : `<div class="empty-box">Sin consumos de restaurante.</div>`;
    } catch (err) {
      showToast(err.message, true);
    }
  }

  // ---------- 5. NUEVA RESERVACIÓN (Staff) ----------
  async function cargarNuevaReservaInicial() {
    try {
      const clientes = await apiRequest("./api/clientes");
      state.clientes = Array.isArray(clientes) ? clientes : [];
      $("nr-cliente").innerHTML = state.clientes
        .map((c) => `<option value="${c.id}">${escapeHtml(c.nombres)} ${escapeHtml(c.apellidos)} (${escapeHtml(c.numeroDocumento)})</option>`)
        .join("");
    } catch {}
    await buscarNuevaReservaDisponibles();
  }

  async function buscarNuevaReservaDisponibles() {
    const f1 = $("nr-inicio").value;
    const f2 = $("nr-fin").value;
    const h = Number($("nr-huespedes").value || 2);
    try {
      const data = await apiRequest(`./api/habitaciones/disponibles?fechaInicio=${encodeURIComponent(f1)}&fechaFin=${encodeURIComponent(f2)}&huespedes=${h}`);
      state.nrRooms = Array.isArray(data) ? data : [];
      const wrap = $("nr-rooms-table");
      if (!state.nrRooms.length) {
        wrap.innerHTML = `<div class="empty-box">Sin habitaciones disponibles en esas fechas.</div>`;
        return;
      }
      wrap.innerHTML = `
        <table class="wf-table">
          <thead><tr><th>Hab.</th><th>Piso</th><th>Tipo</th><th>Capacidad</th><th>Tarifa / noche</th></tr></thead>
          <tbody>
            ${state.nrRooms.map((r) => `<tr class="selectable" data-id="${r.id}">
              <td><strong>${escapeHtml(r.numero)}</strong></td>
              <td>${r.piso}</td>
              <td>${escapeHtml(r.tipoHabitacionNombre || "")}</td>
              <td>${r.capacidadAdultos} ad. / ${r.capacidadNinos} ni.</td>
              <td>${formatCRC(r.precioBasePorNoche)}</td>
            </tr>`).join("")}
          </tbody>
        </table>`;
      wrap.querySelectorAll("tr.selectable").forEach((tr) => {
        tr.addEventListener("click", () => cotizarNuevaReserva(Number(tr.dataset.id)));
      });
    } catch (err) {
      showToast(err.message, true);
    }
  }

  async function cotizarNuevaReserva(habitacionId) {
    state.nrSelectedRoom = state.nrRooms.find((r) => r.id === habitacionId) || null;
    $("nr-rooms-table").querySelectorAll("tr.selectable").forEach((tr) => {
      tr.classList.toggle("selected", Number(tr.dataset.id) === habitacionId);
    });
    const clienteId = Number($("nr-cliente").value || 0);
    if (!state.nrSelectedRoom || !clienteId) return;

    try {
      const q = await apiRequest("./api/reservaciones/cotizar", {
        method: "POST",
        body: {
          habitacionId,
          clienteId,
          fechaInicio: $("nr-inicio").value,
          fechaFin: $("nr-fin").value,
          cantidadHuespedes: Number($("nr-huespedes").value || 2)
        }
      });
      state.nrQuote = q;
      $("nr-quote-box").innerHTML = `
        <div><strong>Hab. ${escapeHtml(q.habitacionNumero)}</strong> · ${escapeHtml(q.tipoHabitacion)}</div>
        <div>${q.noches} noche(s) · Subtotal: ${formatCRC(q.subtotalHospedaje)} · IVA: ${formatCRC(q.impuestos)}</div>
        <div><strong>Total: ${formatCRC(q.costoTotal)}</strong> · Anticipo (30%): <strong>${formatCRC(q.montoAnticipoRequerido)}</strong></div>`;
      $("btn-nr-crear").disabled = false;
    } catch (err) {
      showToast(err.message, true);
    }
  }

  // ---------- 6. HABITACIONES (Staff) ----------
  async function cargarHabitaciones() {
    const est = $("hab-filtro-estado").value;
    const piso = $("hab-filtro-piso").value;
    const qs = est ? `?estado=${encodeURIComponent(est)}` : "";
    try {
      const data = await apiRequest(`./api/habitaciones${qs}`);
      let lista = Array.isArray(data) ? data : [];
      if (piso) lista = lista.filter((h) => String(h.piso) === piso);
      state.habitaciones = lista;

      $("hab-grid").innerHTML = lista.length
        ? lista.map((h) => `
          <article class="room-card">
            <div class="card-media" style="height:125px;">
              <img src="./assets/habitaciones/hab_${encodeURIComponent(h.numero)}.jpg" alt="Hab. ${escapeHtml(h.numero)}" onerror="this.onerror=null;this.src='./assets/suite_ejecutiva.jpg';" />
              <span class="badge-tl">Hab. ${escapeHtml(h.numero)} · Piso ${h.piso}</span>
              <span class="badge-br">${formatCRC(h.precioBasePorNoche)}</span>
            </div>
            <div class="room-card-body">
              <div class="order-card-head">
                <strong>${escapeHtml(h.tipoHabitacionNombre || "Suite")}</strong>
                <span class="status-chip ${habitacionStatusChip(h.estadoOperativo)}">${escapeHtml(habitacionEstadoLabel(h.estadoOperativo))}</span>
              </div>
              <div class="card-meta">${h.capacidadAdultos} adultos · ${h.capacidadNinos} niños</div>
              <div style="display:flex;gap:6px;flex-wrap:wrap;margin-top:4px;">
                ${h.estadoOperativo !== "Disponible" ? `<button type="button" class="btn btn-secondary btn-sm btn-hab-estado" data-id="${h.id}" data-estado="Disponible">Disponible</button>` : ""}
                ${h.estadoOperativo !== "EnLimpieza" ? `<button type="button" class="btn btn-ghost btn-sm btn-hab-estado" data-id="${h.id}" data-estado="EnLimpieza">En limpieza</button>` : ""}
                ${h.estadoOperativo !== "EnMantenimiento" ? `<button type="button" class="btn btn-ghost btn-sm btn-hab-estado" data-id="${h.id}" data-estado="EnMantenimiento">Mant.</button>` : ""}
              </div>
            </div>
          </article>`).join("")
        : `<div class="empty-box">No hay habitaciones para los filtros seleccionados.</div>`;

      $("hab-grid").querySelectorAll(".btn-hab-estado").forEach((b) => {
        b.addEventListener("click", async () => {
          try {
            await apiRequest(`./api/habitaciones/${Number(b.dataset.id)}/estado?estado=${encodeURIComponent(b.dataset.estado)}`, { method: "PATCH" });
            showToast(`Habitación actualizada a ${b.dataset.estado}.`);
            await cargarHabitaciones();
          } catch (err) {
            showToast(err.message, true);
          }
        });
      });
    } catch (err) {
      showToast(err.message, true);
    }
  }

  // ---------- 7. RESTAURANTE ----------
  async function cargarRestaurante() {
    $("rest-orders-title").textContent = isStaffRole(state.session.rol) ? "B. Comandas activas" : "B. Pedidos realizados";
    await Promise.all([cargarMenu(), cargarEstadiasActivas(), cargarPedidos()]);
  }

  async function cargarMenu() {
    try {
      const [cats, dishes] = await Promise.all([
        apiRequest("./api/restaurante/categorias?soloActivas=true"),
        apiRequest("./api/restaurante/platillos?soloDisponibles=true")
      ]);
      state.categorias = Array.isArray(cats) ? cats : [];
      state.platillos = Array.isArray(dishes) ? dishes : [];

      const bar = $("categorias-bar");
      bar.innerHTML = [
        `<button type="button" class="cat-btn ${state.selectedCategoriaId === null ? "active" : ""}" data-cat="">Todos</button>`,
        ...state.categorias.map((c) => `<button type="button" class="cat-btn ${state.selectedCategoriaId === c.id ? "active" : ""}" data-cat="${c.id}">${escapeHtml(c.nombre)}</button>`)
      ].join("");

      bar.querySelectorAll(".cat-btn").forEach((b) => {
        b.addEventListener("click", () => {
          state.selectedCategoriaId = b.dataset.cat ? Number(b.dataset.cat) : null;
          bar.querySelectorAll(".cat-btn").forEach((x) => x.classList.toggle("active", x === b));
          renderPlatillosGrid();
        });
      });
      renderPlatillosGrid();
    } catch (err) {
      showToast(err.message, true);
    }
  }

  function renderPlatillosGrid() {
    const grid = $("platillos-grid");
    const lista = state.selectedCategoriaId === null
      ? state.platillos
      : state.platillos.filter((p) => p.categoriaId === state.selectedCategoriaId);

    grid.innerHTML = lista.length
      ? lista.map((p) => `
        <article class="dish-card">
          <div class="card-media">
            <img src="${escapeHtml(p.imagenUrl ? `./assets/${p.imagenUrl}` : "./assets/cat_platos_fuertes.jpg")}" alt="${escapeHtml(p.nombre)}" onerror="this.onerror=null;this.src='./assets/cat_platos_fuertes.jpg';" />
            <span class="badge-tl">${p.tiempoPreparacionMinutos || 15} min</span>
          </div>
          <div class="card-body">
            <h4 class="card-title">${escapeHtml(p.nombre)}</h4>
            <div class="card-category">${escapeHtml(p.categoriaNombre || "")}</div>
            <div class="card-meta">${escapeHtml(p.descripcion || "")}</div>
            <div class="card-footer">
              <span class="card-price-inline">${formatCRC(p.precio)}</span>
              <button type="button" class="btn btn-secondary btn-sm btn-add-dish" data-id="${p.id}">+ Agregar</button>
            </div>
          </div>
        </article>`).join("")
      : `<div class="empty-box">No hay platillos disponibles en esta categoría.</div>`;

    grid.querySelectorAll(".btn-add-dish").forEach((b) => {
      b.addEventListener("click", () => {
        const platillo = state.platillos.find((p) => p.id === Number(b.dataset.id));
        if (!platillo) return;
        const found = state.cart.find((i) => i.platillo.id === platillo.id);
        if (found) found.cantidad += 1;
        else state.cart.push({ platillo, cantidad: 1 });
        renderCarrito();
      });
    });
  }

  async function cargarEstadiasActivas() {
    try {
      const activas = await apiRequest("./api/reservaciones?estado=EnCurso");
      const lista = Array.isArray(activas) ? activas : [];
      const sel = $("pedido-estadia-select");
      if (!lista.length) {
        sel.innerHTML = `<option value="">Sin estadía en curso</option>`;
        $("no-active-stay-banner").classList.remove("hidden");
      } else {
        $("no-active-stay-banner").classList.add("hidden");
        sel.innerHTML = lista.map((r) => `<option value="${r.id}" data-hab="${escapeHtml(r.habitacionNumero || "")}">Hab. ${escapeHtml(r.habitacionNumero)} · ${escapeHtml(r.clienteNombreCompleto || r.codigo)}</option>`).join("");
      }
      renderCarrito();
    } catch {}
  }

  function renderCarrito() {
    const list = $("cart-items");
    const totals = $("cart-totals");
    const btn = $("btn-enviar-pedido");
    const hasStay = Number($("pedido-estadia-select").value || 0) > 0;

    if (!state.cart.length) {
      list.innerHTML = `<div class="empty-box">Agregue platillos del catálogo para iniciar la orden.</div>`;
      totals.classList.add("hidden");
      btn.disabled = true;
      return;
    }

    list.innerHTML = state.cart.map((i) => `
      <div class="cart-row">
        <div>
          <strong>${escapeHtml(i.platillo.nombre)}</strong>
          <div class="card-meta">${formatCRC(i.platillo.precio)}</div>
        </div>
        <div class="qty-controls">
          <button type="button" class="qty-btn btn-qty" data-id="${i.platillo.id}" data-d="-1">-</button>
          <span>${i.cantidad}</span>
          <button type="button" class="qty-btn btn-qty" data-id="${i.platillo.id}" data-d="1">+</button>
        </div>
      </div>`).join("");

    list.querySelectorAll(".btn-qty").forEach((b) => {
      b.addEventListener("click", () => {
        const idx = state.cart.findIndex((i) => i.platillo.id === Number(b.dataset.id));
        if (idx === -1) return;
        state.cart[idx].cantidad += Number(b.dataset.d);
        if (state.cart[idx].cantidad <= 0) state.cart.splice(idx, 1);
        renderCarrito();
      });
    });

    const esRoom = document.querySelector('input[name="modo-entrega"]:checked').value === "room";
    const subtotal = state.cart.reduce((a, i) => a + i.platillo.precio * i.cantidad, 0);
    const recargo = esRoom ? Math.round(subtotal * 0.10 * 100) / 100 : 0;
    const total = subtotal + recargo;
    const maxPrep = Math.max(...state.cart.map((i) => i.platillo.tiempoPreparacionMinutos || 15));

    totals.classList.remove("hidden");
    $("c-subtotal").textContent = formatCRC(subtotal);
    $("c-recargo").textContent = formatCRC(recargo);
    $("c-total").textContent = formatCRC(total);
    $("c-tiempo").textContent = `${maxPrep + (esRoom ? 10 : 5)} min`;
    btn.textContent = esRoom ? "Cargar a habitación" : "Enviar a cocina";
    btn.disabled = !hasStay;
  }

  async function cargarPedidos() {
    const est = $("filtro-pedido-estado").value;
    const qs = est ? `?estado=${encodeURIComponent(est)}` : "";
    try {
      const data = await apiRequest(`./api/restaurante/pedidos${qs}`);
      state.pedidos = Array.isArray(data) ? data : [];
      const wrap = $("pedidos-list");
      if (!state.pedidos.length) {
        wrap.innerHTML = `<div class="empty-box">No hay pedidos registrados.</div>`;
        return;
      }

      const isStaff = isStaffRole(state.session.rol);
      wrap.innerHTML = state.pedidos.slice(0, 15).map((p) => {
        const chip = pedidoStatusChip(p.estadoPedido);
        const dest = p.esRoomService ? `Hab. ${p.habitacionNumero || "—"}` : `Mesa ${p.numeroMesa || "Salón"}`;
        const dets = (p.detalles || []).map((d) => `${d.cantidad}x ${d.platilloNombre}`).join(", ");
        return `
          <div class="order-card">
            <div class="order-card-head">
              <strong>#${p.id} · ${escapeHtml(dest)}</strong>
              <span class="status-chip ${chip.cls}">${escapeHtml(chip.label)}</span>
            </div>
            <div class="card-meta">${escapeHtml(dets)}</div>
            <div class="order-card-head" style="margin-top:6px;">
              <strong>${formatCRC(p.total)}</strong>
              <div style="display:flex;gap:6px;">
                ${p.estadoPedido === "Recibido" ? `<button type="button" class="btn btn-danger btn-sm btn-cancel-pedido" data-id="${p.id}">Cancelar</button>` : ""}
                ${isStaff && chip.next ? `<button type="button" class="btn btn-primary btn-sm btn-next-pedido" data-id="${p.id}" data-next="${chip.next}">${escapeHtml(chip.nextLabel)}</button>` : ""}
              </div>
            </div>
          </div>`;
      }).join("");

      wrap.querySelectorAll(".btn-next-pedido").forEach((b) => {
        b.addEventListener("click", async () => {
          try {
            await apiRequest(`./api/restaurante/pedidos/${Number(b.dataset.id)}/estado?estado=${encodeURIComponent(b.dataset.next)}`, { method: "PATCH" });
            showToast(`Pedido #${b.dataset.id} actualizado.`);
            await cargarPedidos();
          } catch (err) {
            showToast(err.message, true);
          }
        });
      });

      wrap.querySelectorAll(".btn-cancel-pedido").forEach((b) => {
        b.addEventListener("click", async () => {
          if (!window.confirm(`¿Cancelar el pedido #${b.dataset.id}?`)) return;
          try {
            await apiRequest(`./api/restaurante/pedidos/${Number(b.dataset.id)}/cancelar`, { method: "POST" });
            showToast(`Pedido #${b.dataset.id} cancelado.`);
            await cargarPedidos();
          } catch (err) {
            showToast(err.message, true);
          }
        });
      });
    } catch {}
  }

  // ---------- 8. ADMIN PLATILLOS ----------
  async function cargarAdminPlatillos() {
    try {
      const [cats, dishes] = await Promise.all([
        apiRequest("./api/restaurante/categorias"),
        apiRequest("./api/restaurante/platillos")
      ]);
      state.categorias = cats || [];
      state.platillos = dishes || [];
      $("pl-categoria").innerHTML = state.categorias.map((c) => `<option value="${c.id}">${escapeHtml(c.nombre)}</option>`).join("");

      const wrap = $("admin-platillos-table");
      wrap.innerHTML = `
        <table class="wf-table">
          <thead><tr><th>Platillo</th><th>Categoría</th><th>Precio</th><th>Prep.</th><th>Estado</th></tr></thead>
          <tbody>
            ${state.platillos.map((p) => `<tr class="selectable" data-id="${p.id}">
              <td><strong>${escapeHtml(p.nombre)}</strong></td>
              <td>${escapeHtml(p.categoriaNombre || "")}</td>
              <td>${formatCRC(p.precio)}</td>
              <td>${p.tiempoPreparacionMinutos} min</td>
              <td><span class="status-chip ${p.disponible ? "chip-ok" : "chip-muted"}">${p.disponible ? "Disponible" : "Agotado"}</span></td>
            </tr>`).join("")}
          </tbody>
        </table>`;

      wrap.querySelectorAll("tr.selectable").forEach((tr) => {
        tr.addEventListener("click", () => {
          const p = state.platillos.find((x) => x.id === Number(tr.dataset.id));
          if (!p) return;
          $("pl-id").value = p.id;
          $("pl-nombre").value = p.nombre;
          $("pl-categoria").value = p.categoriaId;
          $("pl-precio").value = p.precio;
          $("pl-tiempo").value = p.tiempoPreparacionMinutos;
          $("pl-desc").value = p.descripcion || "";
          $("pl-disponible").checked = !!p.disponible;
        });
      });
    } catch (err) {
      showToast(err.message, true);
    }
  }

  // ---------- 9. CLIENTES ----------
  async function cargarClientes() {
    const q = $("cli-buscar").value.trim();
    const qs = q ? `?buscar=${encodeURIComponent(q)}` : "";
    try {
      const data = await apiRequest(`./api/clientes${qs}`);
      state.clientes = Array.isArray(data) ? data : [];
      const wrap = $("clientes-table");
      wrap.innerHTML = state.clientes.length
        ? `<table class="wf-table"><thead><tr><th>Documento</th><th>Nombre</th><th>Correo</th><th>Teléfono</th></tr></thead><tbody>
            ${state.clientes.map((c) => `<tr class="selectable" data-id="${c.id}">
              <td>${escapeHtml(c.numeroDocumento)}</td>
              <td><strong>${escapeHtml(c.nombres)} ${escapeHtml(c.apellidos)}</strong></td>
              <td>${escapeHtml(c.email)}</td>
              <td>${escapeHtml(c.telefono)}</td>
            </tr>`).join("")}
          </tbody></table>`
        : `<div class="empty-box">No hay huéspedes registrados.</div>`;

      wrap.querySelectorAll("tr.selectable").forEach((tr) => {
        tr.addEventListener("click", async () => {
          const id = Number(tr.dataset.id);
          const c = state.clientes.find((x) => x.id === id);
          if (!c) return;
          $("cli-id").value = c.id;
          $("cli-nombres").value = c.nombres;
          $("cli-apellidos").value = c.apellidos;
          $("cli-tipo-doc").value = c.tipoDocumento;
          $("cli-num-doc").value = c.numeroDocumento;
          $("cli-nacionalidad").value = c.nacionalidad;
          $("cli-telefono").value = c.telefono;
          $("cli-email").value = c.email;
          try {
            const h = await apiRequest(`./api/clientes/${id}/historial`);
            $("cli-historial-box").innerHTML = `
              <p class="section-block-title">Historial de estadías</p>
              <div class="folio-box">Estadías: <strong>${h.totalEstadias}</strong> · Facturado: <strong>${formatCRC(h.totalFacturadoAcumulado)}</strong></div>`;
          } catch {}
        });
      });
    } catch (err) {
      showToast(err.message, true);
    }
  }

  // ---------- 10. TIPOS DE HABITACIÓN ----------
  async function cargarTiposHabitacion() {
    try {
      const data = await apiRequest("./api/tiposhabitacion");
      state.tiposHabitacion = Array.isArray(data) ? data : [];
      const wrap = $("tipos-table");
      wrap.innerHTML = `<table class="wf-table"><thead><tr><th>Tipo</th><th>Adultos</th><th>Niños</th><th>Tarifa base</th></tr></thead><tbody>
        ${state.tiposHabitacion.map((t) => `<tr class="selectable" data-id="${t.id}">
          <td><strong>${escapeHtml(t.nombre)}</strong></td>
          <td>${t.capacidadAdultos}</td>
          <td>${t.capacidadNinos}</td>
          <td>${formatCRC(t.precioBasePorNoche)}</td>
        </tr>`).join("")}
      </tbody></table>`;

      wrap.querySelectorAll("tr.selectable").forEach((tr) => {
        tr.addEventListener("click", () => {
          const t = state.tiposHabitacion.find((x) => x.id === Number(tr.dataset.id));
          if (!t) return;
          $("tipo-id").value = t.id;
          $("tipo-nombre").value = t.nombre;
          $("tipo-adultos").value = t.capacidadAdultos;
          $("tipo-ninos").value = t.capacidadNinos;
          $("tipo-precio").value = t.precioBasePorNoche;
          $("tipo-desc").value = t.descripcion || "";
        });
      });
    } catch (err) {
      showToast(err.message, true);
    }
  }

  // ---------- 11. REPORTES ----------
  async function cargarReportes() {
    const d = $("rep-desde").value;
    const h = $("rep-hasta").value;
    const anio = Number($("rep-anio").value || 2026);
    try {
      const [ing, ocu, mens, tops] = await Promise.all([
        apiRequest(`./api/reportes/ingresos?fechaInicio=${encodeURIComponent(d)}&fechaFin=${encodeURIComponent(h)}`),
        apiRequest(`./api/reportes/ocupacion-periodo?fechaInicio=${encodeURIComponent(d)}&fechaFin=${encodeURIComponent(h)}`),
        apiRequest(`./api/reportes/ocupacion-mensual/${anio}`),
        apiRequest(`./api/reportes/platillos-top?top=8&fechaInicio=${encodeURIComponent(d)}&fechaFin=${encodeURIComponent(h)}`)
      ]);

      $("rep-kpis").innerHTML = [
        ["Ocupación período", `${Number(ocu.porcentajeOcupacionPeriodo || 0).toFixed(1)}%`],
        ["Pagos recibidos", formatCRC(ing.totalPagosRecibidos)],
        ["Consumos restaurante", formatCRC(ing.totalConsumosRestaurante)],
        ["Transacciones", ing.cantidadTransacciones || 0]
      ].map(([l, v]) => `<div class="kpi-card"><div class="kpi-label">${escapeHtml(l)}</div><div class="kpi-value">${escapeHtml(v)}</div></div>`).join("");

      const listaMens = Array.isArray(mens) ? mens : [];
      const maxFact = Math.max(1, ...listaMens.map((m) => Number(m.totalFacturado || 0)));
      $("rep-mensual-chart").innerHTML = listaMens.length
        ? listaMens.map((m) => `
          <div class="bar-row">
            <span>${escapeHtml(m.mesNombre)}</span>
            <div class="bar-track"><div class="bar-fill" style="width:${Math.round((Number(m.totalFacturado || 0) / maxFact) * 100)}%"></div></div>
            <strong>${formatCRC(m.totalFacturado)}</strong>
          </div>`).join("")
        : `<div class="empty-box">Sin datos mensuales para ${anio}.</div>`;

      const listaTop = Array.isArray(tops) ? tops : [];
      $("rep-platillos-table").innerHTML = listaTop.length
        ? `<table class="wf-table"><thead><tr><th>Platillo</th><th>Cant.</th><th>Total</th></tr></thead><tbody>
            ${listaTop.map((p) => `<tr><td>${escapeHtml(p.nombre)}</td><td>${p.cantidadTotalSolicitada}</td><td>${formatCRC(p.montoTotalGenerado)}</td></tr>`).join("")}
          </tbody></table>`
        : `<div class="empty-box">Sin consumos en este período.</div>`;
    } catch (err) {
      showToast(err.message, true);
    }
  }

  // ---------- 12. AUDITORÍA ----------
  async function cargarAuditoria() {
    try {
      const ctx = await apiRequest("./api/reportes/contexto-operativo?maxEventos=50");
      const alertas = ctx.alertas || [];
      $("auditoria-alertas").innerHTML = alertas.length
        ? alertas.map((a) => `<div class="kpi-card"><div class="kpi-label">${escapeHtml(a.titulo)}</div><div class="kpi-value">${a.cantidad}</div><div class="card-meta">${escapeHtml(a.mensaje)}</div></div>`).join("")
        : `<div class="kpi-card"><div class="kpi-label">Estado</div><div class="kpi-value">Normal</div></div>`;

      const evs = ctx.eventosRecientes || [];
      $("auditoria-table").innerHTML = evs.length
        ? `<table class="wf-table"><thead><tr><th>Fecha</th><th>Módulo</th><th>Acción</th><th>Resumen</th><th>Usuario</th></tr></thead><tbody>
            ${evs.map((e) => `<tr>
              <td>${escapeHtml(String(e.fechaUtc || "").slice(0, 19).replace("T", " "))}</td>
              <td>${escapeHtml(e.modulo)}</td>
              <td>${escapeHtml(e.accion)}</td>
              <td>${escapeHtml(e.resumen)}</td>
              <td>${escapeHtml(e.usuario || "Sistema")}</td>
            </tr>`).join("")}
          </tbody></table>`
        : `<div class="empty-box">Aún no hay eventos registrados en la sesión del servidor.</div>`;
    } catch (err) {
      showToast(err.message, true);
    }
  }

  // ---------- 13. USUARIOS ----------
  async function cargarUsuarios() {
    try {
      const data = await apiRequest("./api/auth/usuarios");
      state.usuarios = Array.isArray(data) ? data : [];
      const wrap = $("usuarios-table");
      wrap.innerHTML = `<table class="wf-table"><thead><tr><th>Usuario</th><th>Nombre</th><th>Rol</th><th>Estado</th><th>Acciones</th></tr></thead><tbody>
        ${state.usuarios.map((u) => `<tr>
          <td><strong>${escapeHtml(u.username)}</strong></td>
          <td>${escapeHtml(u.nombreCompleto)}</td>
          <td>${escapeHtml(u.rol)}</td>
          <td><span class="status-chip ${u.activo ? "chip-ok" : "chip-muted"}">${u.activo ? "Activo" : "Inactivo"}</span></td>
          <td style="display:flex;gap:6px;">
            <button type="button" class="btn btn-secondary btn-sm btn-usr-estado" data-id="${u.id}" data-activo="${u.activo}">${u.activo ? "Desactivar" : "Activar"}</button>
            ${u.id !== state.session.usuarioId ? `<button type="button" class="btn btn-danger btn-sm btn-usr-del" data-id="${u.id}">Eliminar</button>` : ""}
          </td>
        </tr>`).join("")}
      </tbody></table>`;

      wrap.querySelectorAll(".btn-usr-estado").forEach((b) => {
        b.addEventListener("click", async () => {
          const nuevo = b.dataset.activo !== "true";
          try {
            await apiRequest(`./api/auth/usuarios/${Number(b.dataset.id)}/estado?activo=${nuevo}`, { method: "PATCH" });
            showToast("Estado de usuario actualizado.");
            await cargarUsuarios();
          } catch (err) {
            showToast(err.message, true);
          }
        });
      });

      wrap.querySelectorAll(".btn-usr-del").forEach((b) => {
        b.addEventListener("click", async () => {
          if (!window.confirm("¿Eliminar este usuario?")) return;
          try {
            await apiRequest(`./api/auth/usuarios/${Number(b.dataset.id)}`, { method: "DELETE" });
            showToast("Usuario eliminado.");
            await cargarUsuarios();
          } catch (err) {
            showToast(err.message, true);
          }
        });
      });
    } catch (err) {
      showToast(err.message, true);
    }
  }

  // ---------- Wiring de eventos ----------
  document.addEventListener("DOMContentLoaded", () => {
    document.querySelectorAll("[data-auth-tab]").forEach((b) => {
      b.addEventListener("click", () => switchAuthTab(b.dataset.authTab));
    });
    $("login-form").addEventListener("submit", onLoginSubmit);
    $("registro-form").addEventListener("submit", onRegistroSubmit);
    $("btn-logout").addEventListener("click", () => cerrarSesion());

    $("btn-menu-toggle").addEventListener("click", () => {
      const sb = $("sidebar");
      sb.classList.toggle("collapsed");
      localStorage.setItem(SIDEBAR_KEY, sb.classList.contains("collapsed") ? "1" : "0");
    });

    $("btn-inicio-ver-todas").addEventListener("click", () => {
      cambiarVista(isStaffRole(state.session.rol) ? "recepcion" : "mis-reservas");
    });

    // Explorar suites
    $("filter-suites-form").addEventListener("submit", (e) => {
      e.preventDefault();
      state.selectedSuite = null;
      state.quote = null;
      $("quote-details").classList.add("hidden");
      $("quote-empty").classList.remove("hidden");
      buscarSuitesDisponibles();
    });
    $("chk-pagar-anticipo").addEventListener("change", (e) => {
      $("anticipo-pago-fields").classList.toggle("hidden", !e.target.checked);
    });
    $("btn-confirmar-reserva").addEventListener("click", confirmarReservacionCliente);

    // Mis reservaciones
    $("filtro-mis-res-estado").addEventListener("change", cargarMisReservas);
    $("btn-refresh-mis-res").addEventListener("click", cargarMisReservas);
    $("btn-mis-res-cancelar").addEventListener("click", async () => {
      if (!state.selectedMiReservaId || !window.confirm("¿Desea cancelar esta reservación?")) return;
      try {
        await apiRequest(`./api/reservaciones/${state.selectedMiReservaId}/cancelar?motivo=${encodeURIComponent("Cancelada por huésped")}`, { method: "POST" });
        showToast("Reservación cancelada.");
        await cargarMisReservas();
      } catch (err) {
        showToast(err.message, true);
      }
    });

    // Recepción
    $("recepcion-filter-form").addEventListener("submit", (e) => { e.preventDefault(); cargarRecepcion(); });
    $("btn-rec-limpiar").addEventListener("click", () => {
      $("rec-buscar").value = "";
      $("rec-estado").value = "";
      $("rec-hab").value = "";
      cargarRecepcion();
    });
    document.querySelectorAll("[data-rec-tab]").forEach((b) => {
      b.addEventListener("click", () => {
        document.querySelectorAll("[data-rec-tab]").forEach((x) => x.classList.toggle("active", x === b));
        $("rec-tab-pagos").classList.toggle("hidden", b.dataset.recTab !== "pagos");
        $("rec-tab-consumos").classList.toggle("hidden", b.dataset.recTab !== "consumos");
      });
    });

    $("btn-rec-confirmar").addEventListener("click", async () => {
      if (!state.selectedRecId) return;
      try {
        await apiRequest(`./api/reservaciones/${state.selectedRecId}/confirmar`, { method: "POST" });
        showToast("Reservación confirmada.");
        await cargarRecepcion();
      } catch (err) {
        showToast(err.message, true);
      }
    });

    $("btn-rec-checkin").addEventListener("click", async () => {
      const r = state.recReservas.find((x) => x.id === state.selectedRecId);
      if (!r) return;
      try {
        await apiRequest("./api/reservaciones/checkin", {
          method: "POST",
          body: {
            reservacionId: r.id,
            llavesAsignadas: $("rec-llaves").value.trim() || `LLAVE-${r.habitacionNumero}A`,
            acompanantes: $("rec-acomp").value.trim() || null,
            observaciones: "Llegada registrada en recepción",
            rowVersion: r.rowVersion || null
          }
        });
        showToast(`Llegada registrada para ${r.codigo}.`);
        await cargarRecepcion();
      } catch (err) {
        showToast(err.message, true);
      }
    });

    $("btn-rec-cancelar").addEventListener("click", async () => {
      if (!state.selectedRecId || !window.confirm("¿Cancelar la reservación seleccionada?")) return;
      try {
        await apiRequest(`./api/reservaciones/${state.selectedRecId}/cancelar?motivo=${encodeURIComponent("Cancelada desde recepción")}`, { method: "POST" });
        showToast("Reservación cancelada.");
        await cargarRecepcion();
      } catch (err) {
        showToast(err.message, true);
      }
    });

    $("btn-rec-abono").addEventListener("click", async () => {
      if (!state.selectedRecId) return;
      const monto = Math.round(Number($("rec-abono-monto").value || 0) * 100) / 100;
      if (monto <= 0) {
        showToast("Ingrese un monto mayor que cero.", true);
        return;
      }
      const metodo = $("rec-abono-metodo").value;
      const refInput = $("rec-abono-ref").value.trim();
      const referencia = metodo !== "Efectivo" ? (refInput || generarReferencia("ABONO")) : null;
      try {
        await apiRequest("./api/pagos", {
          method: "POST",
          body: {
            reservacionId: state.selectedRecId,
            monto,
            metodoPago: metodo,
            referenciaTransaccion: referencia,
            tipoComprobante: "Recibo"
          }
        });
        $("rec-abono-ref").value = "";
        showToast("Abono registrado correctamente.");
        await cargarRecepcion();
      } catch (err) {
        showToast(err.message, true);
      }
    });

    $("btn-rec-checkout").addEventListener("click", async () => {
      const r = state.recReservas.find((x) => x.id === state.selectedRecId);
      if (!r) return;
      const ajustes = Math.round(Number($("rec-co-ajustes").value || 0) * 100) / 100;
      const pagoFinal = Math.round(Math.max(0, Number(r.saldoPendiente || 0) + ajustes) * 100) / 100;
      const metodo = $("rec-abono-metodo").value;
      const refInput = $("rec-abono-ref").value.trim();
      const referencia = pagoFinal > 0 && metodo !== "Efectivo" ? (refInput || generarReferencia("CIERRE")) : null;
      try {
        await apiRequest("./api/reservaciones/checkout", {
          method: "POST",
          body: {
            reservacionId: r.id,
            ajustesCheckOut: ajustes,
            observaciones: $("rec-co-obs").value.trim() || null,
            montoPagoFinal: pagoFinal > 0 ? pagoFinal : null,
            metodoPagoFinal: pagoFinal > 0 ? metodo : null,
            referenciaPagoFinal: referencia,
            tipoComprobante: $("rec-co-comp").value,
            rowVersion: r.rowVersion || null
          }
        });
        $("rec-co-ajustes").value = "0";
        $("rec-co-obs").value = "";
        showToast(`Salida completada para ${r.codigo}.`);
        await cargarRecepcion();
      } catch (err) {
        showToast(err.message, true);
      }
    });

    // Nueva reservación staff
    $("nr-filter-form").addEventListener("submit", (e) => { e.preventDefault(); buscarNuevaReservaDisponibles(); });
    $("nr-chk-anticipo").addEventListener("change", (e) => $("nr-anticipo-fields").classList.toggle("hidden", !e.target.checked));
    $("btn-nr-crear").addEventListener("click", async () => {
      if (!state.nrSelectedRoom || !state.nrQuote) return;
      const pagar = $("nr-chk-anticipo").checked;
      const metodo = $("nr-metodo").value;
      const refInput = $("nr-referencia").value.trim();
      const referencia = pagar && metodo !== "Efectivo" ? (refInput || generarReferencia("WEB")) : null;
      try {
        const res = await apiRequest("./api/reservaciones", {
          method: "POST",
          body: {
            clienteId: Number($("nr-cliente").value),
            habitacionId: state.nrSelectedRoom.id,
            fechaInicio: $("nr-inicio").value,
            fechaFin: $("nr-fin").value,
            cantidadHuespedes: Number($("nr-huespedes").value || 2),
            observaciones: $("nr-obs").value.trim() || null,
            confirmarConAnticipo: pagar,
            montoAnticipoPagado: pagar ? state.nrQuote.montoAnticipoRequerido : null,
            metodoPagoAnticipo: pagar ? metodo : null,
            referenciaPagoAnticipo: referencia
          }
        });
        showToast(`Reservación ${res.codigo} registrada.`);
        state.nrSelectedRoom = null;
        state.nrQuote = null;
        $("nr-referencia").value = "";
        $("nr-obs").value = "";
        $("btn-nr-crear").disabled = true;
        await cambiarVista("recepcion");
      } catch (err) {
        showToast(err.message, true);
      }
    });

    // Habitaciones
    $("hab-filtro-estado").addEventListener("change", cargarHabitaciones);
    $("hab-filtro-piso").addEventListener("change", cargarHabitaciones);
    $("btn-hab-refresh").addEventListener("click", cargarHabitaciones);

    // Restaurante
    document.querySelectorAll('input[name="modo-entrega"]').forEach((r) => {
      r.addEventListener("change", () => {
        const mesa = r.value === "mesa" && r.checked;
        $("campo-numero-mesa").classList.toggle("hidden", !mesa);
        renderCarrito();
      });
    });
    $("btn-vaciar-carrito").addEventListener("click", () => { state.cart = []; renderCarrito(); });
    $("btn-enviar-pedido").addEventListener("click", async () => {
      const selEstadia = $("pedido-estadia-select");
      const reservaId = Number(selEstadia.value || 0);
      if (!reservaId || !state.cart.length) return;
      const esRoom = document.querySelector('input[name="modo-entrega"]:checked').value === "room";
      const habNum = selEstadia.selectedOptions[0]?.dataset?.hab || "";
      const mesaInput = $("pedido-mesa").value.trim();
      const numeroMesa = esRoom ? null : (mesaInput || (habNum ? `Mesa ${habNum}` : "Mesa Salón"));
      $("btn-enviar-pedido").disabled = true;
      try {
        const p = await apiRequest("./api/restaurante/pedidos", {
          method: "POST",
          body: {
            reservacionId: reservaId,
            fechaHoraDeseada: new Date(Date.now() + 20 * 60000).toISOString(),
            esRoomService: esRoom,
            numeroMesa,
            instruccionesEspeciales: $("pedido-instrucciones").value.trim() || null,
            items: state.cart.map((i) => ({ platilloId: i.platillo.id, cantidad: i.cantidad }))
          }
        });
        showToast(`Pedido #${p.id} enviado a cocina.`);
        state.cart = [];
        $("pedido-instrucciones").value = "";
        $("pedido-mesa").value = "";
        await cargarPedidos();
      } catch (err) {
        showToast(err.message, true);
      } finally {
        renderCarrito();
      }
    });
    $("filtro-pedido-estado").addEventListener("change", cargarPedidos);

    // Admin Platillos
    $("btn-pl-nuevo").addEventListener("click", () => {
      $("form-platillo").reset();
      $("pl-id").value = "0";
      $("pl-disponible").checked = true;
    });
    $("form-platillo").addEventListener("submit", async (e) => {
      e.preventDefault();
      const id = Number($("pl-id").value || 0);
      const existing = state.platillos.find((p) => p.id === id);
      const body = {
        id,
        categoriaId: Number($("pl-categoria").value),
        nombre: $("pl-nombre").value.trim(),
        descripcion: $("pl-desc").value.trim() || null,
        precio: Number($("pl-precio").value),
        tiempoPreparacionMinutos: Number($("pl-tiempo").value),
        disponible: $("pl-disponible").checked,
        activo: true,
        imagenUrl: existing ? existing.imagenUrl : null
      };
      try {
        await apiRequest(id > 0 ? `./api/restaurante/platillos/${id}` : "./api/restaurante/platillos", {
          method: id > 0 ? "PUT" : "POST",
          body
        });
        showToast("Platillo guardado.");
        await cargarAdminPlatillos();
      } catch (err) {
        showToast(err.message, true);
      }
    });

    // Clientes
    $("clientes-filter-form").addEventListener("submit", (e) => { e.preventDefault(); cargarClientes(); });
    $("btn-cli-nuevo").addEventListener("click", () => {
      $("form-cliente").reset();
      $("cli-id").value = "0";
      $("cli-historial-box").innerHTML = "";
    });
    $("form-cliente").addEventListener("submit", async (e) => {
      e.preventDefault();
      const id = Number($("cli-id").value || 0);
      const body = {
        id,
        nombres: $("cli-nombres").value.trim(),
        apellidos: $("cli-apellidos").value.trim(),
        tipoDocumento: $("cli-tipo-doc").value,
        numeroDocumento: $("cli-num-doc").value.trim(),
        nacionalidad: $("cli-nacionalidad").value.trim(),
        telefono: $("cli-telefono").value.trim(),
        email: $("cli-email").value.trim()
      };
      try {
        await apiRequest(id > 0 ? `./api/clientes/${id}` : "./api/clientes", {
          method: id > 0 ? "PUT" : "POST",
          body
        });
        showToast("Huésped guardado.");
        await cargarClientes();
      } catch (err) {
        showToast(err.message, true);
      }
    });

    // Tipos habitación
    $("btn-tipo-nuevo").addEventListener("click", () => { $("form-tipo").reset(); $("tipo-id").value = "0"; });
    $("form-tipo").addEventListener("submit", async (e) => {
      e.preventDefault();
      const id = Number($("tipo-id").value || 0);
      const body = {
        id,
        nombre: $("tipo-nombre").value.trim(),
        capacidadAdultos: Number($("tipo-adultos").value),
        capacidadNinos: Number($("tipo-ninos").value),
        precioBasePorNoche: Number($("tipo-precio").value),
        descripcion: $("tipo-desc").value.trim() || null
      };
      try {
        await apiRequest(id > 0 ? `./api/tiposhabitacion/${id}` : "./api/tiposhabitacion", {
          method: id > 0 ? "PUT" : "POST",
          body
        });
        showToast("Tipo de habitación guardado.");
        await cargarTiposHabitacion();
      } catch (err) {
        showToast(err.message, true);
      }
    });

    // Reportes / Auditoría / Usuarios
    $("reportes-filter-form").addEventListener("submit", (e) => { e.preventDefault(); cargarReportes(); });
    $("btn-auditoria-refresh").addEventListener("click", cargarAuditoria);
    $("form-usuario").addEventListener("submit", async (e) => {
      e.preventDefault();
      try {
        await apiRequest("./api/auth/usuarios", {
          method: "POST",
          body: {
            username: $("usr-username").value.trim(),
            password: $("usr-password").value,
            nombreCompleto: $("usr-nombre").value.trim(),
            rol: $("usr-rol").value
          }
        });
        $("form-usuario").reset();
        showToast("Usuario creado correctamente.");
        await cargarUsuarios();
      } catch (err) {
        showToast(err.message, true);
      }
    });

    const saved = cargarSesionGuardada();
    if (saved) {
      state.session = saved;
      iniciarPortalAutenticado();
    }
  });
})();
