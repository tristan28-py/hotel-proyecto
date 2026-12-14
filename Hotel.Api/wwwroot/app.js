(() => {
  "use strict";

  const SESSION_KEY = "hotel_costa_dorada_session_v1";

  const state = {
    session: null,
    activeView: "suites",
    suites: [],
    selectedSuite: null,
    quote: null,
    clientes: [],
    reservas: [],
    categorias: [],
    platillos: [],
    selectedCategoriaId: null,
    cart: [],
    pedidos: [],
    hubConnection: null,
    pollTimer: null
  };

  // ---------- Helpers ----------
  function $(id) {
    return document.getElementById(id);
  }

  function escapeHtml(value) {
    if (value === null || value === undefined) return "";
    return String(value)
      .replace(/&/g, "&amp;")
      .replace(/</g, "&lt;")
      .replace(/>/g, "&gt;")
      .replace(/"/g, "&quot;")
      .replace(/'/g, "&#39;");
  }

  function formatCRC(amount) {
    const num = Number(amount || 0);
    return "₡" + num.toLocaleString("es-CR", { minimumFractionDigits: 0, maximumFractionDigits: 2 });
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

  function showToast(message, isError = false) {
    const container = $("toast-container");
    const el = document.createElement("div");
    el.className = "toast" + (isError ? " error" : "");
    el.textContent = message;
    container.appendChild(el);
    setTimeout(() => {
      el.remove();
    }, 4500);
  }

  function setInlineAlert(elementId, message) {
    const el = $(elementId);
    if (!message) {
      el.textContent = "";
      el.classList.add("hidden");
    } else {
      el.textContent = message;
      el.classList.remove("hidden");
    }
  }

  function estadoReservaMeta(estado) {
    switch (estado) {
      case "Confirmada":
        return { label: "En espera de llegada", cls: "status-info" };
      case "PendientePago":
        return { label: "Pendiente de pago", cls: "status-warn" };
      case "EnCurso":
        return { label: "En curso", cls: "status-ok" };
      case "Completada":
        return { label: "Completada", cls: "status-muted" };
      case "Cancelada":
        return { label: "Cancelada", cls: "status-danger" };
      default:
        return { label: estado || "Desconocido", cls: "status-muted" };
    }
  }

  function estadoPedidoMeta(estado) {
    switch (estado) {
      case "Recibido":
        return { label: "Recibido", cls: "status-info", next: "EnCocina", nextLabel: "Pasar a cocina" };
      case "EnCocina":
        return { label: "En cocina", cls: "status-warn", next: "EnCamino", nextLabel: "Enviar en camino" };
      case "EnCamino":
        return { label: "En camino", cls: "status-info", next: "Entregado", nextLabel: "Marcar entregado" };
      case "Entregado":
        return { label: "Entregado", cls: "status-ok", next: null, nextLabel: null };
      case "Cancelado":
        return { label: "Cancelado", cls: "status-danger", next: null, nextLabel: null };
      default:
        return { label: estado || "—", cls: "status-muted", next: null, nextLabel: null };
    }
  }

  function estadoHabitacionMeta(estado) {
    switch (estado) {
      case "Disponible": return "status-ok";
      case "Ocupada": return "status-info";
      case "Reservada": return "status-info";
      case "Limpieza": return "status-warn";
      case "Mantenimiento":
      case "Bloqueada": return "status-danger";
      default: return "status-muted";
    }
  }

  // ---------- API Client ----------
  async function apiRequest(relativePath, options = {}) {
    const headers = Object.assign({ "Content-Type": "application/json" }, options.headers || {});
    if (state.session && state.session.token) {
      headers["Authorization"] = `Bearer ${state.session.token}`;
    }

    const res = await fetch(relativePath, {
      method: options.method || "GET",
      headers,
      body: options.body !== undefined ? JSON.stringify(options.body) : undefined
    });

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
      const msg = (payload && payload.message) ? payload.message : `Error HTTP ${res.status}`;
      throw new Error(msg);
    }

    return payload && payload.data !== undefined ? payload.data : payload;
  }

  // ---------- Auth & Session ----------
  function guardarSesion(sessionDto) {
    state.session = sessionDto;
    localStorage.setItem(SESSION_KEY, JSON.stringify(sessionDto));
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
    state.quote = null;
    state.selectedSuite = null;
    localStorage.removeItem(SESSION_KEY);
    $("app-shell").classList.add("hidden");
    $("auth-view").classList.remove("hidden");
    if (aviso) showToast(aviso, true);
  }

  function switchAuthTab(tab) {
    document.querySelectorAll("[data-auth-tab]").forEach((btn) => {
      btn.classList.toggle("active", btn.dataset.authTab === tab);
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

    const fields = {
      username: $("reg-username").value.trim(),
      password: $("reg-password").value,
      nombres: $("reg-nombres").value.trim(),
      apellidos: $("reg-apellidos").value.trim(),
      tipoDocumento: $("reg-tipo-doc").value,
      numeroDocumento: $("reg-num-doc").value.trim(),
      nacionalidad: $("reg-nacionalidad").value.trim(),
      telefono: $("reg-telefono").value.trim(),
      email: $("reg-email").value.trim()
    };

    const checks = [
      ["err-reg-username", fields.username.length >= 3, "Mínimo 3 caracteres."],
      ["err-reg-password", fields.password.length >= 6, "Mínimo 6 caracteres."],
      ["err-reg-nombres", fields.nombres.length > 0, "Obligatorio."],
      ["err-reg-apellidos", fields.apellidos.length > 0, "Obligatorio."],
      ["err-reg-num-doc", fields.numeroDocumento.length > 0, "Obligatorio."],
      ["err-reg-nacionalidad", fields.nacionalidad.length > 0, "Obligatorio."],
      ["err-reg-telefono", fields.telefono.length > 0, "Obligatorio."],
      ["err-reg-email", /^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(fields.email), "Correo inválido."]
    ];

    let ok = true;
    checks.forEach(([errId, valid, msg]) => {
      $(errId).textContent = valid ? "" : msg;
      if (!valid) ok = false;
    });
    if (!ok) return;

    const btn = $("btn-registro");
    btn.disabled = true;
    try {
      const session = await apiRequest("./api/auth/registro", {
        method: "POST",
        body: fields,
        skipAuthReset: true
      });
      guardarSesion(session);
      showToast("Cuenta creada correctamente. ¡Bienvenido a Hotel Costa Dorada!");
      await iniciarPortalAutenticado();
    } catch (err) {
      setInlineAlert("reg-alert", err.message || "No se pudo completar el registro.");
    } finally {
      btn.disabled = false;
    }
  }

  // ---------- Portal Initialization ----------
  async function iniciarPortalAutenticado() {
    $("auth-view").classList.add("hidden");
    $("app-shell").classList.remove("hidden");

    const s = state.session;
    const isStaff = isStaffRole(s.rol);
    $("user-display-name").textContent = s.nombreCompleto || s.username;
    $("user-role-badge").textContent = s.rol;

    $("nav-btn-panel").classList.toggle("hidden", !isStaff);
    $("nav-btn-reservas").textContent = isStaff ? "Recepción" : "Mis Reservaciones";
    $("reservas-heading").textContent = isStaff ? "Recepción y Check-in / Check-out" : "Mis Reservaciones";
    $("reservas-subheading").textContent = isStaff
      ? "Confirme llegadas, registre salidas y supervise reservaciones en tiempo real."
      : "Consulte el estado de sus estadías, desglose de folio y acciones disponibles.";

    // Permitir método Efectivo en el selector solo para Staff
    const metodoSel = $("reserva-metodo-pago");
    const hasEfectivo = Array.from(metodoSel.options).some((o) => o.value === "Efectivo");
    if (isStaff && !hasEfectivo) {
      const opt = document.createElement("option");
      opt.value = "Efectivo";
      opt.textContent = "Efectivo (Recepción)";
      metodoSel.appendChild(opt);
    } else if (!isStaff && hasEfectivo) {
      metodoSel.querySelector('option[value="Efectivo"]').remove();
    }

    // Fechas por defecto para buscar disponibilidad
    const hoy = new Date();
    const salida = new Date(hoy);
    salida.setDate(hoy.getDate() + 2);
    $("filtro-inicio").value = formatDateInput(hoy);
    $("filtro-fin").value = formatDateInput(salida);

    if (isStaff && !s.clienteId) {
      $("staff-client-picker").classList.remove("hidden");
      await cargarClientesStaff();
    } else {
      $("staff-client-picker").classList.add("hidden");
    }

    conectarTiempoReal();
    await cambiarVista("suites");
  }

  async function cargarClientesStaff() {
    try {
      const clientes = await apiRequest("./api/clientes");
      state.clientes = Array.isArray(clientes) ? clientes : [];
      const sel = $("reserva-cliente-select");
      sel.innerHTML = state.clientes
        .map((c) => `<option value="${c.id}">${escapeHtml(c.nombres)} ${escapeHtml(c.apellidos)} (${escapeHtml(c.numeroDocumento)})</option>`)
        .join("");
    } catch {
      state.clientes = [];
    }
  }

  // ---------- SignalR + Polling Fallback ----------
  function setLiveBadge(online, label) {
    const badge = $("live-status");
    badge.classList.toggle("offline", !online);
    badge.innerHTML = `<span class="live-dot"></span> ${escapeHtml(label)}`;
  }

  function conectarTiempoReal() {
    if (state.pollTimer) clearInterval(state.pollTimer);
    state.pollTimer = setInterval(() => {
      refrescarVistaSilenciosa();
    }, 10000);

    if (!window.signalR) {
      setLiveBadge(true, "Sincronización activa");
      return;
    }

    if (state.hubConnection) {
      state.hubConnection.stop().catch(() => {});
    }

    const conn = new window.signalR.HubConnectionBuilder()
      .withUrl("./hubs/hotel", {
        accessTokenFactory: () => (state.session ? state.session.token : "")
      })
      .withAutomaticReconnect()
      .build();

    const eventos = [
      "ReservacionesActualizadas",
      "HabitacionesActualizadas",
      "RestauranteActualizado",
      "DashboardActualizado"
    ];

    eventos.forEach((ev) => {
      conn.on(ev, (payload) => {
        if (payload && payload.resumen) {
          showToast(payload.resumen);
        }
        refrescarVistaSilenciosa();
      });
    });

    conn.onreconnecting(() => setLiveBadge(false, "Reconectando..."));
    conn.onreconnected(() => {
      setLiveBadge(true, "En vivo");
      refrescarVistaSilenciosa();
    });
    conn.onclose(() => setLiveBadge(true, "Auto-actualización"));

    conn.start()
      .then(() => setLiveBadge(true, "En vivo"))
      .catch(() => setLiveBadge(true, "Auto-actualización"));

    state.hubConnection = conn;
  }

  function refrescarVistaSilenciosa() {
    if (!state.session) return;
    if (state.activeView === "reservas") cargarReservas();
    else if (state.activeView === "restaurante") {
      cargarEstadiasActivas();
      cargarPedidos();
    }
    else if (state.activeView === "panel" && isStaffRole(state.session.rol)) cargarPanelVivo();
  }

  // ---------- Navigation ----------
  async function cambiarVista(view) {
    state.activeView = view;
    document.querySelectorAll(".nav-pill").forEach((b) => {
      b.classList.toggle("active", b.dataset.view === view);
    });
    ["suites", "reservas", "restaurante", "panel"].forEach((v) => {
      $(`view-${v}`).classList.toggle("hidden", v !== view);
    });

    if (view === "suites") await buscarSuitesDisponibles();
    else if (view === "reservas") await cargarReservas();
    else if (view === "restaurante") await cargarVistaRestaurante();
    else if (view === "panel") await cargarPanelVivo();
  }

  // ---------- Tab 1: Suites & Cotización ----------
  async function buscarSuitesDisponibles() {
    const inicio = $("filtro-inicio").value;
    const fin = $("filtro-fin").value;
    const huespedes = Number($("filtro-huespedes").value || 2);

    if (!inicio || !fin || fin <= inicio) {
      showToast("La fecha de salida debe ser posterior a la de entrada.", true);
      return;
    }

    const grid = $("suites-grid");
    grid.innerHTML = `<div class="empty-state-box">Buscando suites disponibles...</div>`;

    try {
      const data = await apiRequest(
        `./api/habitaciones/disponibles?fechaInicio=${encodeURIComponent(inicio)}&fechaFin=${encodeURIComponent(fin)}&huespedes=${huespedes}`
      );
      state.suites = Array.isArray(data) ? data : [];
      renderSuites();
    } catch (err) {
      grid.innerHTML = `<div class="empty-state-box">${escapeHtml(err.message)}</div>`;
    }
  }

  function renderSuites() {
    const grid = $("suites-grid");
    if (!state.suites.length) {
      grid.innerHTML = `<div class="empty-state-box">No hay suites disponibles para ese rango de fechas y huéspedes. Intente con otras fechas.</div>`;
      return;
    }

    grid.innerHTML = state.suites.map((h) => {
      const selected = state.selectedSuite && state.selectedSuite.id === h.id ? "selected" : "";
      const amenities = [];
      if (h.tieneVistaMar) amenities.push("Vista al mar");
      if (h.tieneJacuzzi) amenities.push("Jacuzzi");
      if (h.tieneWifi6) amenities.push("Wi-Fi 6");
      if (h.tieneFrigobar) amenities.push("Frigobar");

      return `
        <article class="suite-card ${selected}">
          <div class="card-media">
            <img src="./assets/habitaciones/hab_${encodeURIComponent(h.numero)}.jpg"
                 alt="Suite ${escapeHtml(h.numero)}"
                 onerror="this.onerror=null;this.src='./assets/suite_ejecutiva.jpg';" />
            <span class="media-badge">Hab. ${escapeHtml(h.numero)} · Piso ${h.piso}</span>
            <span class="price-badge">${formatCRC(h.precioBasePorNoche)} / noche</span>
          </div>
          <div class="card-body">
            <h3 class="card-title">${escapeHtml(h.tipoHabitacionNombre || "Suite")}</h3>
            <div class="card-meta">Hasta ${h.capacidadAdultos} adultos · ${h.capacidadNinos} niños</div>
            <div class="amenities-row">
              ${amenities.map((a) => `<span class="soft-pill">${escapeHtml(a)}</span>`).join("")}
            </div>
            <div class="card-actions">
              <button type="button" class="btn ${selected ? "btn-primary" : "btn-secondary"} btn-block btn-select-suite" data-id="${h.id}">
                ${selected ? "Seleccionada" : "Cotizar y seleccionar"}
              </button>
            </div>
          </div>
        </article>`;
    }).join("");

    grid.querySelectorAll(".btn-select-suite").forEach((btn) => {
      btn.addEventListener("click", () => seleccionarYCotizarSuite(Number(btn.dataset.id)));
    });
  }

  function obtenerClienteIdParaReserva() {
    if (state.session && state.session.clienteId) return state.session.clienteId;
    const picked = Number($("reserva-cliente-select").value || 0);
    return picked > 0 ? picked : null;
  }

  async function seleccionarYCotizarSuite(habitacionId) {
    const suite = state.suites.find((x) => x.id === habitacionId);
    if (!suite) return;

    const clienteId = obtenerClienteIdParaReserva();
    if (!clienteId) {
      showToast("No hay un perfil de huésped seleccionado para cotizar.", true);
      return;
    }

    state.selectedSuite = suite;
    renderSuites();

    const body = {
      habitacionId: suite.id,
      clienteId,
      fechaInicio: $("filtro-inicio").value,
      fechaFin: $("filtro-fin").value,
      cantidadHuespedes: Number($("filtro-huespedes").value || 2)
    };

    try {
      const q = await apiRequest("./api/reservaciones/cotizar", { method: "POST", body });
      state.quote = q;
      mostrarCotizacion(q);
    } catch (err) {
      showToast(err.message, true);
    }
  }

  function mostrarCotizacion(q) {
    $("quote-empty").classList.add("hidden");
    $("quote-details").classList.remove("hidden");

    $("q-suite-title").textContent = `Hab. ${q.habitacionNumero} · ${q.tipoHabitacion}`;
    $("q-temporada").textContent = q.detalleTemporada || "Tarifa estándar";
    $("q-fechas").textContent = `${$("filtro-inicio").value} → ${$("filtro-fin").value} (${q.noches} noche${q.noches === 1 ? "" : "s"})`;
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
  }

  async function confirmarReservacion() {
    if (!state.selectedSuite || !state.quote) {
      showToast("Primero seleccione una suite.", true);
      return;
    }

    const clienteId = obtenerClienteIdParaReserva();
    if (!clienteId) {
      showToast("Debe indicar un huésped válido.", true);
      return;
    }

    const pagarAnticipo = $("chk-pagar-anticipo").checked;
    const payload = {
      clienteId,
      habitacionId: state.selectedSuite.id,
      fechaInicio: $("filtro-inicio").value,
      fechaFin: $("filtro-fin").value,
      cantidadHuespedes: Number($("filtro-huespedes").value || 2),
      observaciones: $("reserva-observaciones").value.trim() || null,
      confirmarConAnticipo: pagarAnticipo,
      montoAnticipoPagado: pagarAnticipo ? state.quote.montoAnticipoRequerido : 0,
      metodoPagoAnticipo: pagarAnticipo ? $("reserva-metodo-pago").value : null,
      referenciaPagoAnticipo: pagarAnticipo ? ($("reserva-referencia").value.trim() || null) : null
    };

    const btn = $("btn-confirmar-reserva");
    btn.disabled = true;
    try {
      const res = await apiRequest("./api/reservaciones", { method: "POST", body: payload });
      showToast(`Reservación ${res.codigo} registrada (En espera de llegada).`);
      state.selectedSuite = null;
      state.quote = null;
      $("quote-details").classList.add("hidden");
      $("quote-empty").classList.remove("hidden");
      $("reserva-referencia").value = "";
      $("reserva-observaciones").value = "";
      await cambiarVista("reservas");
    } catch (err) {
      showToast(err.message, true);
    } finally {
      btn.disabled = false;
    }
  }

  // ---------- Tab 2: Reservaciones & Recepción ----------
  async function cargarReservas() {
    const stack = $("reservas-list");
    const estadoFiltro = $("filtro-reserva-estado").value;
    const qs = estadoFiltro ? `?estado=${encodeURIComponent(estadoFiltro)}` : "";

    try {
      const data = await apiRequest(`./api/reservaciones${qs}`);
      state.reservas = Array.isArray(data) ? data : [];
      renderReservas();
    } catch (err) {
      stack.innerHTML = `<div class="empty-state-box">${escapeHtml(err.message)}</div>`;
    }
  }

  function renderReservas() {
    const stack = $("reservas-list");
    if (!state.reservas.length) {
      stack.innerHTML = `<div class="empty-state-box">No hay reservaciones registradas con el filtro actual.</div>`;
      return;
    }

    const isStaff = isStaffRole(state.session.rol);

    stack.innerHTML = state.reservas.map((r) => {
      const meta = estadoReservaMeta(r.estado);
      const canCancel = r.estado === "Confirmada" || r.estado === "PendientePago";
      const canCheckIn = isStaff && (r.estado === "Confirmada" || r.estado === "PendientePago");
      const canCheckOut = isStaff && r.estado === "EnCurso";

      return `
        <article class="reserva-card">
          <div class="reserva-top">
            <div>
              <div class="reserva-code">${escapeHtml(r.codigo)} · Hab. ${escapeHtml(r.habitacionNumero || "—")} (${escapeHtml(r.tipoHabitacionNombre || "")})</div>
              <div class="reserva-sub">${escapeHtml(r.clienteNombreCompleto || "")} · Del ${escapeHtml(r.fechaInicio)} al ${escapeHtml(r.fechaFin)} · ${r.cantidadHuespedes} huésped(es)</div>
            </div>
            <span class="status-pill ${meta.cls}">${escapeHtml(meta.label)}</span>
          </div>

          <div class="reserva-metrics">
            <div><span>Total estadía + consumos</span><strong>${formatCRC((r.costoTotal || 0) + (r.totalConsumosRestaurante || 0))}</strong></div>
            <div><span>Restaurante</span><strong>${formatCRC(r.totalConsumosRestaurante)}</strong></div>
            <div><span>Pagado</span><strong>${formatCRC(r.totalPagado)}</strong></div>
            <div><span>Saldo pendiente</span><strong>${formatCRC(r.saldoPendiente)}</strong></div>
          </div>

          <div class="reserva-actions">
            <button type="button" class="btn btn-secondary btn-sm btn-ver-folio" data-id="${r.id}">Ver folio</button>
            ${canCheckIn ? `<button type="button" class="btn btn-primary btn-sm btn-checkin" data-id="${r.id}">Confirmar llegada</button>` : ""}
            ${canCheckOut ? `<button type="button" class="btn btn-primary btn-sm btn-checkout" data-id="${r.id}">Registrar salida</button>` : ""}
            ${canCancel ? `<button type="button" class="btn btn-danger btn-sm btn-cancelar-res" data-id="${r.id}">Cancelar</button>` : ""}
          </div>
          <div id="folio-${r.id}" class="folio-panel hidden"></div>
        </article>`;
    }).join("");

    stack.querySelectorAll(".btn-ver-folio").forEach((b) => {
      b.addEventListener("click", () => toggleFolio(Number(b.dataset.id)));
    });
    stack.querySelectorAll(".btn-checkin").forEach((b) => {
      b.addEventListener("click", () => ejecutarCheckIn(Number(b.dataset.id)));
    });
    stack.querySelectorAll(".btn-checkout").forEach((b) => {
      b.addEventListener("click", () => ejecutarCheckOut(Number(b.dataset.id)));
    });
    stack.querySelectorAll(".btn-cancelar-res").forEach((b) => {
      b.addEventListener("click", () => cancelarReservacion(Number(b.dataset.id)));
    });
  }

  async function toggleFolio(reservacionId) {
    const panel = $(`folio-${reservacionId}`);
    if (!panel.classList.contains("hidden")) {
      panel.classList.add("hidden");
      return;
    }

    panel.classList.remove("hidden");
    panel.innerHTML = "Cargando desglose...";
    try {
      const f = await apiRequest(`./api/reservaciones/${reservacionId}/estado-cuenta`);
      const pagosHtml = (f.pagos || []).length
        ? f.pagos.map((p) => `<li>${escapeHtml(p.numeroComprobante || p.tipoComprobante)} · ${escapeHtml(p.metodoPago)} · <strong>${formatCRC(p.monto)}</strong></li>`).join("")
        : "<li>Sin pagos registrados aún.</li>";

      panel.innerHTML = `
        <div><strong>Hospedaje:</strong> ${formatCRC(f.costoHospedaje)} &nbsp;|&nbsp;
             <strong>Restaurante:</strong> ${formatCRC(f.totalRestaurante)} &nbsp;|&nbsp;
             <strong>Pagado:</strong> ${formatCRC(f.totalPagado)} &nbsp;|&nbsp;
             <strong>Saldo:</strong> ${formatCRC(f.saldoPendiente)}</div>
        <ul style="margin:8px 0 0;padding-left:18px;">${pagosHtml}</ul>`;
    } catch (err) {
      panel.textContent = err.message;
    }
  }

  async function ejecutarCheckIn(reservacionId) {
    const r = state.reservas.find((x) => x.id === reservacionId);
    if (!r) return;
    const llaveSugerida = `LLAVE-${r.habitacionNumero || reservacionId}A`;
    try {
      await apiRequest("./api/reservaciones/checkin", {
        method: "POST",
        body: {
          reservacionId,
          llavesAsignadas: llaveSugerida,
          acompanantes: r.acompanantes || null,
          observaciones: "Check-in confirmado desde portal web",
          rowVersion: r.rowVersion || null
        }
      });
      showToast(`Llegada confirmada para ${r.codigo}. Llave: ${llaveSugerida}`);
      await cargarReservas();
    } catch (err) {
      showToast(err.message, true);
    }
  }

  async function ejecutarCheckOut(reservacionId) {
    const r = state.reservas.find((x) => x.id === reservacionId);
    if (!r) return;
    try {
      await apiRequest("./api/reservaciones/checkout", {
        method: "POST",
        body: {
          reservacionId,
          ajustesCheckOut: 0,
          observaciones: "Check-out registrado desde portal web",
          montoPagoFinal: r.saldoPendiente > 0 ? r.saldoPendiente : 0,
          metodoPagoFinal: r.saldoPendiente > 0 ? "TarjetaCredito" : null,
          referenciaPagoFinal: r.saldoPendiente > 0 ? "POS-WEB" : null,
          tipoComprobante: "Factura",
          rowVersion: r.rowVersion || null
        }
      });
      showToast(`Salida completada para ${r.codigo}.`);
      await cargarReservas();
    } catch (err) {
      showToast(err.message, true);
    }
  }

  async function cancelarReservacion(reservacionId) {
    if (!window.confirm("¿Confirma que desea cancelar esta reservación?")) return;
    try {
      await apiRequest(`./api/reservaciones/${reservacionId}/cancelar?motivo=${encodeURIComponent("Cancelada desde portal web")}`, {
        method: "POST"
      });
      showToast("Reservación cancelada.");
      await cargarReservas();
    } catch (err) {
      showToast(err.message, true);
    }
  }

  // ---------- Tab 3: Restaurante ----------
  async function cargarVistaRestaurante() {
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
      renderCategorias();
      renderPlatillos();
    } catch (err) {
      $("platillos-grid").innerHTML = `<div class="empty-state-box">${escapeHtml(err.message)}</div>`;
    }
  }

  function renderCategorias() {
    const bar = $("categorias-bar");
    const pills = [
      `<button type="button" class="cat-pill ${state.selectedCategoriaId === null ? "active" : ""}" data-cat="">Todos</button>`,
      ...state.categorias.map(
        (c) => `<button type="button" class="cat-pill ${state.selectedCategoriaId === c.id ? "active" : ""}" data-cat="${c.id}">${escapeHtml(c.nombre)}</button>`
      )
    ];
    bar.innerHTML = pills.join("");
    bar.querySelectorAll(".cat-pill").forEach((btn) => {
      btn.addEventListener("click", () => {
        state.selectedCategoriaId = btn.dataset.cat ? Number(btn.dataset.cat) : null;
        renderCategorias();
        renderPlatillos();
      });
    });
  }

  function renderPlatillos() {
    const grid = $("platillos-grid");
    const lista = state.selectedCategoriaId === null
      ? state.platillos
      : state.platillos.filter((p) => p.categoriaId === state.selectedCategoriaId);

    if (!lista.length) {
      grid.innerHTML = `<div class="empty-state-box">No hay platillos disponibles en esta categoría.</div>`;
      return;
    }

    grid.innerHTML = lista.map((p) => {
      const imgSrc = p.imagenUrl ? `./assets/${p.imagenUrl}` : "./assets/platillo_default.jpg";
      return `
        <article class="dish-card">
          <div class="card-media">
            <img src="${escapeHtml(imgSrc)}" alt="${escapeHtml(p.nombre)}" onerror="this.onerror=null;this.src='./assets/platillo_default.jpg';" />
            <span class="media-badge">${p.tiempoPreparacionMinutos || 15} min</span>
            <span class="price-badge">${formatCRC(p.precio)}</span>
          </div>
          <div class="card-body">
            <h3 class="card-title">${escapeHtml(p.nombre)}</h3>
            <div class="card-meta">${escapeHtml(p.categoriaNombre || "")}</div>
            <p class="card-meta" style="margin:0;">${escapeHtml(p.descripcion || "")}</p>
            <div class="card-actions">
              <button type="button" class="btn btn-secondary btn-block btn-add-dish" data-id="${p.id}">+ Agregar al pedido</button>
            </div>
          </div>
        </article>`;
    }).join("");

    grid.querySelectorAll(".btn-add-dish").forEach((btn) => {
      btn.addEventListener("click", () => agregarAlCarrito(Number(btn.dataset.id)));
    });
  }

  async function cargarEstadiasActivas() {
    try {
      const reservas = await apiRequest("./api/reservaciones?estado=EnCurso");
      const activas = Array.isArray(reservas) ? reservas : [];
      const sel = $("pedido-estadia-select");
      if (!activas.length) {
        sel.innerHTML = `<option value="">Sin estadía en curso</option>`;
        $("no-active-stay-banner").classList.remove("hidden");
      } else {
        $("no-active-stay-banner").classList.add("hidden");
        sel.innerHTML = activas
          .map((r) => `<option value="${r.id}">Hab. ${escapeHtml(r.habitacionNumero)} · ${escapeHtml(r.clienteNombreCompleto || r.codigo)}</option>`)
          .join("");
      }
      renderCarrito();
    } catch {
      // Silenciado si aún no hay estadías
    }
  }

  function agregarAlCarrito(platilloId) {
    const platillo = state.platillos.find((p) => p.id === platilloId);
    if (!platillo) return;
    const existing = state.cart.find((item) => item.platillo.id === platilloId);
    if (existing) existing.cantidad += 1;
    else state.cart.push({ platillo, cantidad: 1 });
    renderCarrito();
  }

  function cambiarCantidadCarrito(platilloId, delta) {
    const idx = state.cart.findIndex((i) => i.platillo.id === platilloId);
    if (idx === -1) return;
    state.cart[idx].cantidad += delta;
    if (state.cart[idx].cantidad <= 0) state.cart.splice(idx, 1);
    renderCarrito();
  }

  function renderCarrito() {
    const list = $("cart-items");
    const totalsBox = $("cart-totals");
    const btnEnviar = $("btn-enviar-pedido");
    const hasStay = Number($("pedido-estadia-select").value || 0) > 0;

    if (!state.cart.length) {
      list.innerHTML = `<div class="empty-state-box">Agregue platillos del menú para armar su orden.</div>`;
      totalsBox.classList.add("hidden");
      btnEnviar.disabled = true;
      return;
    }

    list.innerHTML = state.cart.map((item) => `
      <div class="cart-item">
        <div>
          <strong>${escapeHtml(item.platillo.nombre)}</strong>
          <div class="card-meta">${formatCRC(item.platillo.precio)} c/u</div>
        </div>
        <div class="cart-qty-controls">
          <button type="button" class="qty-btn btn-qty-minus" data-id="${item.platillo.id}">-</button>
          <span>${item.cantidad}</span>
          <button type="button" class="qty-btn btn-qty-plus" data-id="${item.platillo.id}">+</button>
        </div>
      </div>`).join("");

    list.querySelectorAll(".btn-qty-minus").forEach((b) =>
      b.addEventListener("click", () => cambiarCantidadCarrito(Number(b.dataset.id), -1))
    );
    list.querySelectorAll(".btn-qty-plus").forEach((b) =>
      b.addEventListener("click", () => cambiarCantidadCarrito(Number(b.dataset.id), 1))
    );

    const esRoom = document.querySelector('input[name="modo-entrega"]:checked').value === "room";
    const subtotal = state.cart.reduce((acc, i) => acc + i.platillo.precio * i.cantidad, 0);
    const recargo = esRoom ? Math.round(subtotal * 0.10 * 100) / 100 : 0;
    const total = subtotal + recargo;
    const maxPrep = Math.max(...state.cart.map((i) => i.platillo.tiempoPreparacionMinutos || 15));

    totalsBox.classList.remove("hidden");
    $("row-c-recargo").classList.toggle("hidden", !esRoom);
    $("c-subtotal").textContent = formatCRC(subtotal);
    $("c-recargo").textContent = formatCRC(recargo);
    $("c-tiempo").textContent = `${maxPrep + (esRoom ? 10 : 5)} min aprox.`;
    $("c-total").textContent = formatCRC(total);
    btnEnviar.disabled = !hasStay;
  }

  async function enviarPedido() {
    const reservacionId = Number($("pedido-estadia-select").value || 0);
    if (!reservacionId) {
      showToast("Necesita una estadía En curso para ordenar.", true);
      return;
    }
    if (!state.cart.length) return;

    const esRoomService = document.querySelector('input[name="modo-entrega"]:checked').value === "room";
    const body = {
      reservacionId,
      fechaHoraDeseada: new Date(Date.now() + 20 * 60000).toISOString(),
      esRoomService,
      numeroMesa: esRoomService ? null : ($("pedido-mesa").value.trim() || null),
      instruccionesEspeciales: $("pedido-instrucciones").value.trim() || null,
      items: state.cart.map((i) => ({ platilloId: i.platillo.id, cantidad: i.cantidad }))
    };

    const btn = $("btn-enviar-pedido");
    btn.disabled = true;
    try {
      const pedido = await apiRequest("./api/restaurante/pedidos", { method: "POST", body });
      showToast(`Pedido #${pedido.id} enviado a cocina.`);
      state.cart = [];
      $("pedido-instrucciones").value = "";
      $("pedido-mesa").value = "";
      await cargarPedidos();
    } catch (err) {
      showToast(err.message, true);
    } finally {
      renderCarrito();
    }
  }

  async function cargarPedidos() {
    const container = $("pedidos-list");
    try {
      const data = await apiRequest("./api/restaurante/pedidos");
      state.pedidos = Array.isArray(data) ? data : [];
      if (!state.pedidos.length) {
        container.innerHTML = `<div class="empty-state-box">Sin pedidos registrados aún.</div>`;
        return;
      }

      const isStaff = isStaffRole(state.session.rol);
      container.innerHTML = state.pedidos.slice(0, 12).map((p) => {
        const meta = estadoPedidoMeta(p.estadoPedido);
        const itemsText = (p.detalles || []).map((d) => `${d.cantidad}x ${d.platilloNombre}`).join(", ");
        const destino = p.esRoomService ? `Hab. ${p.habitacionNumero || "—"}` : `Mesa ${p.numeroMesa || "Salón"}`;

        return `
          <div class="order-row">
            <div class="order-row-top">
              <strong>Pedido #${p.id} · ${escapeHtml(destino)}</strong>
              <span class="status-pill ${meta.cls}">${escapeHtml(meta.label)}</span>
            </div>
            <div class="card-meta">${escapeHtml(itemsText)}</div>
            <div class="order-row-top" style="margin-top:6px;">
              <strong>${formatCRC(p.total)}</strong>
              ${isStaff && meta.next ? `<button type="button" class="btn btn-secondary btn-sm btn-next-pedido" data-id="${p.id}" data-next="${meta.next}">${escapeHtml(meta.nextLabel)}</button>` : ""}
            </div>
          </div>`;
      }).join("");

      container.querySelectorAll(".btn-next-pedido").forEach((btn) => {
        btn.addEventListener("click", () => avanzarPedido(Number(btn.dataset.id), btn.dataset.next));
      });
    } catch (err) {
      container.innerHTML = `<div class="empty-state-box">${escapeHtml(err.message)}</div>`;
    }
  }

  async function avanzarPedido(pedidoId, nuevoEstado) {
    try {
      await apiRequest(`./api/restaurante/pedidos/${pedidoId}/estado?estado=${encodeURIComponent(nuevoEstado)}`, {
        method: "PATCH"
      });
      showToast(`Pedido #${pedidoId} actualizado a ${nuevoEstado}.`);
      await cargarPedidos();
    } catch (err) {
      showToast(err.message, true);
    }
  }

  // ---------- Tab 4: Panel en Vivo (Staff) ----------
  async function cargarPanelVivo() {
    if (!state.session || !isStaffRole(state.session.rol)) return;
    try {
      const [kpi, rooms] = await Promise.all([
        apiRequest("./api/reportes/dashboard"),
        apiRequest("./api/habitaciones?soloActivas=true")
      ]);

      $("kpi-grid").innerHTML = [
        ["Disponibles", kpi.habitacionesDisponibles],
        ["Ocupadas", kpi.habitacionesOcupadas],
        ["En limpieza", kpi.habitacionesEnLimpieza],
        ["Llegadas hoy", kpi.llegadasPendientesHoy],
        ["Pedidos cocina", kpi.pedidosActivosCocina],
        ["Ingresos del mes", formatCRC(kpi.ingresosDelMes)]
      ].map(([label, val]) => `
        <div class="kpi-card">
          <div class="kpi-label">${escapeHtml(label)}</div>
          <div class="kpi-value">${escapeHtml(val)}</div>
        </div>`).join("");

      const grid = $("panel-rooms-grid");
      grid.innerHTML = (rooms || []).map((r) => `
        <div class="room-tile">
          <div class="order-row-top">
            <strong>Hab. ${escapeHtml(r.numero)}</strong>
            <span class="status-pill ${estadoHabitacionMeta(r.estadoOperativo)}">${escapeHtml(r.estadoOperativo)}</span>
          </div>
          <div class="card-meta">${escapeHtml(r.tipoHabitacionNombre || "")} · Piso ${r.piso}</div>
          ${r.estadoOperativo === "Limpieza" ? `<button type="button" class="btn btn-secondary btn-sm btn-room-ready" data-id="${r.id}">Marcar disponible</button>` : ""}
        </div>`).join("");

      grid.querySelectorAll(".btn-room-ready").forEach((btn) => {
        btn.addEventListener("click", async () => {
          try {
            await apiRequest(`./api/habitaciones/${Number(btn.dataset.id)}/estado?estado=Disponible`, { method: "PATCH" });
            showToast("Habitación marcada como disponible.");
            await cargarPanelVivo();
          } catch (err) {
            showToast(err.message, true);
          }
        });
      });
    } catch (err) {
      showToast(err.message, true);
    }
  }

  // ---------- Event Wiring & Boot ----------
  document.addEventListener("DOMContentLoaded", () => {
    document.querySelectorAll("[data-auth-tab]").forEach((btn) => {
      btn.addEventListener("click", () => switchAuthTab(btn.dataset.authTab));
    });

    $("login-form").addEventListener("submit", onLoginSubmit);
    $("registro-form").addEventListener("submit", onRegistroSubmit);
    $("btn-logout").addEventListener("click", () => cerrarSesion());

    document.querySelectorAll(".nav-pill").forEach((btn) => {
      btn.addEventListener("click", () => cambiarVista(btn.dataset.view));
    });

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

    $("btn-confirmar-reserva").addEventListener("click", confirmarReservacion);
    $("filtro-reserva-estado").addEventListener("change", cargarReservas);
    $("btn-refresh-reservas").addEventListener("click", cargarReservas);

    document.querySelectorAll('input[name="modo-entrega"]').forEach((r) => {
      r.addEventListener("change", () => {
        const esMesa = r.value === "mesa" && r.checked;
        $("campo-numero-mesa").classList.toggle("hidden", !esMesa);
        renderCarrito();
      });
    });

    $("btn-enviar-pedido").addEventListener("click", enviarPedido);
    $("btn-refresh-pedidos").addEventListener("click", cargarPedidos);
    $("btn-refresh-panel").addEventListener("click", cargarPanelVivo);

    const saved = cargarSesionGuardada();
    if (saved) {
      state.session = saved;
      iniciarPortalAutenticado();
    }
  });
})();
