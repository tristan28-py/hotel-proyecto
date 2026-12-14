# Manual de Usuario — Sistema de Reservaciones y Gestión Hotelera

**Sistema:** Hotel Costa Dorada — Gestión Integral Hotelera y Restaurante  
**Versión del documento:** 3.0 (Edición de Entrega Final)  
**Plataforma:** Aplicación de escritorio Windows Forms (.NET 10) conectada a ASP.NET Core Web API  
**Moneda e impuestos:** Colones costarricenses (`₡`, cultura `es-CR`) · IVA configurable (13% por defecto)  
**Perfiles cubiertos:** Administrador · Recepcionista · Cliente (Huésped)

---

## Tabla de contenido

1. [Introducción y propósito del sistema](#1-introducción-y-propósito-del-sistema)
2. [Requisitos previos y puesta en marcha](#2-requisitos-previos-y-puesta-en-marcha)
3. [Inicio de sesión, registro y cuentas de prueba](#3-inicio-de-sesión-registro-y-cuentas-de-prueba)
4. [Matriz de permisos por rol](#4-matriz-de-permisos-por-rol)
5. [Pantalla principal (Dashboard) y navegación](#5-pantalla-principal-dashboard-y-navegación)
6. [Guía detallada módulo por módulo](#6-guía-detallada-módulo-por-módulo)
   - [6.1 Tipos de Habitación](#61-tipos-de-habitación-solo-administrador)
   - [6.2 Habitaciones y Mapa Visual](#62-habitaciones-y-mapa-visual-administrador-y-recepcionista)
   - [6.3 Gestión de Clientes](#63-gestión-de-clientes-administrador-y-recepcionista)
   - [6.4 Nueva Reservación y Matriz de Ocupación](#64-nueva-reservación-y-matriz-de-ocupación-administrador-y-recepcionista)
   - [6.5 Edición de Reservaciones](#65-edición-de-reservaciones-administrador-y-recepcionista)
   - [6.6 Check-in, Check-out, Pagos y Facturación](#66-check-in-check-out-pagos-y-facturación-administrador-y-recepcionista)
   - [6.7 Catálogo de Platillos y Categorías](#67-catálogo-de-platillos-y-categorías-solo-administrador)
   - [6.8 Restaurante y Control de Comandas](#68-restaurante-y-control-de-comandas-todos-los-roles)
   - [6.9 Reportes Estadísticos y Exportación](#69-reportes-estadísticos-y-exportación-solo-administrador)
   - [6.10 Portal del Huésped](#610-portal-del-huésped-solo-cliente)
   - [6.11 Gestión de Usuarios](#611-gestión-de-usuarios-solo-administrador)
   - [6.12 Auditoría Operativa en Vivo](#612-auditoría-operativa-en-vivo-administrador-y-recepcionista)
7. [Motor de tarifas y ejemplo práctico de cálculo](#7-motor-de-tarifas-y-ejemplo-práctico-de-cálculo)
8. [Asistente de soporte en tiempo real](#8-asistente-de-soporte-en-tiempo-real)
9. [Flujos rápidos de operación diaria](#9-flujos-rápidos-de-operación-diaria)
10. [Mensajes frecuentes y solución rápida de problemas](#10-mensajes-frecuentes-y-solución-rápida-de-problemas)
11. [Glosario de términos](#11-glosario-de-términos)

---

## 1. Introducción y propósito del sistema

El **Sistema de Reservaciones y Gestión Hotelera del Hotel Costa Dorada** centraliza las operaciones diarias de hospedaje y gastronomía en una aplicación de escritorio moderna y responsiva. Permite coordinar en tiempo real:

- El inventario de habitaciones, categorías, amenidades y estados operativos.
- El registro e historial de huéspedes nacionales e internacionales.
- Las reservaciones con prevención automática de traslapes y cotización dinámica en colones (`₡`).
- El registro de **Check-in**, **pagos parciales/totales**, consumos cargados a habitación y **Check-out** con factura PDF.
- El módulo de **Restaurante y Room Service**, con seguimiento de comandas de cocina y liquidación unificada en el folio del huésped.
- Los reportes gerenciales con gráficos estadísticos y exportación a **Excel (`.xlsx`)** y **PDF (`.pdf`)**.
- La sincronización en vivo entre múltiples estaciones mediante **SignalR** y un **Asistente de Soporte** aislado por rol.

> **Referencia visual de procesos:** Para consultar el recorrido paso a paso de cada proceso en formato gráfico, revise el documento complementario [06_Diagramas_de_Flujo.md](06_Diagramas_de_Flujo.md).

---

## 2. Requisitos previos y puesta en marcha

Antes de abrir la aplicación de escritorio, asegúrese de que:

1. El servicio de base de datos **SQL Server** (`hotel_db`) esté en ejecución.
2. El servidor de la **API (`Hotel.Api`)** esté encendido (por defecto en `http://localhost:5295`).
3. Su computadora cuente con **Windows 10 o Windows 11** y el runtime de **.NET 10**.

> **Nota sobre la ventana:** La aplicación inicia maximizada para aprovechar el espacio de trabajo. Si la restaura o la mueve a otro monitor, todos los paneles, tarjetas y tablas se reacomodan automáticamente sin cortar botones ni montos.

---

## 3. Inicio de sesión, registro y cuentas de prueba

Al abrir la aplicación se muestra la pantalla **`FrmLogin`**, dividida en dos pestañas:

### 3.1 Iniciar sesión con una cuenta existente
1. En la pestaña **Iniciar sesión**, escriba su **Usuario** y **Contraseña**. (La configuración avanzada de URL del servidor permanece oculta por defecto para una apariencia limpia; el personal técnico puede alternarla con `Ctrl + Shift + S`).
2. Presione el botón **Ingresar** o pulse la tecla `Enter`.
3. El sistema validará sus credenciales y abrirá automáticamente el tablero correspondiente a su rol.

### 3.2 Registrarse como nuevo huésped (Auto-registro)
1. Seleccione la pestaña **Crear cuenta**.
2. Complete en orden los 7 campos obligatorios marcados con `*`:
   - **Documento (`*`):** Tipo (`Cédula`, `DNI` o `Pasaporte`) y número único en el sistema.
   - **Nombres (`*`)** y **Apellidos (`*`)**.
   - **Correo (`*`)** (validado en formato estándar) y **Teléfono (`*`)**.
   - **Usuario (`*`)** (entre 3 y 50 caracteres sin espacios) y **Contraseña (`*`)** (mínimo 6 caracteres).
3. Presione **Crear cuenta de huésped**. Si falta algún dato, el sistema señalará todos los campos pendientes de arriba hacia abajo de una sola vez. Cuando todo esté completo, creará su perfil de huésped y abrirá el **Portal del Huésped**.

### 3.3 Cuentas iniciales precargadas

| Rol | Usuario | Contraseña | Descripción del acceso |
|---|---|---|---|
| **Administrador** | `admin` | `admin123` | Control total: catálogos, habitaciones, reservas, caja, restaurante, reportes gerenciales y gestión de usuarios. |
| **Recepcionista** | `recepcion` | `recep123` | Operación diaria: mapa de habitaciones, clientes, reservas, check-in/out, pagos y comandas de restaurante. |
| **Cliente** | `cliente` | `cliente123` | Autogestión: explorar suites disponibles, cotizar y reservar, consultar sus pagos/saldos y pedir en el restaurante durante su estadía activa. |

---

## 4. Matriz de permisos por rol

La interfaz adapta automáticamente el menú lateral, las acciones visibles y el asistente de soporte según el perfil autenticado. Adicionalmente, el servidor API vuelve a verificar el rol en cada petición.

| Módulo / Funcionalidad | Administrador | Recepcionista | Cliente (Huésped) |
|---|:---:|:---:|:---:|
| Dashboard con KPIs globales e ingresos del mes | Sí | Parcial (sin ingresos) | Solo resumen personal |
| Tipos de Habitación (CRUD) | Sí | No | Solo consulta catálogo |
| Habitaciones — Mapa visual y filtros | Sí | Sí | Vía Portal del Huésped |
| Habitaciones — Crear / Editar / Desactivar | Sí | No | No |
| Habitaciones — Cambiar estado operativo | Sí | Sí | No |
| Clientes — Buscar / Crear / Editar / Historial | Sí | Sí | Solo sus propios datos |
| Nueva Reservación y Matriz de Ocupación | Sí | Sí | Vía Portal (para sí mismo) |
| Editar / Confirmar / Cancelar Reservaciones | Sí | Sí | Solo propias (según estado) |
| Check-in y Check-out | Sí | Sí | No |
| Pagos — Efectivo, Tarjeta, Transferencia y PDF | Sí | Sí | Tarjeta/Transferencia propios (sin efectivo) |
| Catálogo de Platillos y Categorías (CRUD) | Sí | No | Solo lectura en menú |
| Restaurante — Realizar pedidos a habitación/mesa | Sí | Sí | Sí (solo su estadía `EnCurso`) |
| Restaurante — Cambiar estado de comandas cocina | Sí | Sí | No |
| Reportes (6 pestañas) y Exportar Excel / PDF | Sí | No | No |
| Auditoría Operativa en Vivo (`FrmAuditoriaOperativa`) | Sí | Sí | No |
| Gestión de Usuarios (crear / activar / desactivar / eliminar) | Sí | No | No |
| Asistente de Soporte en tiempo real | Contexto completo | Contexto operativo | Contexto estrictamente personal |

---

## 5. Pantalla principal (Dashboard) y navegación

Al iniciar sesión se abre **`FrmPrincipal`**:

- **Menú lateral izquierdo (Sidebar):** organiza los módulos habilitados para su rol. Puede colapsarlo o expandirlo con el botón de menú superior izquierdo para trabajar con tablas amplias.
- **Barra superior:**
  - Muestra el título del módulo activo, el nombre y rol del usuario autenticado.
  - **Indicador de tiempo real (`En línea` / `Reconectando`):** confirma si la conexión SignalR está activa. Cuando otra estación registra una reserva, un check-in o una comanda, las pantallas se refrescan automáticamente.
  - **Botón `Asistente`:** abre o cierra el panel lateral del Asistente de Soporte.
  - **Botón `Salir`:** cierra la sesión, desconecta SignalR, limpia el token en memoria y regresa de forma segura a `FrmLogin`.
- **Tarjetas de indicadores (KPIs) en el inicio:**
  - **Administrador:** porcentaje de ocupación actual, llegadas programadas hoy, salidas programadas hoy e ingresos del mes en colones (`₡`), además del gráfico de distribución de habitaciones por estado y la tabla de reservaciones recientes.
  - **Recepcionista:** ocupación del día, llegadas hoy, salidas hoy, alerta de habitaciones en limpieza y comandas activas en cocina.
  - **Cliente:** tarjetas con sus estadías activas o próximas y acceso rápido a **Explorar Suites** y **Restaurante**.

---

## 6. Guía detallada módulo por módulo

### 6.1 Tipos de Habitación (Solo Administrador)
**Formulario:** `FrmTipoHabitacion`

Permite administrar las categorías tarifarias del hotel. El sistema incluye inicialmente 5 tipos configurados en colones:

| Tipo de Habitación | Capacidad Adultos | Capacidad Niños | Tarifa Base / Noche |
|---|:---:|:---:|---:|
| Simple | 1 | 1 | ₡45,000.00 |
| Doble Estándar | 2 | 2 | ₡68,000.00 |
| Suite Ejecutiva | 2 | 2 | ₡110,000.00 |
| Familiar | 4 | 3 | ₡125,000.00 |
| Suite Presidencial | 4 | 2 | ₡195,000.00 |

**Operaciones paso a paso:**
1. **Crear:** presione **Limpiar**, complete nombre, descripción, capacidad máxima de adultos, capacidad de niños y tarifa base por noche (`> 0`), y haga clic en **Guardar**.
2. **Editar:** seleccione una fila en la tabla, modifique los campos deseados y presione **Guardar**.
3. **Eliminar:** seleccione el registro y haga clic en **Eliminar**. Por integridad referencial, el sistema **bloqueará la eliminación** si existen habitaciones (activas o inactivas) asignadas a ese tipo.

---

### 6.2 Habitaciones y Mapa Visual (Administrador y Recepcionista)
**Formulario:** `FrmHabitaciones`

Ofrece dos formas de visualizar el inventario físico (12 habitaciones precargadas en 4 pisos): **Mapa visual** (tarjetas por color) y **Tabla**.

#### Código de colores por estado operativo

| Estado operativo | Color visual | Significado y disponibilidad |
|---|---|---|
| **Disponible** | Verde | Lista para recibir huéspedes o nuevas reservas. |
| **Reservada** | Azul | Tiene una reserva próxima confirmada. |
| **Ocupada** | Rojo | Estadía en curso (`Check-in` realizado). |
| **En limpieza** | Amarillo / Ámbar | Recién liberada tras un `Check-out`; pendiente de aseo. |
| **En mantenimiento** | Gris | Fuera de servicio temporal; no admite reservas. |
| **Bloqueada** | Púrpura / Gris oscuro | Bloqueada administrativamente; no admite reservas. |

**Filtros y acciones:**
- **Barra de filtros:** filtre por tipo de habitación, estado operativo, capacidad mínima, rango de tarifa en colones, solo habitaciones activas, criterio de ordenamiento (piso/número, tarifa ascendente/descendente, capacidad) y disponibilidad para un rango de fechas específico.
- **Cambio rápido de estado (Administrador y Recepcionista):** haga clic en una habitación del mapa o tabla, elija el nuevo estado operativo (por ejemplo, pasar de `En limpieza` a `Disponible`) y presione **Actualizar estado**.
- **Alta, edición y desactivación (Solo Administrador):** registre número único, piso, tipo y amenidades (*Jacuzzi*, *Vista al mar*, *Wi-Fi 6*, *Frigobar* y amenidades adicionales). No se permite desactivar una habitación con reservaciones vigentes ni cambiarla a un tipo de menor capacidad si una reserva futura supera ese cupo.

---

### 6.3 Gestión de Clientes (Administrador y Recepcionista)
**Formulario:** `FrmClientes`

Centraliza el padrón de huéspedes nacionales y extranjeros.

1. **Buscar:** escriba parte del nombre, apellido, número de documento o correo electrónico en el cuadro de búsqueda y presione **Buscar**.
2. **Registrar o editar:** complete tipo y número de documento (no se permiten duplicados de `TipoDocumento + NumeroDocumento`), nombres, apellidos, nacionalidad, correo válido, teléfono principal, teléfono de emergencia, dirección, fecha de nacimiento, preferencias (ej. *piso alto, cama king*) y marque la casilla **Cliente frecuente** si aplica para el descuento del 10%.
3. **Historial del huésped:** al hacer clic sobre un cliente de la tabla, el panel inferior muestra automáticamente todas sus estadías previas y el **total facturado acumulado** en colones. El botón **Limpiar** reinicia tanto el formulario como el panel de historial.

---

### 6.4 Nueva Reservación y Matriz de Ocupación (Administrador y Recepcionista)
**Formulario:** `FrmNuevaReservacion`

Cuenta con dos pestañas principales: **Nueva Reservación** y **Matriz de Ocupación**.

#### Paso a paso para crear una reservación
1. **Selección de fechas:** elija la fecha de entrada y salida usando los controles de fecha o arrastrando directamente en el calendario visual (`MonthCalendar`, rango de hasta 62 días). La fecha de salida debe ser estrictamente posterior a la entrada.
2. **Parámetros de búsqueda:** indique la cantidad de huéspedes, la hora estimada de llegada y (opcionalmente) el tipo de habitación deseado. Presione **Buscar disponibles**.
3. **Regla anti-traslape:** el sistema consulta al servidor únicamente habitaciones libres en el intervalo `[FechaInicio, FechaFin)` (una habitación cuyo huésped sale el día 15 sí está libre para una entrada el mismo día 15).
4. **Selección y cotización en tiempo real:** seleccione el **Cliente** y la **Habitación** disponible. El panel de cotización calcula y desglosa al instante:
   - Noches y tarifa base por noche.
   - Recargo por temporada alta / fin de semana.
   - Recargo por personas extra.
   - Descuento de cliente frecuente (10% si aplica).
   - IVA (13%) y **Costo Total** en colones.
   - **Anticipo mínimo requerido (30%)** para confirmar.
5. **Confirmación y anticipo opcional:**
   - Si no registra anticipo en este paso, la reserva se crea en estado **`PendientePago`**.
   - Si marca **Registrar anticipo ahora**, indique el monto (al menos el 30% del total para pasar directo a **`Confirmada`**), seleccione el método de pago (`Efectivo`, `TarjetaCredito`, `TarjetaDebito` o `TransferenciaBancaria`) e ingrese el número de referencia (obligatorio para tarjeta o transferencia).
6. Presione **Guardar Reservación**. El sistema genera un código único legible (ej. `RES-2026-0006`) dentro de una transacción segura.

#### Pestaña Matriz de Ocupación
Seleccione un rango de fechas y presione **Consultar matriz** para ver una cuadrícula donde cada fila es una habitación y cada columna es un día, coloreada según el estado (`Disponible`, `Reservada`, `Ocupada`, `Mantenimiento`, `Bloqueada`).

---

### 6.5 Edición de Reservaciones (Administrador y Recepcionista)
**Formulario:** `FrmEditarReservacion` (accesible desde `FrmCheckInOut`)

Permite modificar fechas, habitación, cantidad de huéspedes, hora de llegada u observaciones de reservas en estado **`PendientePago`** o **`Confirmada`**.

- Al cambiar fechas o habitación, el sistema vuelve a verificar disponibilidad y recalcula la cotización automáticamente.
- **Control de concurrencia (`RowVersion`):** si otro recepcionista modificó esa misma reserva mientras usted la estaba editando, el sistema mostrará un aviso de conflicto y recargará los datos más recientes para evitar sobrescribir cambios ajenos.

---

### 6.6 Recepción, Salidas, Pagos y Folio (Administrador y Recepcionista)
**Formulario:** `FrmCheckInOut`

Es el centro de operaciones guiado por etapas de recepción y caja: al seleccionar una reservación, la barra de paso indica la etapa actual y muestra únicamente los paneles correspondientes (evitando confusión con botones que no aplican al estado vigente).

#### Búsqueda y filtros
Filtre reservaciones por código (`RES-...`), nombre o documento del cliente, habitación, estado o rango de fechas. Al seleccionar una reservación, la pantalla carga su **Estado de Cuenta Unificado** (hospedaje + ajustes + consumos de restaurante − pagos realizados = saldo pendiente) y habilita dos pestañas inferiores: **Pagos y abonos** y **Consumos de restaurante**.

#### A. Confirmar llegada (Check-in)
- **Requisito:** la reservación debe figurar como **`En espera de llegada`** (estado interno `Confirmada`) y dentro de la ventana de fechas de la estadía.
- **Pasos:** seleccione la reserva, registre los nombres de **Acompañantes** (si hay) y las **Llaves magnéticas asignadas** (ej. `Llave 201-A, 201-B`), y presione **Confirmar llegada**.
- **Resultado:** la reserva pasa a **`En curso`**, se registra la fecha/hora real de llegada, la habitación cambia automáticamente a **`Ocupada`** y el huésped queda habilitado para pedir en el Restaurante.

#### B. Registrar Pagos / Abonos parciales y emitir comprobante PDF
- **Pasos:** ingrese el monto a abonar (debe ser `> 0` y no exceder el saldo pendiente), elija el método de pago (*Efectivo*, *Tarjeta de crédito*, *Tarjeta de débito* o *Transferencia bancaria*) y escriba la referencia si es tarjeta o transferencia. Presione **Registrar abono**.
- Si una reserva en estado `Pendiente` (`PendientePago`) acumula abonos mayores o iguales al anticipo mínimo (30%), pasa automáticamente a **`En espera de llegada`** (`Confirmada`).
- **Imprimir comprobante PDF:** seleccione cualquier pago en la pestaña **Pagos y abonos** y presione **Imprimir comprobante PDF** para generar y guardar el recibo o factura desglosada.
- **Inmutabilidad:** los pagos confirmados nunca se eliminan físicamente, preservando la auditoría contable.

#### C. Finalizar salida y factura final (Check-out)
- **Requisitos:** la reservación debe estar **`En curso`** y **no debe tener comandas de restaurante abiertas** (en estado `Recibido`, `EnCocina` o `EnCamino`).
- **Pasos:**
  1. Inspeccione el detalle de hospedaje y la pestaña **Consumos de restaurante**.
  2. Si aplica un cargo o descuento autorizado en la inspección de salida (por ejemplo, minibar o daño), ingréselo en **Ajustes / minibar**.
  3. Si queda saldo pendiente, el panel muestra la liquidación previa para cobrar el 100% del saldo antes de emitir el documento.
  4. Presione **Finalizar salida y emitir factura**.
- **Resultado:** el sistema registra la hora real de salida, cobra el saldo final, emite el número único de factura final (`FAC-...`) con opción de guardarla en PDF, marca la reservación como **`Completada`** y pasa automáticamente la habitación a **`En limpieza`**.

#### D. Cancelar reservación
Disponible para reservas en estado `PendientePago` o `Confirmada` (previa confirmación del usuario). Si la habitación figuraba como `Reservada` para esa estadía, se libera automáticamente.

---

### 6.7 Catálogo de Platillos y Categorías (Solo Administrador)
**Formulario:** `FrmPlatillos`

Contiene dos pestañas para gestionar la oferta gastronómica (6 categorías y 30 platillos del menú de Playa Conchal con fotografías locales):

- **Pestaña Platillos:** permita crear, editar y activar/desactivar platillos indicando categoría, nombre, descripción, precio en colones (`₡`), tiempo estimado de preparación en minutos, disponibilidad actual e imagen opcional.
  - *Regla de protección:* no es posible desactivar un platillo que forme parte de un pedido actualmente abierto en cocina.
- **Pestaña Categorías:** permite crear, editar y activar/desactivar categorías (*Entradas*, *Platos Fuertes*, *Guarniciones*, *Postres*, *Bebidas*, *Vinos*).
  - *Regla de protección:* el sistema impide desactivar una categoría mientras aún tenga platillos activos asociados.

---

### 6.8 Restaurante y Control de Comandas (Todos los roles)
**Formulario:** `FrmRestauranteHuespedes`

#### Realizar un nuevo pedido
1. **Verificación de estadía activa:** si es huésped (`Cliente`), el sistema muestra directamente su habitación activa en curso (o le avisa si su reservación sigue **`En espera de llegada`** en Recepción). Si tiene varias habitaciones activas o es personal de recepción/admin, puede elegirla en el desplegable.
2. Explore las tarjetas visuales del menú por categoría o buscador y agregue uno o varios platillos con **`+ Agregar`**.
3. Configure la modalidad y revise el **tiempo estimado en vivo**:
   - **A mi habitación (+10%):** aplica recargo de servicio a habitación y calcula preparación + traslado.
   - **Mesa en salón (auto):** asigna automáticamente la primera mesa libre (`M-01`..`M-15`) según las comandas activas de cocina y calcula la demora estimada en minutos.
   - **Entrega deseada e instrucciones:** dentro del horario de restaurante (`06:00` a `23:00`), con notas para cocina.
4. Presione el botón principal (**`Pedir a habitación`** o **`Pedir en mesa M-XX`**). El importe se suma automáticamente al folio de la estadía y muestra confirmación con destino y tiempo aproximado de entrega.

#### Modificar o cancelar un pedido
- Un pedido **solo puede modificarse o cancelarse mientras se encuentre en estado `Recibido`** (y con al menos **15 minutos** de anticipación si fue programado para una hora futura).
- Al cancelar, el sistema solicita confirmación explícita. Una vez que cocina toma el pedido (`En cocina`), ya no puede alterarse ni cancelarse.

#### Seguimiento de comandas
- **Huéspedes (`Cliente`):** visualizan una lista limpia de sus propios pedidos y su avance en tiempo real, con botón **`Actualizar`**.
- **Personal (`Administrador` y `Recepcionista`):** dispone de filtros por estado, rango de fechas y habitación, resaltando automáticamente el **siguiente paso lógico** de la comanda seleccionada:
  - **A la habitación:** `Recibido` → `En cocina` → `En camino` → `Entregado`
  - **Mesa en salón:** `Recibido` → `En cocina` → `Entregado`

---

### 6.9 Reportes Estadísticos y Exportación (Solo Administrador)
**Formulario:** `FrmReportesOcupacion`

Reúne los 6 reportes estratégicos del hotel en pestañas independientes, con filtros superiores por **Año**, **Fecha inicio / Fecha fin**, **Estado de reservación** y **Estado de pedido**:

1. **Ocupación por período:** tasa de ocupación y compromiso, desglose diario y rendimiento por habitación.
2. **Ocupación mensual:** cantidad de reservaciones y total facturado mes a mes para el año seleccionado.
3. **Ingresos y pagos:** total recaudado en pagos, hospedaje proyectado, consumos de restaurante y detalle de transacciones.
4. **Platillos más solicitados (Top):** ranking de los platillos con mayor volumen de venta y monto generado.
5. **Reservaciones:** listado completo filtrado por rango de fechas y estado.
6. **Pedidos de restaurante:** listado de comandas filtrado por fechas y estado.

- **Gráfico dinámico inferior:** se dibuja automáticamente según la pestaña activa.
- **Exportar a Excel (`.xlsx`):** botón **Excel** — genera un libro con formato tabular limpio y columnas numéricas en colones (`ClosedXML`).
- **Exportar a PDF (`.pdf`):** botón **PDF** — genera un documento listo para imprimir o presentar (`QuestPDF`).

---

### 6.10 Portal del Huésped (Solo Cliente)
**Formulario:** `FrmPortalHuesped`

Interfaz diseñada en 3 pasos claros (`1. Fechas y huéspedes → 2. Seleccione su suite → 3. Resumen y confirmación`):

- **Pestaña Explorar Suites:** muestra las habitaciones disponibles con fotografía real, amenidades y tarifa por noche. Al pulsar **`Reservar esta suite`**, se abre un calendario interactivo para confirmar fecha de entrada, salida y huéspedes; luego el panel derecho muestra el desglose financiero alineado y el botón principal **`Confirmar reservación`**. Al crearla con el 30% de anticipo, el sistema informa claramente que la reserva queda **`En espera de llegada`** hasta que Recepción registre su ingreso.
- **Pestaña Mis Reservaciones:** muestra únicamente las reservaciones pertenecientes al huésped autenticado, su estado legible (`Pendiente`, `En espera de llegada`, `En curso`, `Completada`), historial de pagos con formato amigable, saldo pendiente y botón para cancelar si aún está permitido.

---

### 6.11 Gestión de Usuarios (Solo Administrador)
**Formulario:** `FrmUsuarios`

Permite administrar las cuentas de acceso del sistema:
- **Crear usuario:** defina nombre completo, nombre de usuario único, contraseña (almacenada con hash seguro PBKDF2-SHA256) y rol (`Administrador`, `Recepcionista` o `Cliente`). Si el rol es `Cliente`, seleccione el registro de cliente sin cuenta activa al que se vinculará.
- **Activar / Desactivar cuentas:** suspende o reactiva accesos de forma inmediata (la API rechaza tokens de usuarios desactivados en su siguiente solicitud). Por seguridad, el sistema **no permite desactivar su propia sesión activa ni desactivar al último Administrador activo**.
- **Eliminar usuario:** permite borrar cuentas de prueba o personal temporal que no tengan reservaciones dependientes, solicitando confirmación explícita y bloqueando automáticamente la eliminación de la cuenta propia, del último administrador activo o de usuarios vinculados a huéspedes con reservaciones.

---

### 6.12 Auditoría Operativa en Vivo (Administrador y Recepcionista)
**Formulario:** `FrmAuditoriaOperativa`

Accesible desde el menú lateral (**`Auditoría en vivo`**) para monitorear la operación del hotel en tiempo real:
- **Tarjetas KPI y alertas:** resume el total de eventos registrados, movimientos de recepción/reservas/pagos, eventos de restaurante y alertas operativas pendientes.
- **Bitácora en vivo (`SignalR`):** muestra hora, módulo, acción, usuario responsable, rol y detalle de cada movimiento conforme ocurre, con filtros por módulo (`Todos`, `Reservaciones`, `Habitaciones`, `Restaurante`, `Pagos`) y buscador instantáneo por texto.

---

## 7. Motor de tarifas y ejemplo práctico de cálculo

El sistema aplica la siguiente fórmula oficial en `CalculadoraTarifas`:

$$\text{Base Imponible} = (\text{Noches} \times \text{TarifaBase} \times \text{FactorTemporada}) + \text{RecargoPersonasExtra} - \text{DescuentoCliente}$$

$$\text{Costo Total} = \text{Base Imponible} + (\text{Base Imponible} \times \text{IVA})$$

### Reglas vigentes en Hotel Costa Dorada

| Concepto | Regla aplicada |
|---|---|
| **Temporada Alta (+25%)** | Semana Santa (calculada dinámicamente cada año), julio y agosto (verano), y del 15 de diciembre al 10 de enero (Navidad/Año Nuevo). |
| **Fin de semana (+15%)** | Noches de viernes y sábado (acumulable con temporada alta si coinciden). |
| **Personas extra** | `₡12,500.00` por cada huésped que supere la capacidad base de adultos de la habitación, multiplicado por las noches. |
| **Cliente frecuente** | Descuento del **10%** sobre el subtotal base de hospedaje. |
| **Impuesto (IVA)** | **13%** por defecto (configurable en `appsettings.json` entre 0% y 30%). |
| **Anticipo mínimo** | **30%** del Costo Total para confirmar la reservación. |
| **Room Service** | **10%** de recargo sobre el subtotal del pedido de restaurante (0% si es en mesa). |

### Ejemplo práctico numérico
Supongamos una **Suite Ejecutiva** (`₡110,000/noche`, capacidad base 2 adultos) reservada por **2 noches** (jueves y viernes en temporada regular) para **3 huéspedes**, por un **Cliente Frecuente**:

1. **Subtotal base:** $2 \times ₡110,000 = ₡220,000.00$
2. **Recargo fin de semana (viernes +15%):** $₡110,000 \times 0.15 = ₡16,500.00$
3. **Recargo persona extra (1 extra × 2 noches):** $1 \times ₡12,500 \times 2 = ₡25,000.00$
4. **Descuento cliente frecuente (-10% sobre subtotal base):** $-₡22,000.00$
5. **Base imponible:** $220,000 + 16,500 + 25,000 - 22,000 = ₡239,500.00$
6. **IVA (13%):** $₡239,500 \times 0.13 = ₡31,135.00$
7. **Costo Total:** **$₡270,635.00**
8. **Anticipo mínimo para confirmar (30%):** **$₡81,190.50**

---

## 8. Asistente de soporte en tiempo real

Accesible en todo momento mediante el botón **Asistente** en la esquina superior derecha de `FrmPrincipal`. Despliega un panel lateral interactivo que combina consultas en tiempo real con botones de navegación rápida y estrictas barreras de seguridad por rol:

- **Perfil Cliente:** responde sobre sus reservaciones activas, saldo pendiente, pedidos de restaurante y movimientos propios. Bloquea cualquier consulta sobre ocupación global, ingresos del hotel o datos de otros huéspedes.
- **Perfil Recepcionista:** informa ocupación actual, habitaciones en limpieza/mantenimiento/bloqueadas, llegadas y salidas del día, comandas activas y alertas operativas. Bloquea reportes financieros globales y gestión de usuarios.
- **Perfil Administrador:** entrega el panorama completo del hotel (ocupación, ingresos del mes, alertas, movimientos recientes) y accesos directos a todos los módulos.
- **Protección confidencial global:** para **todos los perfiles** (incluido el Administrador), el asistente rechaza solicitudes sobre salarios, remuneraciones del personal, contraseñas o credenciales internas.

---

## 9. Flujos rápidos de operación diaria

### Caso 1: De reservación telefónica a Check-in exitoso
1. Abra **Clientes** → verifique si el huésped existe o regístrelo.
2. Abra **Nueva Reservación** → elija fechas, huéspedes y habitación disponible → registre el anticipo del 30% con su método de pago → guarde (queda `Confirmada`).
3. El día de llegada, abra **Check-in / Check-out** → busque el código de reserva → ingrese acompañantes y llaves → presione **Realizar Check-in** (reserva `EnCurso`, habitación `Ocupada`).

### Caso 2: Pedido de Room Service cargado al folio y liquidación en Check-out
1. El huésped (desde su portal) o la recepcionista abre **Restaurante** → selecciona la estadía `EnCurso` → agrega platillos → marca **Room Service** → confirma el pedido.
2. Cocina/recepción avanza la comanda en la pestaña de seguimiento: `Recibido` → `EnCocina` → `EnCamino` → `Entregado`.
3. Al finalizar la estadía, en **Check-in / Check-out**, recepción verifica que no existan comandas pendientes, cobra el saldo consolidado (hospedaje + restaurante) y presiona **Realizar Check-out** → imprime la factura PDF y la habitación pasa a `EnLimpieza`.
4. Cuando ama de llaves termina, recepción abre **Habitaciones** y cambia la habitación de `EnLimpieza` a `Disponible`.

---

## 10. Mensajes frecuentes y solución rápida de problemas

| Mensaje o situación | Causa habitual | Cómo resolverlo |
|---|---|---|
| *"No se pudo conectar con el servidor API"* | La API (`Hotel.Api`) no está corriendo o la URL en `FrmLogin` es incorrecta. | Inicie `Hotel.Api` y confirme que la URL configurada sea `http://localhost:5295`. |
| *"La habitación ya cuenta con una reservación en el rango seleccionado"* | Existe un traslape con otra reserva `PendientePago`, `Confirmada` o `EnCurso`. | Presione **Buscar disponibles** nuevamente y seleccione otra habitación o ajuste las fechas. |
| *"Conflicto de concurrencia (409): la reserva fue modificada por otro usuario"* | Otra estación cambió la misma reservación al mismo tiempo. | Presione **Aceptar** para recargar los datos actualizados y verifique el estado actual antes de repetir la acción. |
| *"No es posible realizar Check-out con pedidos de restaurante abiertos"* | La estadía aún tiene comandas en estado `Recibido`, `EnCocina` o `EnCamino`. | Vaya a **Restaurante**, entregue o cancele (si está en `Recibido`) las comandas abiertas y reintente el Check-out. |
| *"No se puede desactivar una categoría con platillos activos"* | Intento de desactivar una categoría que todavía contiene platillos vigentes. | Desactive o reasigne primero los platillos de esa categoría en la pestaña **Platillos**. |
| *"Debe indicar una referencia de transacción"* | Se seleccionó pago con tarjeta o transferencia bancaria sin comprobante/referencia. | Ingrese el número de autorización, voucher o comprobante bancario. |
| Indicador superior muestra `Desconectado` o `Reconectando` | Interrupción temporal del WebSocket SignalR. | El sistema reconecta automáticamente; también puede pulsar el botón de refrescar en el módulo activo. |

---

## 11. Glosario de términos

- **Anticipo (Seña):** Pago inicial mínimo equivalente al 30% del costo total requerido para confirmar una reservación.
- **Check-in:** Registro presencial de ingreso del huésped, asignación de llaves y activación de la estadía (`EnCurso`).
- **Check-out:** Cierre formal de la estadía, consolidación de consumos, cobro del saldo restante y emisión de factura final.
- **Comanda:** Orden de restaurante vinculada a una estadía activa que recorre estados de preparación en cocina.
- **Concurrencia optimista (`RowVersion`):** Mecanismo de base de datos que impide que dos usuarios sobrescriban silenciosamente la misma reservación al mismo tiempo.
- **Folio de habitación:** Cuenta corriente unificada del huésped que agrupa el hospedaje, ajustes autorizados y cargos del restaurante.
- **Intervalo semiabierto `[FechaInicio, FechaFin)`:** Regla de disponibilidad donde la fecha de salida no bloquea una nueva entrada ese mismo día.
- **Room Service:** Servicio de entrega de platillos directamente a la habitación del huésped (aplica 10% de recargo de servicio).
- **SignalR:** Tecnología de comunicación en tiempo real que sincroniza cambios entre estaciones abiertas sin recargar manualmente.
