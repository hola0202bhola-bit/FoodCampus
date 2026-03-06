/*
===============================================================================
Script: 01_create_structure_Food_Campus.sql
Descripción: Creación de la estructura base para el sistema Food Campus.
Arquitectura: SQL Server 2022 Express (Capa de Persistencia)
Fecha: 2026-03-06
===============================================================================
*/

SET NOCOUNT ON;
SET XACT_ABORT ON;

-- Selección de la base de datos de trabajo
USE [develop-UTM];
GO

-- 1. TABLA: Restaurante
-- Contiene la información básica de los locales de comida.
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Restaurante]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Restaurante] (
        [RestauranteID]     INT IDENTITY(1,1) NOT NULL,
        [NombreRestaurante] NVARCHAR(15)      NOT NULL, -- Restricción: Hasta 15 caracteres (inferido de 'nombres')
        [Especialidad]      VARCHAR(50)       NULL,
        [HorarioApertura]   DATETIME          NULL,     -- Se almacenará solo el componente hora
        [HorarioCierre]     DATETIME          NULL,     -- Se almacenará solo el componente hora
        
        CONSTRAINT [PK_Restaurante] PRIMARY KEY CLUSTERED ([RestauranteID] ASC)
    );
    
    PRINT 'Tabla [Restaurante] creada correctamente.';
END
GO

-- 2. TABLA: Pedido
-- Cabecera del pedido realizado por el usuario.
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Pedido]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Pedido] (
        [PedidoID]    INT IDENTITY(1,1) NOT NULL,
        [RestauranteID] INT             NOT NULL,
        [UsuarioID]   BIGINT            NOT NULL,
        [FechaHora]   DATETIME          NOT NULL DEFAULT GETDATE(),
        [CostoEnvio]  DECIMAL(19,4)     NOT NULL,
        
        CONSTRAINT [PK_Pedido] PRIMARY KEY CLUSTERED ([PedidoID] ASC),
        CONSTRAINT [FK_Pedido_Restaurante] FOREIGN KEY ([RestauranteID]) 
            REFERENCES [dbo].[Restaurante] ([RestauranteID]),
        CONSTRAINT [CK_Pedido_CostoEnvio] CHECK ([CostoEnvio] >= 0)
    );
    
    PRINT 'Tabla [Pedido] creada correctamente.';
END
GO

-- Nota: La restricción de 'máximo 20 pedidos' se considera una regla de negocio
-- que debe gestionarse en la capa de aplicación o mediante un TRIGGER.
-- Se añade el TRIGGER para cumplimiento estricto del requerimiento de arquitectura.
IF NOT EXISTS (SELECT * FROM sys.triggers WHERE name = 'tr_Pedido_Limit')
BEGIN
    EXEC('
    CREATE TRIGGER tr_Pedido_Limit
    ON [dbo].[Pedido]
    AFTER INSERT
    AS
    BEGIN
        IF (SELECT COUNT(*) FROM [dbo].[Pedido]) > 20
        BEGIN
            RAISERROR(''La tabla Pedido no puede contener más de 20 registros.'', 16, 1);
            ROLLBACK TRANSACTION;
        END
    END');
END
GO

-- 3. TABLA: DetallePedido
-- Detalle de los platillos incluidos en cada pedido (Relación 1:N).
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[DetallePedido]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[DetallePedido] (
        [DetalleID]    INT IDENTITY(1,1) NOT NULL,
        [PedidoID]     INT               NOT NULL,
        [PlatilloID]   NVARCHAR(50)      NOT NULL,
        [Cantidad]     INT               NOT NULL,
        [TotalDetalle] DECIMAL(19,4)     NOT NULL,
        
        CONSTRAINT [PK_DetallePedido] PRIMARY KEY CLUSTERED ([DetalleID] ASC),
        CONSTRAINT [FK_DetallePedido_Pedido] FOREIGN KEY ([PedidoID]) 
            REFERENCES [dbo].[Pedido] ([PedidoID]),
        CONSTRAINT [CK_DetallePedido_Cantidad] CHECK ([Cantidad] > 0)
    );
    
    PRINT 'Tabla [DetallePedido] creada correctamente.';
END
GO

PRINT 'Estructura de Food Campus inicializada exitosamente.';
