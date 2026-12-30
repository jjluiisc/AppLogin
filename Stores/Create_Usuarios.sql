USE [zorro]
GO


SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[Usuarios](
	[IdUsuario] [int] IDENTITY(1,1) NOT NULL,
	[Compania] [varchar](10) NOT NULL,
	[Usuario] [varchar](15) NOT NULL,
	[Password] [varchar](32) NOT NULL,
	[Nombre] [varchar](50) NULL,
	[EsActivo] [bit] NOT NULL,
) ON [PRIMARY]
GO