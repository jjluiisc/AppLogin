USE [zorro]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[Informacion](
	[IdInformacion] [int] IDENTITY(1,1) NOT NULL,
	[Version] [varchar](10) NOT NULL,
	[FechaLiberacion] DATETIME NOT NULL,
	[Estatus] [varchar](32) NOT NULL,
	[Observaciones] [varchar](512) NULL,
	[EsActivo] [bit] NOT NULL,
) ON [PRIMARY]
GO