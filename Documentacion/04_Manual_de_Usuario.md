# Manual de Usuario - Sistema de Gestión Hotelera

Este manual explica cómo utilizar la aplicación de escritorio del **Hotel Costa Dorada** desde cualquiera de los tres perfiles disponibles: **Administrador**, **Recepcionista** y **Cliente (Huésped)**. Todos los precios y comprobantes se manejan en colones costarricenses (₡).

---

## 1. Inicio de sesión y registro de huéspedes

Al abrir la aplicación, la ventana inicia maximizada (pantalla completa). Si desea restaurarla o arrastrarla a otra pantalla, los paneles y formularios se ajustan automáticamente al tamaño disponible.

1. Verifique que en la parte inferior del formulario aparezca el servidor API conectado (por defecto `http://localhost:5295`).
2. En la pestaña **Iniciar sesión**, ingrese su usuario y contraseña y presione **Ingresar** (o la tecla `Enter`).
3. Si es un huésped nuevo, cambie a la pestaña **Registrarme como huésped**, complete su tipo y número de documento, nombre, correo, teléfono, usuario y contraseña, y presione **Crear cuenta**. El sistema iniciará sesión automáticamente como cliente.

### Cuentas iniciales del sistema

| Rol | Usuario | Contraseña | Acceso principal |
|---|---|---|---|
| Administrador | `admin` | `admin123` | Acceso completo (incluye catálogo, reportes y usuarios). |
| Recepcionista | `recepcion` | `recep123` | Operación diaria: mapa, reservas, check-in/out, clientes y comandas. |
| Cliente | `cliente` | `cliente123` | Portal de huésped: explorar suites, mis reservas y restaurante. |

---

## 2. Pantalla principal (Dashboard)

- **Menú lateral izquierdo:** permite abrir los módulos autorizados para su rol. El botón superior izquierdo permite colapsar o expandir el menú para ganar espacio.
- **Indicadores (KPIs):**
  - El administrador visualiza ocupación actual, llegadas hoy, salidas hoy e ingresos del mes en colones (₡), además del gráfico de distribución de habitaciones y las reservaciones recientes.
  - La recepcionista visualiza ocupación, llegadas, salidas y comandas activas en cocina.
  - El cliente visualiza sus estadías y un acceso directo para explorar habitaciones disponibles.
- **Actualización en tiempo real:** el indicador en la barra superior muestra si la conexión SignalR está activa (`En línea`), refrescando los datos automáticamente cuando otra estación registra cambios.
- **Cerrar sesión:** el botón **Salir** cierra la sesión, desconecta los eventos de la cuenta actual y regresa a la pantalla de inicio limpia.

---

## 3. Guía por módulo

### 3.1 Tipos de Habitación (Solo Administrador)
Permite crear, editar y eliminar categorías de habitaciones (por ejemplo: *Simple* ₡45,000, *Doble Estándar* ₡68,000, *Suite Ejecutiva* ₡110,000, *Familiar* ₡125,000 y *Suite Presidencial* ₡195,000 por noche). Si un tipo tiene habitaciones asociadas, el sistema impide eliminarlo para proteger la integridad de los datos.

### 3.2 Habitaciones y Mapa Visual (Administrador y Recepcionista)
- Muestra las habitaciones en dos vistas: **Mapa visual** (tarjetas codificadas por color) y **Tabla**.
- Colores de estado: Verde (*Disponible*), Rojo (*Ocupada*), Amarillo (*En limpieza*), Azul (*Reservada*), Gris (*Mantenimiento* y *Bloqueada*).
- La barra superior permite filtrar por tipo, estado, capacidad mínima, rango de tarifas en colones, solo activas, ordenamiento (piso/número, tarifa o capacidad) y disponibilidad por rango de fechas.
- El administrador puede registrar nuevas habitaciones, editar amenidades o desactivar cuartos sin reservas activas. La recepcionista puede actualizar el estado operativo (por ejemplo, liberar una habitación que salió de limpieza).

### 3.3 Clientes (Administrador y Recepcionista)
- Permite buscar huéspedes por nombre, identificación o correo, registrar nuevos clientes y actualizar sus datos de contacto y preferencias.
- Al seleccionar un cliente en la tabla, el panel inferior muestra su historial de estadías y el total facturado acumulado. Al presionar **Limpiar**, el historial se reinicia.

### 3.4 Nueva Reservación y Matriz de Ocupación (Administrador y Recepcionista)
1. Seleccione las fechas de entrada y salida desde los selectores de fecha o arrastrando en el calendario visual (`MonthCalendar`, hasta 62 días).
2. Indique la cantidad de huéspedes, la hora estimada de llegada y presione **Buscar disponibles**.
3. Seleccione el cliente y una habitación libre. El sistema cotiza automáticamente el desglose: tarifa base, recargo de temporada alta o fin de semana, personas extra (₡12,500 por noche), descuento de cliente frecuente (10%), IVA (13%), total en colones y anticipo mínimo (30%).
4. Si desea confirmar de inmediato, marque la opción de anticipo e indique el monto, método de pago y referencia (obligatoria en tarjeta o transferencia).
5. En la pestaña **Matriz de ocupación** puede revisar día por día el estado de todas las habitaciones dentro del rango elegido.

