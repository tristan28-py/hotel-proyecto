# Diagrama Entidad-Relación y Diccionario de Datos (`hotel_db`)

La base de datos `hotel_db` en SQL Server se compone de 10 tablas normalizadas. Todas las tablas utilizan llaves primarias enteras autoincrementales (`IDENTITY`) y llaves foráneas explícitas para mantener la integridad referencial. Además, `Reservaciones` incluye una columna `RowVersion` para evitar sobrescrituras simultáneas desde distintas estaciones.

## Diagrama Entidad-Relación

```mermaid
erDiagram
    TiposHabitacion ||--o{ Habitaciones : "clasifica"
    Clientes ||--o{ Reservaciones : "realiza"
    Habitaciones ||--o{ Reservaciones : "asigna"
    Clientes |o--o| Usuarios : "vincula cuenta"
    Reservaciones ||--o{ Pagos : "registra"
    Reservaciones ||--o{ PedidosRestaurante : "carga consumos"
    CategoriasPlatillo ||--o{ Platillos : "agrupa"
    PedidosRestaurante ||--|{ DetallePedidos : "contiene"
    Platillos ||--o{ DetallePedidos : "referencia"

    TiposHabitacion {
        int Id PK
        nvarchar Nombre UK
        nvarchar Descripcion
        int CapacidadAdultos
        int CapacidadNinos
        decimal PrecioBasePorNoche
    }

    Habitaciones {
        int Id PK
        nvarchar Numero UK
        int Piso
        int TipoHabitacionId FK
        nvarchar EstadoOperativo
        bit TieneJacuzzi
        bit TieneVistaMar
        bit TieneWifi6
        bit TieneFrigobar
        nvarchar AmenidadesAdicionales
        bit Activa
    }

    Clientes {
        int Id PK
        nvarchar TipoDocumento
        nvarchar NumeroDocumento
        nvarchar Nombres
        nvarchar Apellidos
        nvarchar Nacionalidad
        nvarchar Email
        nvarchar Telefono
        nvarchar TelefonoEmergencia
        nvarchar Direccion
        date FechaNacimiento
        nvarchar Preferencias
        bit EsClienteFrecuente
        datetime2 FechaRegistro
    }

    Reservaciones {
        int Id PK
        nvarchar Codigo UK
        int ClienteId FK
        int HabitacionId FK
        date FechaInicio
        date FechaFin
        time HoraLlegadaPactada
        nvarchar Estado
        int CantidadHuespedes
        decimal SubtotalHospedaje
        decimal RecargoTemporada
        decimal RecargoPersonasExtra
        decimal DescuentoCliente
        decimal Impuestos
        decimal AjustesCheckOut
        decimal CostoTotal
        decimal MontoAnticipoRequerido
        datetime2 FechaCheckInReal
        datetime2 FechaCheckOutReal
        nvarchar Acompanantes
        nvarchar LlavesAsignadas
        nvarchar Observaciones
        datetime2 FechaCreacion
        rowversion RowVersion
    }

    Pagos {
        int Id PK
        int ReservacionId FK
        decimal Monto
        nvarchar MetodoPago
        datetime2 FechaPago
        nvarchar ReferenciaTransaccion
        nvarchar TipoComprobante
        nvarchar NumeroComprobante UK
        nvarchar Notas
    }

    CategoriasPlatillo {
        int Id PK
        nvarchar Nombre UK
        nvarchar Descripcion
        bit Activo
    }

    Platillos {
        int Id PK
        int CategoriaId FK
        nvarchar Nombre
        nvarchar Descripcion
        decimal Precio
        int TiempoPreparacionMinutos
        bit Disponible
        bit Activo
        nvarchar ImagenUrl
    }

    PedidosRestaurante {
        int Id PK
        int ReservacionId FK
        datetime2 FechaPedido
        datetime2 FechaHoraDeseada
        nvarchar EstadoPedido
        decimal Subtotal
        decimal RecargoServicio
        decimal Total
        bit EsRoomService
        nvarchar NumeroMesa
        nvarchar InstruccionesEspeciales
    }

    DetallePedidos {
        int Id PK
        int PedidoId FK
        int PlatilloId FK
        int Cantidad
        decimal PrecioUnitario
        decimal Subtotal
    }

    Usuarios {
        int Id PK
        nvarchar Username UK
        nvarchar PasswordHash
        nvarchar NombreCompleto
        nvarchar Rol
        int ClienteId FK
        bit Activo
        datetime2 FechaCreacion
    }
```

## Resumen de tablas y restricciones principales

| Tabla | Propósito | Restricciones e índices relevantes |
|---|---|---|
| `TiposHabitacion` | Catálogo de categorías de cuartos y tarifa base por noche en colones. | `Nombre` único, `PrecioBasePorNoche > 0`, `CapacidadAdultos >= 1`, `CapacidadNinos >= 0`. |
| `Habitaciones` | Inventario físico de habitaciones y su estado operativo actual. | `Numero` único, `Piso >= 1`, `CHECK` sobre `EstadoOperativo` (`Disponible`, `Reservada`, `Ocupada`, `EnLimpieza`, `EnMantenimiento`, `Bloqueada`). |
| `Clientes` | Registro de huéspedes nacionales y extranjeros. | Índice único compuesto `(TipoDocumento, NumeroDocumento)`, índice de búsqueda por apellidos y correo. |
| `Reservaciones` | Reservas y estadías con desglose de montos y control de check-in/check-out. | `Codigo` único, `FechaFin > FechaInicio`, `CantidadHuespedes >= 1`, `CHECK` de estados válidos, índice por `(HabitacionId, FechaInicio, FechaFin)` y columna `RowVersion` para concurrencia optimista. |
| `Pagos` | Historial inmutable de abonos y liquidaciones finales. | `Monto > 0`, `CHECK` sobre `MetodoPago` y `TipoComprobante`, índice único filtrado sobre `NumeroComprobante`. |
| `CategoriasPlatillo` | Agrupación del menú del restaurante. | `Nombre` único; la lógica de negocio impide desactivar categorías con platillos activos. |
| `Platillos` | Menú del hotel con precio en colones y tiempo estimado de preparación. | `Precio > 0`, `TiempoPreparacionMinutos >= 1`, relación obligatoria con `CategoriasPlatillo`. |
| `PedidosRestaurante` | Órdenes de Room Service o mesa cargadas al folio de una estadía `EnCurso`. | `Total >= 0`, `CHECK` de `EstadoPedido`, índice por `(ReservacionId, EstadoPedido)`. |
| `DetallePedidos` | Líneas de cada pedido con precio unitario congelado al momento de ordenar. | `Cantidad >= 1`, `PrecioUnitario > 0`, `Subtotal >= 0`. |
| `Usuarios` | Cuentas de acceso por rol (`Administrador`, `Recepcionista`, `Cliente`). | `Username` único, `CHECK` de roles permitidos, vínculo opcional a `Clientes` para cuentas de huésped. |
