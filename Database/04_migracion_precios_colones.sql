-- ============================================================================
-- Migración idempotente: actualización de tarifas y montos iniciales a colones (CRC)
-- Base de datos: hotel_db (SQL Server / SQLEXPRESS)
-- ============================================================================
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

BEGIN TRANSACTION;

-- 1. Tipos de habitación iniciales (tarifas reales por noche en Guanacaste, Costa Rica)
UPDATE dbo.TiposHabitacion SET PrecioBasePorNoche = 45000.00  WHERE Id = 1 AND PrecioBasePorNoche < 1000;
UPDATE dbo.TiposHabitacion SET PrecioBasePorNoche = 68000.00  WHERE Id = 2 AND PrecioBasePorNoche < 1000;
UPDATE dbo.TiposHabitacion SET PrecioBasePorNoche = 110000.00 WHERE Id = 3 AND PrecioBasePorNoche < 1000;
UPDATE dbo.TiposHabitacion SET PrecioBasePorNoche = 195000.00 WHERE Id = 4 AND PrecioBasePorNoche < 1000;
UPDATE dbo.TiposHabitacion SET PrecioBasePorNoche = 125000.00 WHERE Id = 5 AND PrecioBasePorNoche < 1000;

-- Cualquier otro tipo creado previamente con tarifa en dólares (< 1000)
UPDATE dbo.TiposHabitacion SET PrecioBasePorNoche = ROUND(PrecioBasePorNoche * 500.0, 2) WHERE PrecioBasePorNoche < 1000;

-- 2. Platillos iniciales del restaurante (precios reales en colones)
UPDATE dbo.Platillos SET Precio = 6500.00  WHERE Id = 1  AND Precio < 500;
UPDATE dbo.Platillos SET Precio = 5200.00  WHERE Id = 2  AND Precio < 500;
UPDATE dbo.Platillos SET Precio = 13500.00 WHERE Id = 3  AND Precio < 500;
UPDATE dbo.Platillos SET Precio = 16500.00 WHERE Id = 4  AND Precio < 500;
UPDATE dbo.Platillos SET Precio = 11200.00 WHERE Id = 5  AND Precio < 500;
UPDATE dbo.Platillos SET Precio = 3200.00  WHERE Id = 6  AND Precio < 500;
UPDATE dbo.Platillos SET Precio = 4500.00  WHERE Id = 7  AND Precio < 500;
UPDATE dbo.Platillos SET Precio = 4800.00  WHERE Id = 8  AND Precio < 500;
UPDATE dbo.Platillos SET Precio = 4400.00  WHERE Id = 9  AND Precio < 500;
UPDATE dbo.Platillos SET Precio = 2400.00  WHERE Id = 10 AND Precio < 500;
UPDATE dbo.Platillos SET Precio = 2100.00  WHERE Id = 11 AND Precio < 500;
UPDATE dbo.Platillos SET Precio = 6200.00  WHERE Id = 12 AND Precio < 500;

-- Cualquier otro platillo creado previamente en dólares (< 500)
UPDATE dbo.Platillos SET Precio = ROUND(Precio * 500.0, 2) WHERE Precio < 500;

-- 3. Reservaciones iniciales (recalculadas con IVA 13% y anticipo 30%)
UPDATE dbo.Reservaciones
SET SubtotalHospedaje = 135000.00, RecargoTemporada = 0.00, RecargoPersonasExtra = 0.00,
    DescuentoCliente = 13500.00, Impuestos = 15795.00, AjustesCheckOut = 0.00,
    CostoTotal = 137295.00, MontoAnticipoRequerido = 41188.50
WHERE Codigo = N'RES-2026-0001' AND CostoTotal < 5000;

UPDATE dbo.Reservaciones
SET SubtotalHospedaje = 330000.00, RecargoTemporada = 33000.00, RecargoPersonasExtra = 0.00,
    DescuentoCliente = 33000.00, Impuestos = 42900.00, AjustesCheckOut = 0.00,
    CostoTotal = 372900.00, MontoAnticipoRequerido = 111870.00
WHERE Codigo = N'RES-2026-0002' AND CostoTotal < 5000;

