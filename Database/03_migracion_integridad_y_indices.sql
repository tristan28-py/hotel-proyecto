-- ============================================================================
-- Script 03: Migración idempotente de integridad (CHECK), índice UNIQUE
--            filtrado, índices no agrupados y normalización segura de datos
--            semilla en hotel_db (SQL Server local y Azure SQL Database).
-- ============================================================================

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET NOCOUNT ON;
GO

-- ============================================================================
-- 1. NORMALIZACIÓN SEGURA DE DATOS SEMILLA (SOLO SI SIGUEN EN ESTADO SEMILLA)
-- ============================================================================

DECLARE @Hoy DATE = CAST(GETUTCDATE() AS DATE);

-- Habitación 304: pasar a Disponible solo si figura como Reservada y no tiene
-- ninguna reservación Confirmada o EnCurso vigente hoy.
UPDATE h
   SET h.EstadoOperativo = N'Disponible'
FROM dbo.Habitaciones h
WHERE h.Numero = N'304'
  AND h.EstadoOperativo = N'Reservada'
  AND NOT EXISTS (
      SELECT 1
      FROM dbo.Reservaciones r
      WHERE r.HabitacionId = h.Id
        AND r.Estado IN (N'Confirmada', N'EnCurso')
        AND r.FechaInicio <= @Hoy
        AND r.FechaFin > @Hoy
  );

-- RES-2026-0003: alinear inicio a @Hoy (3 noches) solo si continúa en estado
-- semilla futuro (Confirmada sin check-in, iniciando mañana y sin traslapes).
UPDATE r
   SET r.FechaInicio = @Hoy,
       r.FechaFin    = DATEADD(DAY, 3, @Hoy)
FROM dbo.Reservaciones r
WHERE r.Codigo = N'RES-2026-0003'
  AND r.Estado = N'Confirmada'
  AND r.FechaCheckInReal IS NULL
  AND r.FechaCheckOutReal IS NULL
  AND r.FechaInicio = DATEADD(DAY, 1, @Hoy)
  AND r.FechaFin = DATEADD(DAY, 4, @Hoy)
  AND NOT EXISTS (
      SELECT 1
      FROM dbo.Reservaciones otra
      WHERE otra.Id <> r.Id
        AND otra.HabitacionId = r.HabitacionId
        AND otra.Estado IN (N'PendientePago', N'Confirmada', N'EnCurso')
        AND otra.FechaInicio < DATEADD(DAY, 3, @Hoy)
        AND otra.FechaFin > @Hoy
  );
GO

-- ============================================================================
-- 2. RESTRICCIONES CHECK DE INTEGRIDAD
-- ============================================================================

-- Reservaciones
IF NOT EXISTS (
    SELECT 1 FROM sys.check_constraints
    WHERE name = N'CK_Reservaciones_SubtotalHospedaje'
      AND parent_object_id = OBJECT_ID(N'dbo.Reservaciones')
)
BEGIN
    ALTER TABLE dbo.Reservaciones
        WITH CHECK ADD CONSTRAINT CK_Reservaciones_SubtotalHospedaje
        CHECK (SubtotalHospedaje >= 0);
END;

IF NOT EXISTS (
    SELECT 1 FROM sys.check_constraints
    WHERE name = N'CK_Reservaciones_RecargoTemporada'
      AND parent_object_id = OBJECT_ID(N'dbo.Reservaciones')
)
BEGIN
    ALTER TABLE dbo.Reservaciones
        WITH CHECK ADD CONSTRAINT CK_Reservaciones_RecargoTemporada
        CHECK (RecargoTemporada >= 0);
END;

IF NOT EXISTS (
    SELECT 1 FROM sys.check_constraints
    WHERE name = N'CK_Reservaciones_RecargoPersonasExtra'
      AND parent_object_id = OBJECT_ID(N'dbo.Reservaciones')
)
BEGIN
    ALTER TABLE dbo.Reservaciones
        WITH CHECK ADD CONSTRAINT CK_Reservaciones_RecargoPersonasExtra
        CHECK (RecargoPersonasExtra >= 0);
END;

IF NOT EXISTS (
    SELECT 1 FROM sys.check_constraints
    WHERE name = N'CK_Reservaciones_DescuentoCliente'
      AND parent_object_id = OBJECT_ID(N'dbo.Reservaciones')
)
BEGIN
    ALTER TABLE dbo.Reservaciones
        WITH CHECK ADD CONSTRAINT CK_Reservaciones_DescuentoCliente
        CHECK (DescuentoCliente >= 0);
END;

IF NOT EXISTS (
    SELECT 1 FROM sys.check_constraints
    WHERE name = N'CK_Reservaciones_Impuestos'
      AND parent_object_id = OBJECT_ID(N'dbo.Reservaciones')
)
BEGIN
    ALTER TABLE dbo.Reservaciones
        WITH CHECK ADD CONSTRAINT CK_Reservaciones_Impuestos
        CHECK (Impuestos >= 0);
END;

IF NOT EXISTS (
    SELECT 1 FROM sys.check_constraints
    WHERE name = N'CK_Reservaciones_Anticipo'
      AND parent_object_id = OBJECT_ID(N'dbo.Reservaciones')
)
BEGIN
    ALTER TABLE dbo.Reservaciones
        WITH CHECK ADD CONSTRAINT CK_Reservaciones_Anticipo
        CHECK (MontoAnticipoRequerido >= 0);
END;

