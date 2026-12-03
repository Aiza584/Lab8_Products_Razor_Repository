IF DB_ID('PMS_Lab8_Db') IS NULL
BEGIN
    CREATE DATABASE [PMS_Lab8_Db];
END
GO

USE [PMS_Lab8_Db];
GO

IF OBJECT_ID('dbo.products', 'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[products]
    (
        [Id]          INT           NOT NULL IDENTITY(1, 1),
        [Title]       VARCHAR (50)  NOT NULL,
        [description] VARCHAR (50)  NOT NULL,
        [image]       VARCHAR (255) NOT NULL,
        [price]       INT           NOT NULL,
        [quantity]    INT           NOT NULL,
        [status]      VARCHAR (50)  NOT NULL,
        PRIMARY KEY CLUSTERED ([Id] ASC)
    );
END
GO
