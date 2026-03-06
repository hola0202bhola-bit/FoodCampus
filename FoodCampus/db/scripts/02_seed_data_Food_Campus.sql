/*
===============================================================================
Script: 02_seed_data_Food_Campus.sql
DescripciÃ³n: Datos semilla para el sistema Food Campus (Mercado MÃ©xico 2025).
Tablas: Restaurante, Pedido, DetallePedido.
===============================================================================
*/

SET NOCOUNT ON;
SET XACT_ABORT ON;

USE [develop-UTM];
GO

BEGIN TRANSACTION;
BEGIN TRY
    -- 1. LIMPIEZA DE DATOS (Orden inverso por FKs)
    DELETE FROM [dbo].[DetallePedido];
    DELETE FROM [dbo].[Pedido];
    DELETE FROM [dbo].[Restaurante];

    -- Reinicio de identidades
    DBCC CHECKIDENT ('[dbo].[Restaurante]', RESEED, 0);
    DBCC CHECKIDENT ('[dbo].[Pedido]', RESEED, 0);
    DBCC CHECKIDENT ('[dbo].[DetallePedido]', RESEED, 0);

    PRINT 'Limpieza y reinicio de identidades completado.';


    -- 2. INSERTAR 15 RESTAURANTES
    INSERT INTO [dbo].[Restaurante] ([NombreRestaurante], [Especialidad], [HorarioApertura], [HorarioCierre])
    VALUES 
    ('Tacos El Chato', 'Mexicana', '2025-01-01 08:00:00', '2025-01-01 22:00:00'),
    ('La Burguesia', 'Hamburguesas', '2025-01-01 12:00:00', '2025-01-01 23:00:00'),
    ('Sushi Roll MX', 'Japonesa', '2025-01-01 13:00:00', '2025-01-01 22:30:00'),
    ('Pizzeria Rossi', 'Italiana', '2025-01-01 11:00:00', '2025-01-01 23:00:00'),
    ('Pollos Rayo', 'Pollo Rostizado', '2025-01-01 10:00:00', '2025-01-01 20:00:00'),
    ('Wok Station', 'Asiatica', '2025-01-01 12:30:00', '2025-01-01 21:00:00'),
    ('Comida Corrida', 'Mexicana', '2025-01-01 09:00:00', '2025-01-01 17:00:00'),
    ('Star Coffee', 'Cafeteria', '2025-01-01 07:00:00', '2025-01-01 21:00:00'),
    ('Ensaladas Fit', 'Saludable', '2025-01-01 10:00:00', '2025-01-01 19:00:00'),
    ('Bakery MX', 'Panaderia', '2025-01-01 06:00:00', '2025-01-01 20:00:00'),
    ('Donas Glase', 'Postres', '2025-01-01 08:00:00', '2025-01-01 22:00:00'),
    ('Kebab House', 'Arabe', '2025-01-01 13:00:00', '2025-01-01 22:00:00'),
    ('Torta Gigante', 'Mexicana', '2025-01-01 09:00:00', '2025-01-01 20:00:00'),
    ('Grill & Beer', 'Cortes', '2025-01-01 14:00:00', '2025-01-01 01:00:00'),
    ('Bowl Paradise', 'Hawaiana', '2025-01-01 11:00:00', '2025-01-01 21:00:00');

    PRINT '15 Restaurantes insertados correctamente.';

    -- 3. INSERTAR 20 PEDIDOS
    INSERT INTO [dbo].[Pedido] ([UsuarioID], [FechaHora], [CostoEnvio])
    VALUES 
    (1001, GETDATE(), 35.0000), (1002, GETDATE(), 29.5000), (1003, GETDATE(), 42.0000),
    (1004, GETDATE(), 15.0000), (1005, GETDATE(), 0.0000), (1006, GETDATE(), 55.0000),
    (1001, GETDATE(), 22.0000), (1007, GETDATE(), 38.5000), (1008, GETDATE(), 45.0000),
    (1009, GETDATE(), 10.0000), (1010, GETDATE(), 0.0000), (1002, GETDATE(), 33.0000),
    (1011, GETDATE(), 48.0000), (1012, GETDATE(), 19.5000), (1013, GETDATE(), 25.0000),
    (1014, GETDATE(), 30.0000), (1005, GETDATE(), 22.5000), (1015, GETDATE(), 40.0000),
    (1016, GETDATE(), 15.0000), (1001, GETDATE(), 20.0000);

    PRINT '20 Pedidos insertados correctamente.';

    -- 4. INSERTAR 30 DETALLES DE PEDIDO (EAN-13: Prefijo 750)
    INSERT INTO [dbo].[DetallePedido] ([PedidoID], [PlatilloID], [Cantidad], [TotalDetalle])
    VALUES 
    (1, 7501002003001, 2, 150.0000), (1, 7501002003002, 1, 45.0000), (2, 7501002003003, 1, 120.0000),
    (3, 7501002003004, 3, 360.0000), (4, 7501002003005, 1, 85.0000), (5, 7501002003006, 2, 210.0000),
    (6, 7501002003007, 1, 185.0000), (6, 7501002003008, 1, 60.0000), (7, 7501002003009, 4, 180.0000),
    (8, 7501002003010, 1, 240.0000), (9, 7501002003011, 2, 190.0000), (10, 7501002003012, 1, 55.0000),
    (11, 7501002003013, 2, 130.0000), (12, 7501002003014, 1, 95.0000), (12, 7501002003015, 3, 45.0000),
    (13, 7501002003016, 1, 280.0000), (14, 7501002003017, 2, 140.0000), (15, 7501002003018, 1, 75.0000),
    (16, 7501002003019, 5, 125.0000), (17, 7501002003020, 2, 320.0000), (18, 7501002003021, 1, 160.0000),
    (18, 7501002003022, 1, 35.0000), (19, 7501002003023, 2, 90.0000), (20, 7501002003024, 1, 110.0000),
    (20, 7501002003025, 2, 150.0000), (1, 7501002003026, 1, 30.0000), (2, 7501002003027, 2, 180.0000),
    (3, 7501002003028, 1, 95.0000), (4, 7501002003029, 3, 210.0000), (5, 7501002003030, 1, 45.0000);

    PRINT '30 Detalles de pedido insertados correctamente.';

    -- Finalizar Transacción
    COMMIT TRANSACTION;
    PRINT 'Transacción completada exitosamente.';

END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    PRINT 'Error en la carga de datos. Transacción revertida.';
    PRINT ERROR_MESSAGE();
END CATCH
GO

-- Sincronización de Identidad Final (Reseeding preventivo)
DBCC CHECKIDENT ('[dbo].[Restaurante]', RESEED, 15);
DBCC CHECKIDENT ('[dbo].[Pedido]', RESEED, 20);
DBCC CHECKIDENT ('[dbo].[DetallePedido]', RESEED, 30);
GO