IF NOT EXISTS (
    SELECT 1 FROM sys.check_constraints
    WHERE name = N'CK_Reservaciones_CheckOutRequiereCheckIn'
      AND parent_object_id = OBJECT_ID(N'dbo.Reservaciones')
)
BEGIN
    ALTER TABLE dbo.Reservaciones
        WITH CHECK ADD CONSTRAINT CK_Reservaciones_CheckOutRequiereCheckIn
        CHECK (FechaCheckOutReal IS NULL OR FechaCheckInReal IS NOT NULL);
END;

-- PedidosRestaurante
IF NOT EXISTS (
    SELECT 1 FROM sys.check_constraints
    WHERE name = N'CK_PedidosRestaurante_Subtotal'
      AND parent_object_id = OBJECT_ID(N'dbo.PedidosRestaurante')
)
BEGIN
    ALTER TABLE dbo.PedidosRestaurante
        WITH CHECK ADD CONSTRAINT CK_PedidosRestaurante_Subtotal
        CHECK (Subtotal >= 0);
END;

IF NOT EXISTS (
    SELECT 1 FROM sys.check_constraints
    WHERE name = N'CK_PedidosRestaurante_RecargoServicio'
      AND parent_object_id = OBJECT_ID(N'dbo.PedidosRestaurante')
)
BEGIN
    ALTER TABLE dbo.PedidosRestaurante
        WITH CHECK ADD CONSTRAINT CK_PedidosRestaurante_RecargoServicio
        CHECK (RecargoServicio >= 0);
END;

IF NOT EXISTS (
    SELECT 1 FROM sys.check_constraints
    WHERE name = N'CK_PedidosRestaurante_MesaSiNoRoomService'
      AND parent_object_id = OBJECT_ID(N'dbo.PedidosRestaurante')
)
BEGIN
    ALTER TABLE dbo.PedidosRestaurante
        WITH CHECK ADD CONSTRAINT CK_PedidosRestaurante_MesaSiNoRoomService
        CHECK (EsRoomService = 1 OR (NumeroMesa IS NOT NULL AND LEN(LTRIM(RTRIM(NumeroMesa))) > 0));
END;

-- Usuarios: verificar antes que no existan cuentas Cliente sin ClienteId
IF NOT EXISTS (
    SELECT 1 FROM sys.check_constraints
    WHERE name = N'CK_Usuarios_ClienteId'
      AND parent_object_id = OBJECT_ID(N'dbo.Usuarios')
)
BEGIN
    IF EXISTS (SELECT 1 FROM dbo.Usuarios WHERE Rol = N'Cliente' AND ClienteId IS NULL)
    BEGIN
        THROW 50001, 'No se puede crear CK_Usuarios_ClienteId: existen usuarios con Rol = Cliente y ClienteId NULL.', 1;
    END;

    ALTER TABLE dbo.Usuarios
        WITH CHECK ADD CONSTRAINT CK_Usuarios_ClienteId
        CHECK (Rol <> N'Cliente' OR ClienteId IS NOT NULL);
END;
GO

-- ============================================================================
-- 3. ÍNDICE UNIQUE FILTRADO E ÍNDICES NO AGRUPADOS
-- ============================================================================

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = N'UX_Pagos_NumeroComprobante'
      AND object_id = OBJECT_ID(N'dbo.Pagos')
)
BEGIN
    CREATE UNIQUE NONCLUSTERED INDEX UX_Pagos_NumeroComprobante
        ON dbo.Pagos (NumeroComprobante)
        WHERE NumeroComprobante IS NOT NULL;
END;

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = N'IX_Habitaciones_Activa_Estado'
      AND object_id = OBJECT_ID(N'dbo.Habitaciones')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_Habitaciones_Activa_Estado
        ON dbo.Habitaciones (Activa, EstadoOperativo);
END;

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = N'IX_Reservaciones_Cliente_Estado'
      AND object_id = OBJECT_ID(N'dbo.Reservaciones')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_Reservaciones_Cliente_Estado
        ON dbo.Reservaciones (ClienteId, Estado);
END;

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = N'IX_Pagos_ReservacionId'
      AND object_id = OBJECT_ID(N'dbo.Pagos')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_Pagos_ReservacionId
        ON dbo.Pagos (ReservacionId);
END;

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = N'IX_Pagos_FechaPago'
      AND object_id = OBJECT_ID(N'dbo.Pagos')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_Pagos_FechaPago
        ON dbo.Pagos (FechaPago);
END;

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = N'IX_PedidosRestaurante_Reservacion_Estado'
      AND object_id = OBJECT_ID(N'dbo.PedidosRestaurante')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_PedidosRestaurante_Reservacion_Estado
        ON dbo.PedidosRestaurante (ReservacionId, EstadoPedido);
END;

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = N'IX_PedidosRestaurante_FechaPedido'
      AND object_id = OBJECT_ID(N'dbo.PedidosRestaurante')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_PedidosRestaurante_FechaPedido
        ON dbo.PedidosRestaurante (FechaPedido);
END;

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = N'IX_DetallePedidos_PedidoId'
      AND object_id = OBJECT_ID(N'dbo.DetallePedidos')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_DetallePedidos_PedidoId
        ON dbo.DetallePedidos (PedidoId);
END;

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = N'IX_DetallePedidos_PlatilloId'
      AND object_id = OBJECT_ID(N'dbo.DetallePedidos')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_DetallePedidos_PlatilloId
        ON dbo.DetallePedidos (PlatilloId);
END;
GO
