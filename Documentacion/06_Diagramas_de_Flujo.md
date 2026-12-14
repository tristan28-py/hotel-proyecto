# Diagramas de Flujo y Procesos del Sistema — Hotel Costa Dorada

Este documento reúne los diagramas de flujo operativos, diagramas de estados y secuencias técnicas del **Sistema de Reservaciones y Gestión Hotelera**. Todos los diagramas reflejan fielmente las reglas de negocio, validaciones transaccionales y controles de seguridad implementados en las 5 capas de la solución.

---

## Índice de diagramas

1. [Flujo de Autenticación, Registro y Navegación por Rol](#1-flujo-de-autenticación-registro-y-navegación-por-rol)
2. [Flujo de Creación de Reservación y Prevención de Traslapes](#2-flujo-de-creación-de-reservación-y-prevención-de-traslapes)
3. [Ciclo de Vida de una Reservación (Diagrama de Estados)](#3-ciclo-de-vida-de-una-reservación-diagrama-de-estados)
4. [Flujo del Motor de Cálculo de Tarifas en Colones (₡)](#4-flujo-del-motor-de-cálculo-de-tarifas-en-colones-)
5. [Flujo Transaccional de Check-in, Pagos Parciales y Check-out](#5-flujo-transaccional-de-check-in-pagos-parciales-y-check-out)
6. [Flujo del Módulo de Restaurante y Control de Comandas](#6-flujo-del-módulo-de-restaurante-y-control-de-comandas)
7. [Ciclo de Estados Operativos de una Habitación](#7-ciclo-de-estados-operativos-de-una-habitación)
8. [Diagrama de Secuencia End-to-End (Transacción Serializable + RowVersion + SignalR)](#8-diagrama-de-secuencia-end-to-end-transacción-serializable--rowversion--signalr)
9. [Flujo de Aislamiento y Seguridad del Asistente de Soporte](#9-flujo-de-aislamiento-y-seguridad-del-asistente-de-soporte)

---

## 1. Flujo de Autenticación, Registro y Navegación por Rol

Describe cómo `FrmLogin` valida credenciales o registra nuevos huéspedes contra `AuthController` y `AuthLN`, genera un token JWT Bearer y configura tanto el menú de `FrmPrincipal` como los grupos aislados de SignalR.

```mermaid
flowchart TD
    Start(["Inicio de la aplicación WinForms"]) --> LoginScreen["Mostrar FrmLogin (URL API configurable)"]
    LoginScreen --> Choice{"¿Acción del usuario?"}

    Choice -->|"Iniciar sesión"| Creds["Ingresar usuario y contraseña"]
    Creds --> ApiLogin["POST /api/auth/login"]
    ApiLogin --> VerifyHash{"¿Usuario activo y hash PBKDF2 válido?"}
    VerifyHash -->|"No"| ErrAuth["Mostrar HTTP 401 - Credenciales inválidas"]
    ErrAuth --> LoginScreen
    VerifyHash -->|"Sí"| IssueJwt["Emitir JWT Bearer (480 min) + datos de rol"]

    Choice -->|"Registrarme como huésped"| RegForm["Ingresar documento, datos personales, usuario y clave"]
    RegForm --> ApiReg["POST /api/auth/registro"]
    ApiReg --> ValidReg{"¿Documento y usuario únicos y correo válido?"}
    ValidReg -->|"No"| ErrReg["Mostrar HTTP 400/409 - Error de validación"]
    ErrReg --> RegForm
    ValidReg -->|"Sí"| CreateClientUser["Transacción: Crear Cliente + Usuario (Rol Cliente)"]
    CreateClientUser --> IssueJwt

    IssueJwt --> ConnectHub["Conectar SignalR /hubs/hotel con access_token"]
    ConnectHub --> RoleSwitch{"¿Rol del usuario autenticado?"}

    RoleSwitch -->|"Administrador"| AdminUI["FrmPrincipal Completo: 10 módulos + KPIs globales + Grupo SignalR staff/catalogo"]
    RoleSwitch -->|"Recepcionista"| RecepUI["FrmPrincipal Operativo: Mapa, Clientes, Reservas, Check-in/out, Restaurante + Grupo staff/catalogo"]
    RoleSwitch -->|"Cliente"| ClientUI["FrmPrincipal Huésped: Portal de Suites, Mis Reservas, Restaurante + Grupo cliente:id/catalogo"]
```

---

## 2. Flujo de Creación de Reservación y Prevención de Traslapes

Muestra la doble validación (consulta inicial en `HabitacionLN` y revalidación obligatoria dentro de una transacción `IsolationLevel.Serializable` en `ReservacionLN`) usando la regla semiabierta `[FechaInicio, FechaFin)`.

```mermaid
flowchart TD
    Start(["Usuario abre Nueva Reservación o Portal Huésped"]) --> SelectDates["Seleccionar FechaInicio, FechaFin, Huéspedes y Tipo"]
    SelectDates --> ValidDates{"¿FechaFin > FechaInicio y fecha válida?"}
    ValidDates -->|"No"| MsgDates["Mostrar error de fechas"]
    MsgDates --> SelectDates

    ValidDates -->|"Sí"| SearchAPI["GET /api/habitaciones/disponibles (IQueryable en SQL)"]
    SearchAPI --> HasRooms{"¿Existen habitaciones sin traslape y con capacidad?"}
    HasRooms -->|"No"| MsgEmpty["Informar que no hay habitaciones disponibles"]
    MsgEmpty --> SelectDates

    HasRooms -->|"Sí"| PickRoom["Seleccionar Cliente y Habitación"]
    PickRoom --> QuoteAPI["POST /api/reservaciones/cotizar (CalculadoraTarifas)"]
    QuoteAPI --> ShowQuote["Mostrar desglose en colones: base, recargos, descuento, IVA y anticipo 30%"]
    ShowQuote --> ConfirmAction["Usuario presiona Guardar Reservación"]
    ConfirmAction --> PostRes["POST /api/reservaciones"]

    PostRes --> BeginTx["Iniciar Transacción SQL (IsolationLevel.Serializable)"]
    BeginTx --> ReCheck{"¿Habitación activa, capacidad OK y sin traslape nuevaEntrada < salidaExistente Y nuevaSalida > entradaExistente?"}
    ReCheck -->|"No (conflicto simultáneo)"| RollbackTx["ROLLBACK + HTTP 409 Conflict"]
    RollbackTx --> ShowConflict["Notificar conflicto y recargar disponibles"]

    ReCheck -->|"Sí"| InsertRes["Generar código RES-YYYY-NNNN e insertar Reservación"]
    InsertRes --> HasAdvance{"¿Incluye pago de anticipo?"}
    HasAdvance -->|"Sí"| ValidatePay{"¿Monto > 0, <= Total y referencia válida?"}
    ValidatePay -->|"No"| RollbackPay["ROLLBACK + HTTP 400 Bad Request"]
    ValidatePay -->|"Sí"| InsertPay["Insertar Pago + evaluar si cubre >= 30%"]
    InsertPay --> SetState{"¿Anticipo >= 30%?"}
    SetState -->|"Sí"| StateConf["Estado = Confirmada"]
    SetState -->|"No"| StatePend["Estado = PendientePago"]

    HasAdvance -->|"No"| StatePend
    StateConf --> CommitTx["COMMIT Transacción"]
    StatePend --> CommitTx
    CommitTx --> SignalR["Emitir SignalR: ReservacionesActualizadas + DashboardActualizado"]
    SignalR --> End(["Mostrar confirmación y código de reserva"])
```

---

## 3. Ciclo de Vida de una Reservación (Diagrama de Estados)

Representa todas las transiciones válidas permitidas por `ReservacionLN`. Cualquier transición fuera de este grafo es rechazada con HTTP `400` o `409`.

```mermaid
stateDiagram-v2
    [*] --> PendientePago : Crear reserva sin anticipo suficiente (< 30%)
    [*] --> Confirmada : Crear reserva con anticipo >= 30%

    PendientePago --> Confirmada : Abonos acumulados >= 30% o confirmación manual
    PendientePago --> Cancelada : Cancelar reserva

    Confirmada --> EnCurso : Realizar Check-in (dentro de fechas pactadas)
    Confirmada --> Cancelada : Cancelar reserva

    EnCurso --> Completada : Realizar Check-out (sin comandas abiertas y saldo en ₡0)

    Completada --> [*]
    Cancelada --> [*]
```

---

## 4. Flujo del Motor de Cálculo de Tarifas en Colones (₡)

Detalla el cálculo paso a paso ejecutado por `CalculadoraTarifas` en la capa de Dominio (0 dependencias externas).

```mermaid
flowchart LR
    In(["Entradas: Fechas, TarifaBase, CapacidadBase, Huéspedes, EsFrecuente, IVA"]) --> Nights["Calcular Noches = FechaFin - FechaInicio"]
    Nights --> SubBase["SubtotalBase = Noches × TarifaBase"]
    SubBase --> DayLoop["Recorrer cada noche del rango"]

    DayLoop --> CheckSeason{"¿Semana Santa (Computus), Jul-Ago o 15 Dic-10 Ene?"}
    CheckSeason -->|"Sí"| AddHigh["+25% sobre TarifaBase"]
    CheckSeason -->|"No"| CheckWknd
    AddHigh --> CheckWknd{"¿Viernes o Sábado?"}
    CheckWknd -->|"Sí"| AddWknd["+15% sobre TarifaBase"]
    CheckWknd -->|"No"| ExtraGuests
    AddWknd --> ExtraGuests

    ExtraGuests["PersonasExtra = max(0, Huéspedes - CapacidadBase)"] --> CalcExtra["RecargoExtra = PersonasExtra × ₡12,500 × Noches"]
    CalcExtra --> CheckVIP{"¿Es Cliente Frecuente?"}
    CheckVIP -->|"Sí"| Disc["Descuento = SubtotalBase × 10%"]
    CheckVIP -->|"No"| NoDisc["Descuento = ₡0"]

    Disc --> BaseImp["BaseImponible = SubtotalBase + RecargoTemporada + RecargoExtra - Descuento"]
    NoDisc --> BaseImp
    BaseImp --> Tax["IVA = BaseImponible × PorcentajeIVA (13% por defecto)"]
    Tax --> Total["CostoTotal = BaseImponible + IVA"]
    Total --> Advance["AnticipoMínimo = CostoTotal × 30%"]
    Advance --> Out(["ResultadoCalculoTarifa en colones (₡)"])
```

---

## 5. Flujo Transaccional de Check-in, Pagos Parciales y Check-out

Resume las tres operaciones críticas centralizadas en `FrmCheckInOut`, protegidas con `IsolationLevel.Serializable` y `RowVersion`.

```mermaid
flowchart TD
    Start(["Seleccionar Reservación en FrmCheckInOut"]) --> Action{"¿Operación seleccionada?"}

    %% Rama Check-in
    Action -->|"Check-in"| ChkInValid{"¿Estado = Confirmada, habitación apta y fecha válida?"}
    ChkInValid -->|"No"| ErrIn["Rechazar operación (HTTP 400/409)"]
    ChkInValid -->|"Sí"| TxIn["Transacción Serializable: validar RowVersion"]
    TxIn --> UpdIn["Reserva -> EnCurso, guardar hora real, acompañantes y llaves; Habitación -> Ocupada"]
    UpdIn --> CommitNotify["COMMIT + Notificar SignalR"]

    %% Rama Pago Parcial
    Action -->|"Registrar Pago"| PayValid{"¿Monto > 0, <= SaldoPendiente, referencia OK y rol permitido?"}
    PayValid -->|"No"| ErrPay["Rechazar pago (HTTP 400/403)"]
    PayValid -->|"Sí"| TxPay["Transacción Serializable: insertar Pago + generar Recibo/Factura"]
    TxPay --> CheckConfirm{"¿Era PendientePago y abonado >= 30%?"}
    CheckConfirm -->|"Sí"| AutoConf["Promover Reserva -> Confirmada"]
    CheckConfirm -->|"No"| CommitNotify
    AutoConf --> CommitNotify

    %% Rama Check-out
    Action -->|"Check-out"| ChkOutValid{"¿Estado = EnCurso?"}
    ChkOutValid -->|"No"| ErrOut1["Rechazar: requiere Check-in previo"]
    ChkOutValid -->|"Sí"| OpenOrders{"¿Tiene comandas abiertas (Recibido / EnCocina / EnCamino)?"}
    OpenOrders -->|"Sí"| ErrOut2["Bloquear Check-out: cerrar comandas primero"]
    OpenOrders -->|"No"| CalcFinal["Calcular SaldoFinal = Hospedaje + Ajustes + RestauranteEntregado - PagosPrevios"]
    CalcFinal --> NeedPay{"¿SaldoFinal > ₡0?"}
    NeedPay -->|"Sí"| CapturePay["Registrar pago de liquidación final + validar método/referencia"]
    NeedPay -->|"No"| FinalizeOut
    CapturePay --> FinalizeOut["Transacción Serializable: Reserva -> Completada, Factura FAC-..., Habitación -> EnLimpieza"]
    FinalizeOut --> CommitNotify
    CommitNotify --> PdfOption["Opción de exportar Recibo / Factura en PDF (QuestPDF)"]
```

---

## 6. Flujo del Módulo de Restaurante y Control de Comandas

Muestra cómo se valida la estadía activa, el horario del restaurante, la modalidad (*Room Service* vs *Mesa*) y las transiciones válidas de preparación en cocina.

```mermaid
flowchart TD
    Start(["Usuario abre FrmRestauranteHuespedes"]) --> ActiveStay{"¿Estadía seleccionada en estado EnCurso?"}
    ActiveStay -->|"No"| ErrStay["Bloquear pedido: solo huéspedes con estadía EnCurso"]
    ActiveStay -->|"Sí"| PickDishes["Seleccionar platillos activos/disponibles y cantidades > 0"]
    PickDishes --> Schedule["Definir FechaHoraDeseada (06:00 a 23:00) y notas"]
    Schedule --> Mode{"¿Modalidad del pedido?"}

    Mode -->|"Room Service"| AddFee["Calcular RecargoServicio = Subtotal × 10%"]
    Mode -->|"Mesa en salón"| TableNum["Solicitar Número de Mesa (Recargo = ₡0)"]

    AddFee --> TxOrder["Transacción Serializable: guardar PedidosRestaurante + DetallePedidos (precio congelado)"]
    TableNum --> TxOrder
    TxOrder --> Folio["Cargo sumado automáticamente al folio de la habitación (Estado = Recibido)"]
    Folio --> NextStep{"¿Acción posterior sobre la comanda?"}

    NextStep -->|"Modificar / Cancelar"| CanEdit{"¿Estado = Recibido y >= 15 min antes de hora programada?"}
    CanEdit -->|"No"| BlockEdit["Rechazar cambio: comanda ya en cocina o fuera de tiempo"]
    CanEdit -->|"Sí"| ApplyCancel["Actualizar ítems o marcar Cancelado (previa confirmación)"]

    NextStep -->|"Avanzar cocina (Personal)"| Cook["Estado -> EnCocina"]
    Cook --> ModeDelivery{"¿Es Room Service?"}
    ModeDelivery -->|"Sí"| OnWay["Estado -> EnCamino"]
    OnWay --> Delivered["Estado -> Entregado"]
    ModeDelivery -->|"No (Mesa)"| Delivered
    Delivered --> ReadyCheckout["Disponible para liquidación en Check-out"]
```

---

## 7. Ciclo de Estados Operativos de una Habitación

Ilustra los seis estados del inventario físico y cómo interactúan con la operación automática y el control manual de recepción.

```mermaid
stateDiagram-v2
    [*] --> Disponible

    Disponible --> Reservada : Reservación confirmada próxima
    Disponible --> Ocupada : Check-in directo
    Disponible --> EnMantenimiento : Personal reporta reparación
    Disponible --> Bloqueada : Administración bloquea cuarto

    Reservada --> Ocupada : Check-in realizado
    Reservada --> Disponible : Cancelación de reserva

    Ocupada --> EnLimpieza : Check-out completado (automático)

    EnLimpieza --> Disponible : Personal marca habitación limpia
    EnLimpieza --> EnMantenimiento : Daño detectado en inspección

    EnMantenimiento --> EnLimpieza : Reparación terminada
    EnMantenimiento --> Disponible : Liberación directa

    Bloqueada --> Disponible : Desbloqueo administrativo
```

---

## 8. Diagrama de Secuencia End-to-End (Transacción Serializable + RowVersion + SignalR)

Demuestra la separación real de las 5 capas de Arquitectura Limpia durante una operación crítica (por ejemplo, Check-out con pago final) y cómo se refrescan las demás estaciones conectadas.

```mermaid
sequenceDiagram
    actor Recep as Recepcionista (Estación A)
    participant WF as Hotel.WindowsForms (FrmCheckInOut + HttpClient)
    participant API as Hotel.Api (ReservacionesController)
    participant LN as Hotel.LogicaNegocio (ReservacionLN)
    participant AD as Hotel.AccesoDatos (UnidadTrabajoEF)
    participant DB as SQL Server (hotel_db)
    participant Hub as HotelHub (SignalR)
    actor Admin as Administrador (Estación B)

    Recep->>WF: Presiona "Realizar Check-out" (con RowVersion original)
    WF->>API: POST /api/reservaciones/checkout (Bearer JWT + JSON)
    API->>LN: RealizarCheckOutAsync(dto, usuario)
    LN->>AD: IniciarTransaccionAsync(IsolationLevel.Serializable)
    AD->>DB: BEGIN TRANSACTION (SERIALIZABLE)
    LN->>AD: Consultar reserva, comandas abiertas y saldo (IQueryable)
    AD->>DB: SELECT ... FROM Reservaciones / PedidosRestaurante / Pagos
    DB-->>AD: Registros actuales + RowVersion

    alt RowVersion no coincide (otra estación modificó primero)
        LN-->>API: Result.Conflict (409)
        AD->>DB: ROLLBACK TRANSACTION
        API-->>WF: HTTP 409 Conflict
        WF-->>Recep: Aviso de concurrencia y recarga automática
    else Validaciones correctas
        LN->>AD: Registrar pago final + Actualizar Reserva (Completada) + Habitación (EnLimpieza)
        AD->>DB: INSERT Pagos; UPDATE Reservaciones; UPDATE Habitaciones
        AD->>DB: COMMIT TRANSACTION
        LN-->>API: Result.Ok (Factura final)
        API->>Hub: Notificar a grupos "staff" y "cliente:{id}"
        Hub-->>Admin: Evento ReservacionesActualizadas / HabitacionesActualizadas
        API-->>WF: HTTP 200 OK + Datos de factura
        WF-->>Recep: Mostrar confirmación y ofrecer guardar Factura PDF
    end
```

---

## 9. Flujo de Aislamiento y Seguridad del Asistente de Soporte

Describe el mecanismo de doble barrera implementado en `AsistenteSoporteService` y `ReportesController` para evitar fuga de información entre roles o exposición de datos confidenciales.

```mermaid
flowchart TD
    Ask(["Usuario envía consulta en PanelAsistenteSoporte"]) --> SecretCheck{"¿Pregunta sobre salarios, pagos a personal, contraseñas o credenciales?"}
    SecretCheck -->|"Sí (cualquier rol)"| DenySecret["Bloquear respuesta: política estricta de confidencialidad"]

    SecretCheck -->|"No"| RoleCheck{"¿Rol autenticado?"}

    RoleCheck -->|"Cliente"| ClientGuard{"¿Consulta sobre ingresos del hotel, ocupación global, otros huéspedes o usuarios?"}
    ClientGuard -->|"Sí"| DenyClient["Bloquear: solo información de sus propias estadías y pedidos"]
    ClientGuard -->|"No"| FetchClient["GET /api/reportes/contexto-operativo (servidor filtra por ClienteId)"]
    FetchClient --> RespClient["Responder resumen personal + acciones rápidas (Portal / Restaurante)"]

    RoleCheck -->|"Recepcionista"| RecepGuard{"¿Consulta sobre ingresos/finanzas globales o administración de usuarios?"}
    RecepGuard -->|"Sí"| DenyRecep["Bloquear: módulo restringido a Administrador"]
    RecepGuard -->|"No"| FetchRecep["GET /api/reportes/contexto-operativo (solo métricas operativas, sin montos de ingresos)"]
    FetchRecep --> RespRecep["Responder ocupación, limpieza, llegadas, salidas y comandas"]

    RoleCheck -->|"Administrador"| FetchAdmin["GET /api/reportes/contexto-operativo (contexto completo del hotel)"]
    FetchAdmin --> RespAdmin["Responder KPIs globales, ingresos del mes en colones, alertas y accesos directos"]
```