### 3.5 Check-in, Check-out y Pagos (Administrador y Recepcionista)
- Use la barra superior para buscar reservaciones por código, nombre, documento, estado, rango de fechas o habitación.
- **Editar reserva:** disponible para reservas en estado *Pendiente* o *Confirmada*. Si otro usuario modificó la reserva al mismo tiempo, el sistema muestra un aviso de concurrencia y recarga los datos actuales.
- **Check-in:** solo para reservas *Confirmadas* dentro de la fecha de estadía. Registre acompañantes y llaves entregadas; la habitación pasará automáticamente a *Ocupada*.
- **Pagos y abonos:** permite registrar pagos parciales o totales (Efectivo, Tarjeta o Transferencia) sin exceder el saldo pendiente. Desde la pestaña **Pagos y abonos** puede seleccionar cualquier pago y presionar **Imprimir comprobante PDF**.
- **Consumos de restaurante:** la segunda pestaña muestra el detalle de todos los pedidos cargados a la habitación.
- **Check-out:** solo disponible para estadías *En curso* sin comandas abiertas en cocina. Si existe saldo pendiente, se cobra en ese paso, se genera la factura final (con opción de guardarla en PDF) y la habitación pasa automáticamente a *En limpieza*.

### 3.6 Catálogo de Platillos y Categorías (Solo Administrador)
- **Pestaña Platillos:** permite agregar, editar o desactivar platillos (precio en colones, tiempo de preparación, disponibilidad e imagen opcional). No permite desactivar platillos que tengan pedidos abiertos.
- **Pestaña Categorías:** permite crear, modificar o desactivar categorías del menú. El sistema impide desactivar una categoría si todavía contiene platillos activos.

### 3.7 Restaurante y Comandas (Todos los roles)
- **Para realizar un pedido:** seleccione una estadía activa (*En curso*), agregue platillos desde las tarjetas del menú, elija la fecha y hora deseada de entrega, indique si es **Room Service** (aplica recargo del 10%) o **Mesa** (con número de mesa) y agregue instrucciones especiales si aplica. El cargo se suma automáticamente al folio de la habitación.
- **Modificar o cancelar:** un pedido solo se puede modificar o cancelar mientras esté en estado *Recibido* (y con al menos 15 minutos de anticipación si es programado). Al cancelar se solicita confirmación.
- **Seguimiento de cocina (Personal):** permite filtrar comandas por estado, fechas y habitación, y avanzar el flujo de preparación (`Recibido -> En Cocina -> En Camino -> Entregado`; los pedidos en mesa pasan directo de `En Cocina` a `Entregado`).

### 3.8 Reportes y Exportación (Solo Administrador)
Incluye 6 pestañas filtrables por año, rango de fechas, estado de reserva y estado de pedido:
1. **Ocupación período:** porcentaje de ocupación/compromiso, desglose por día y rendimiento por habitación.
2. **Ocupación mensual:** reservaciones y total facturado por mes.
3. **Ingresos y pagos:** pagos recibidos, hospedaje proyectado, consumos de restaurante y listado de transacciones.
4. **Platillos top:** ranking de los platillos más solicitados en el rango de fechas.
5. **Reservaciones:** listado filtrado por fechas y estado.
6. **Pedidos restaurante:** listado de comandas por fechas y estado.

El panel inferior dibuja un gráfico estadístico según la pestaña activa. Los botones **Excel** y **PDF** exportan los reportes cargados a archivos `.xlsx` y `.pdf` con montos en colones.

### 3.9 Portal del Huésped (Cliente)
- **Explorar Suites:** permite buscar habitaciones libres por fechas y huéspedes, ver la cotización detallada en colones y confirmar reservaciones directamente.
- **Mis Reservaciones:** muestra únicamente las reservaciones, pagos y saldos del huésped autenticado.

### 3.10 Gestión de Usuarios (Solo Administrador)
Permite crear cuentas para personal (`Administrador`, `Recepcionista`) o huéspedes (`Cliente`, vinculando un perfil de cliente disponible) y activar o desactivar cuentas existentes.

---

## 4. Asistente de Soporte en Tiempo Real

En la barra superior derecha se encuentra el botón **Asistente**. Al abrirlo se despliega un panel lateral que acompaña al usuario según su rol:

- **Cliente:** responde sobre sus propias reservaciones, saldo pendiente, pedidos de restaurante y movimientos recientes, con botones rápidos para ir a su portal o restaurante. Por seguridad y privacidad, rechaza consultas sobre ingresos del hotel, ocupación global, otros huéspedes o información confidencial.
- **Recepcionista:** informa ocupación del día, habitaciones en limpieza/mantenimiento/bloqueadas, llegadas y salidas programadas, comandas activas, alertas y actividad en vivo. Bloquea consultas sobre reportes financieros globales, usuarios y datos confidenciales.
- **Administrador:** muestra resumen operativo, ingresos del mes, alertas, movimientos recientes y accesos rápidos a todos los módulos.
- **Confidencialidad general:** para todos los roles (incluido el administrador), el asistente bloquea solicitudes de salarios, cuánto gana el personal o la gerencia, contraseñas o credenciales internas.
