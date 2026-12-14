-- ============================================================================
-- Script 05: Migración idempotente del menú gastronómico de Playa Conchal
--            (Reserva Conchal / Neenda Beach Club & Cocina Costeña Tica)
--            Asigna fotografías locales individuales a los 12 platillos base
--            e incorpora 18 especialidades nuevas sin alterar IDs ni precios base.
-- Base de datos: hotel_db (SQL Server / SQLEXPRESS)
-- ============================================================================
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET NOCOUNT ON;
GO

BEGIN TRANSACTION;

-- 1. Asignar ruta de imagen local individual a los 12 platillos semilla
UPDATE dbo.Platillos SET ImagenUrl = N'platillos/ceviche_corvina.jpg'      WHERE Nombre = N'Ceviche de Corvina Caribeño';
UPDATE dbo.Platillos SET ImagenUrl = N'platillos/bruschettas_caprese.jpg'  WHERE Nombre = N'Bruschettas Caprese';
UPDATE dbo.Platillos SET ImagenUrl = N'platillos/salmon_parrilla.jpg'      WHERE Nombre = N'Salmón a la Parrilla';
UPDATE dbo.Platillos SET ImagenUrl = N'platillos/lomo_fino_vino.jpg'       WHERE Nombre = N'Lomo Fino en Salsa de Vino';
UPDATE dbo.Platillos SET ImagenUrl = N'platillos/risotto_hongos.jpg'       WHERE Nombre = N'Risotto de Hongos Silvestres';
UPDATE dbo.Platillos SET ImagenUrl = N'platillos/papas_romero.jpg'         WHERE Nombre = N'Papas Rústicas al Romero';
UPDATE dbo.Platillos SET ImagenUrl = N'platillos/ensalada_cesar.jpg'       WHERE Nombre = N'Ensalada César Clásica';
UPDATE dbo.Platillos SET ImagenUrl = N'platillos/volcan_chocolate.jpg'     WHERE Nombre = N'Volcán de Chocolate 70%';
UPDATE dbo.Platillos SET ImagenUrl = N'platillos/cheesecake_maracuya.jpg'  WHERE Nombre = N'Cheesecake de Maracuyá';
UPDATE dbo.Platillos SET ImagenUrl = N'platillos/limonada_hierbabuena.jpg' WHERE Nombre = N'Limonada con Hierbabuena';
UPDATE dbo.Platillos SET ImagenUrl = N'platillos/espresso_doble.jpg'       WHERE Nombre = N'Espresso Doble Gourmet';
UPDATE dbo.Platillos SET ImagenUrl = N'platillos/copa_cabernet.jpg'        WHERE Nombre = N'Copa Cabernet Sauvignon';