UPDATE dbo.Reservaciones
SET SubtotalHospedaje = 204000.00, RecargoTemporada = 0.00, RecargoPersonasExtra = 0.00,
    DescuentoCliente = 0.00, Impuestos = 26520.00, AjustesCheckOut = 0.00,
    CostoTotal = 230520.00, MontoAnticipoRequerido = 69156.00
WHERE Codigo = N'RES-2026-0003' AND CostoTotal < 5000;

UPDATE dbo.Reservaciones
SET SubtotalHospedaje = 585000.00, RecargoTemporada = 58500.00, RecargoPersonasExtra = 0.00,
    DescuentoCliente = 0.00, Impuestos = 83655.00, AjustesCheckOut = 0.00,
    CostoTotal = 727155.00, MontoAnticipoRequerido = 218146.50
WHERE Codigo = N'RES-2026-0004' AND CostoTotal < 5000;

UPDATE dbo.Reservaciones
SET SubtotalHospedaje = 272000.00, RecargoTemporada = 27200.00, RecargoPersonasExtra = 0.00,
    DescuentoCliente = 0.00, Impuestos = 38896.00, AjustesCheckOut = 0.00,
    CostoTotal = 338096.00, MontoAnticipoRequerido = 101428.80
WHERE Codigo = N'RES-2026-0005' AND CostoTotal < 5000;

-- Cualquier otra reservación creada previamente en dólares (< 5000)
UPDATE dbo.Reservaciones
SET SubtotalHospedaje = ROUND(SubtotalHospedaje * 500.0, 2),
    RecargoTemporada = ROUND(RecargoTemporada * 500.0, 2),
    RecargoPersonasExtra = ROUND(RecargoPersonasExtra * 500.0, 2),
    DescuentoCliente = ROUND(DescuentoCliente * 500.0, 2),
    Impuestos = ROUND(Impuestos * 500.0, 2),
    AjustesCheckOut = ROUND(AjustesCheckOut * 500.0, 2),
    CostoTotal = ROUND(CostoTotal * 500.0, 2),
    MontoAnticipoRequerido = ROUND(MontoAnticipoRequerido * 500.0, 2)
WHERE CostoTotal < 5000;

-- 4. Pagos iniciales y cualquier otro pago previo en dólares
UPDATE dbo.Pagos SET Monto = 75000.00  WHERE NumeroComprobante = N'REC-0001' AND Monto < 5000;
UPDATE dbo.Pagos SET Monto = 150000.00 WHERE NumeroComprobante = N'REC-0002' AND Monto < 5000;
UPDATE dbo.Pagos SET Monto = 70000.00  WHERE NumeroComprobante = N'REC-0003' AND Monto < 5000;
UPDATE dbo.Pagos SET Monto = 338096.00 WHERE NumeroComprobante = N'FAC-0001' AND Monto < 5000;
UPDATE dbo.Pagos SET Monto = ROUND(Monto * 500.0, 2) WHERE Monto < 5000;

-- 5. Detalles y pedidos de restaurante (recalculados con el precio en colones del platillo)
UPDATE dp
SET dp.PrecioUnitario = p.Precio,
    dp.Subtotal = p.Precio * dp.Cantidad
FROM dbo.DetallePedidos dp
INNER JOIN dbo.Platillos p ON p.Id = dp.PlatilloId
WHERE dp.PrecioUnitario < 500;

UPDATE pr
SET pr.Subtotal = tot.Sub,
    pr.RecargoServicio = CASE WHEN pr.EsRoomService = 1 THEN ROUND(tot.Sub * 0.10, 2) ELSE 0.00 END,
    pr.Total = tot.Sub + CASE WHEN pr.EsRoomService = 1 THEN ROUND(tot.Sub * 0.10, 2) ELSE 0.00 END
FROM dbo.PedidosRestaurante pr
INNER JOIN (
    SELECT PedidoId, SUM(Subtotal) AS Sub
    FROM dbo.DetallePedidos
    GROUP BY PedidoId
) tot ON tot.PedidoId = pr.Id
WHERE pr.Total <> (tot.Sub + CASE WHEN pr.EsRoomService = 1 THEN ROUND(tot.Sub * 0.10, 2) ELSE 0.00 END);

COMMIT TRANSACTION;
GO