-- 2. Insertar 18 especialidades nuevas de Playa Conchal (idempotente por Nombre)
;WITH NuevosPlatillos AS (
    SELECT * FROM (VALUES
        (N'Entradas',       N'Ceviche Neenda de Palmito y Pejibaye',        N'Especialidad de Playa Conchal con palmito fresco, pejibaye, cebolla morada, culantro, limón mesino y chips de plátano.', 5900.00, 10, N'platillos/ceviche_neenda.jpg'),
        (N'Entradas',       N'Cóctel de Camarones al Pil-Pil',              N'Camarones del Pacífico salteados en aceite de oliva, ajo confitado, toque suave de guindilla y pan artesanal.', 7800.00, 14, N'platillos/camarones_pilpil.jpg'),
        (N'Entradas',       N'Trío de Hummus Guanacasteco',                 N'Degustación artesanal de hummus de palmito, pejibaye y garbanzo con pan pita tibio al horno de leña.', 5600.00, 10, N'platillos/trio_hummus.jpg'),
        (N'Platos Fuertes', N'Neenda Surf & Turf',                          N'Medallón de lomito tierno y camarones jumbo del Golfo a la parrilla con puré cremoso y vegetales.', 19800.00, 26, N'platillos/neenda_surf_turf.jpg'),
        (N'Platos Fuertes', N'Pargo Rojo Entero de Conchal',                N'Pargo fresco del Pacífico frito al momento, acompañado de patacones crujientes, ensalada costeña y limón.', 14900.00, 24, N'platillos/pargo_rojo_conchal.jpg'),
        (N'Platos Fuertes', N'Arroz con Mariscos Guanacasteco',             N'Arroz marinero salteado con camarones, calamares, mejillones, chile dulce y culantro coyote.', 12800.00, 22, N'platillos/arroz_mariscos.jpg'),
        (N'Guarniciones',   N'Ensalada Neenda Mediterránea',                N'Orzo, tomates maduros, pepino, cebolla morada, tapenade de aceitunas, queso feta y vinagreta de limón.', 4900.00, 9, N'platillos/ensalada_neenda.jpg'),
        (N'Guarniciones',   N'Patacones con Guacamole y Pico de Gallo',     N'Tostones de plátano verde recién fritos servidos con guacamole rústico y frijoles molidos.', 3800.00, 10, N'platillos/patacones_guacamole.jpg'),
        (N'Guarniciones',   N'Vegetales Orgánicos a la Parrilla',           N'Calabacín, espárragos, chile morrón y hongos asados con reducción balsámica y sal marina.', 3600.00, 10, N'platillos/vegetales_parrilla.jpg'),
        (N'Postres',        N'Tres Leches Artesanal de Coco Tostado',       N'Bizcocho esponjoso bañado en tres leches con crema de coco guanacasteco y hojuelas tostadas.', 4600.00, 6, N'platillos/tres_leches_coco.jpg'),
        (N'Postres',        N'Flan de Coco Costeño con Caramelo',           N'Receta tradicional de la costa pacífica con coco rallado natural y caramelo ámbar.', 3900.00, 5, N'platillos/flan_coco.jpg'),
        (N'Postres',        N'Tartaleta de Cacao Tico y Frutas Tropicales', N'Ganache de cacao costarricense 65% sobre masa crocante con mango maduro y frutos rojos.', 5100.00, 8, N'platillos/tartaleta_cacao.jpg'),
        (N'Bebidas',        N'Agua de Pipa Fría de Playa Conchal',          N'Agua de coco tierno recién abierta, servida fría con toque cítrico natural.', 2600.00, 4, N'platillos/agua_pipa.jpg'),
        (N'Bebidas',        N'Batido Tropical de Guanábana y Maracuyá',     N'Fruta fresca natural batida al momento estilo club de playa.', 2900.00, 5, N'platillos/batido_tropical.jpg'),
        (N'Bebidas',        N'Café Chorreado Reserva de Tarrazú',           N'Café de altura costarricense preparado al método tradicional con notas a panela y cacao.', 2500.00, 6, N'platillos/cafe_chorreado.jpg'),
        (N'Vinos',          N'Copa Sauvignon Blanc Reserva Costera',        N'Vino blanco fresco y mineral con notas cítricas, ideal para ceviches y mariscos del Pacífico.', 6400.00, 3, N'platillos/copa_sauvignon_blanc.jpg'),
        (N'Vinos',          N'Copa Rosé Provenzal Frente al Mar',           N'Vino rosado seco y ligero con aromas de fresa silvestre y flores blancas, servido frío.', 6800.00, 3, N'platillos/copa_rose.jpg'),
        (N'Vinos',          N'Sangría Blanca Tropical Conchal',             N'Vino blanco frío macerado con piña dorada, maracuyá, naranja y hojas de hierbabuena fresca.', 5800.00, 5, N'platillos/sangria_tropical.jpg')
    ) AS v(CategoriaNombre, Nombre, Descripcion, Precio, TiempoPreparacionMinutos, ImagenUrl)
)
INSERT INTO dbo.Platillos (CategoriaId, Nombre, Descripcion, Precio, TiempoPreparacionMinutos, Disponible, Activo, ImagenUrl)
SELECT
    c.Id,
    n.Nombre,
    n.Descripcion,
    n.Precio,
    n.TiempoPreparacionMinutos,
    1,
    1,
    n.ImagenUrl
FROM NuevosPlatillos n
INNER JOIN dbo.CategoriasPlatillo c ON c.Nombre = n.CategoriaNombre
WHERE NOT EXISTS (
    SELECT 1
    FROM dbo.Platillos p
    WHERE p.Nombre = n.Nombre
);

COMMIT TRANSACTION;
GO
